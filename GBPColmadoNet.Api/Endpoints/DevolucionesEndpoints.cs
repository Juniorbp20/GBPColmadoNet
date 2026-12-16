using GBPColmadoNet.Api.Seguridad;
using GBPColmadoNet.Core.Services;
using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Api.Endpoints
{
    /// <summary>Devoluciones de clientes, como en el programa: administrador y almacén.</summary>
    public static class DevolucionesEndpoints
    {
        public const string Devolver = "Devolver";
        public const string Cambio = "Cambio";
        public const string Desechar = "Desechar";

        public static void MapDevoluciones(this IEndpointRouteBuilder app)
        {
            var g = app.MapGroup("/api/devoluciones").RequireAuthorization(Roles.PuedeVerInventario);

            // GET /api/devoluciones : las últimas 50.
            g.MapGet("", async (ColmadoContext db) =>
                await db.Devoluciones.AsNoTracking()
                    .OrderByDescending(d => d.FechaRegistro).Take(50)
                    .Select(d => new DevolucionDto(d.DevolucionId, d.VentaId, d.ProductoNombre, d.Cantidad, d.MontoReembolsado ?? 0,
                        d.Motivo, d.Estado, d.FechaRegistro, d.Usuario != null ? d.Usuario.Username : null))
                    .ToListAsync());

            // GET /api/devoluciones/venta/12 : la factura con lo ya devuelto de cada línea.
            g.MapGet("/venta/{ventaId:int}", async (int ventaId, ColmadoContext db) =>
            {
                var v = await Venta(ventaId, db);
                return v == null ? Results.NotFound(new Problema($"No existe la factura #{ventaId}.")) : Results.Ok(await ConDevuelto(v, db));
            });

            // POST /api/devoluciones : registra la devolución y mueve el stock según la acción.
            g.MapPost("", async (SolicitudDevolucion datos, ColmadoContext db, ProductoService productos, IUsuarioActual usuario) =>
            {
                if (datos.Accion is not (Devolver or Cambio or Desechar))
                    return Results.BadRequest(new Problema("Elija qué pasa con la mercancía: devolver al inventario, cambio o desechar."));
                if (string.IsNullOrWhiteSpace(datos.Motivo)) return Results.BadRequest(new Problema("El motivo de la devolución es obligatorio."));
                if (datos.Cantidad <= 0) return Results.BadRequest(new Problema("La cantidad debe ser mayor que 0."));

                var v = await Venta(datos.VentaId, db);
                if (v == null) return Results.NotFound(new Problema($"No existe la factura #{datos.VentaId}."));
                var linea = v.VentasDetalles.Where(d => d.ProductoId == datos.ProductoId).ToList();
                if (linea.Count == 0) return Results.BadRequest(new Problema("Ese producto no está en la factura."));

                var p = linea[0].Producto!;
                if (!UnidadVenta.CantidadValida(p.UnidadVenta, datos.Cantidad))
                    return Results.BadRequest(new Problema("Este producto no se vende por peso: la cantidad a devolver debe ser entera."));
                decimal vendido = linea.Sum(d => d.Cantidad);
                decimal devuelto = await Devuelto(v.VentaId, p.Nombre, db);
                if (datos.Cantidad > vendido - devuelto)
                    return Results.BadRequest(new Problema($"Solo se pueden devolver {Math.Max(0, vendido - devuelto):0.##} de \"{p.Nombre}\"" +
                        (devuelto > 0 ? $" (ya se devolvieron {devuelto:0.##})." : ".")));

                if (datos.Accion == Cambio && datos.Cantidad > (p.Stock ?? 0))
                    return Results.BadRequest(new Problema($"No hay suficiente \"{p.Nombre}\" en stock para hacer el cambio."));

                string accion = datos.Accion switch { Devolver => "Devolver al inventario", Cambio => "Cambio por artículo nuevo", _ => "Desechar" };
                var d = new Devolucion
                {
                    VentaId = v.VentaId,
                    ProductoNombre = p.Nombre,
                    Cantidad = datos.Cantidad,
                    MontoReembolsado = Math.Round(linea[0].PrecioUnitario * datos.Cantidad, 2, MidpointRounding.AwayFromZero),
                    Motivo = $"[{accion}] {datos.Motivo.Trim()}",
                    Estado = "Pendiente",
                    FechaRegistro = DateTime.Now,
                    UsuarioId = usuario.UsuarioId,
                };
                // Mismo contexto: la devolución y el movimiento de stock se guardan juntos en un solo SaveChanges.
                db.Devoluciones.Add(d);
                if (datos.Accion == Desechar) await db.SaveChangesAsync();
                else await productos.MoverPorDevolucionAsync(p.ProductoId, datos.Cantidad, datos.Accion == Devolver, v.VentaId, datos.Motivo.Trim());
                return Results.Ok(new DevolucionDto(d.DevolucionId, d.VentaId, d.ProductoNombre, d.Cantidad, d.MontoReembolsado ?? 0,
                    d.Motivo, d.Estado, d.FechaRegistro, null));
            });
        }

        private static Task<Venta?> Venta(int id, ColmadoContext db) =>
            db.Ventas.Include(x => x.Cliente).Include(x => x.Usuario).Include(x => x.CuentasPorCobrars)
                .Include(x => x.VentasDetalles).ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(x => x.VentaId == id);

        private static Task<decimal> Devuelto(int ventaId, string nombre, ColmadoContext db) =>
            db.Devoluciones.Where(d => d.VentaId == ventaId && d.ProductoNombre == nombre).SumAsync(d => d.Cantidad);

        private static async Task<VentaDetalle> ConDevuelto(Venta v, ColmadoContext db)
        {
            var previas = await db.Devoluciones.AsNoTracking().Where(d => d.VentaId == v.VentaId)
                .GroupBy(d => d.ProductoNombre).Select(x => new { Nombre = x.Key, Cantidad = x.Sum(d => d.Cantidad) })
                .ToDictionaryAsync(x => x.Nombre ?? "", x => x.Cantidad);
            var detalle = VentasEndpoints.Detalle(v);
            return detalle with { Lineas = detalle.Lineas.Select(l => l with { Devuelto = previas.GetValueOrDefault(l.Producto) }).ToList() };
        }
    }
}
