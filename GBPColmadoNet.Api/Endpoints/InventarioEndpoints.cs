using GBPColmadoNet.Api.Seguridad;
using GBPColmadoNet.Core.Services;
using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GBPColmadoNet.Api.Endpoints
{
    /// <summary>Almacén desde el teléfono: ficha, entrada contada, salida, abrir paquete y lo que solo hace el administrador.</summary>
    public static class InventarioEndpoints
    {
        public static void MapInventario(this IEndpointRouteBuilder app)
        {
            var g = app.MapGroup("/api/inventario").RequireAuthorization(Roles.PuedeVerInventario);

            // GET /api/inventario/por-recibir : mercancía que se espera y hay que contar al llegar.
            g.MapGet("/por-recibir", async (ColmadoContext db) =>
                (await db.Productos.AsNoTracking().Include(p => p.Categoria)
                    .Where(p => p.Activo != false && p.CantidadPorRecibir > 0)
                    .OrderBy(p => p.FechaPorRecibir).ThenBy(p => p.Nombre).ToListAsync())
                .Select(ProductosEndpoints.Dto));

            // GET /api/inventario/catalogos : para el formulario de producto nuevo.
            g.MapGet("/catalogos", async (ColmadoContext db) => new Catalogos(
                await db.Categorias.AsNoTracking().OrderBy(c => c.Nombre).Select(c => c.Nombre).ToListAsync(),
                await db.Proveedores.AsNoTracking().OrderBy(p => p.Nombre).Select(p => p.Nombre).ToListAsync(),
                TasasItbis));

            // POST /api/inventario/productos : crear un producto (stock en 0; lo esperado entra con la Entrada).
            g.MapPost("/productos", async (SolicitudProducto d, ColmadoContext db, ClaimsPrincipal quien) =>
            {
                bool admin = quien.IsInRole(Roles.Admin);
                if (ErrorProducto(d, admin) is string error) return Results.BadRequest(new Problema(error));
                string codigo = d.Codigo.Trim();
                if (await db.Productos.AnyAsync(p => p.CodigoBarras == codigo))
                    return Results.BadRequest(new Problema($"El código {codigo} ya es de otro producto (puede estar inactivo)."));

                string cat = d.Categoria.Trim(), prov = d.Proveedor.Trim();
                var categoria = await db.Categorias.FirstOrDefaultAsync(c => c.Nombre == cat)
                    ?? db.Categorias.Add(new Categoria { Nombre = cat, FechaRegistro = DateTime.Now }).Entity;
                var proveedor = await db.Proveedores.FirstOrDefaultAsync(p => p.Nombre == prov)
                    ?? db.Proveedores.Add(new Proveedore { Nombre = prov }).Entity;
                decimal porRecibir = admin ? d.PorRecibir : 0;
                var producto = new Producto
                {
                    CodigoBarras = codigo,
                    Nombre = d.Nombre.Trim(),
                    PrecioCompra = d.PrecioCompra,
                    PrecioVenta = d.PrecioVenta,
                    Stock = 0,
                    CantidadPorRecibir = porRecibir,
                    FechaPorRecibir = porRecibir > 0 ? DateTime.Now : null,
                    TasaItbis = d.TasaItbis,
                    UnidadVenta = d.SeVendePor,
                    UnidadesPorPaquete = d.SeVendePor == UnidadVenta.Paquete ? d.UnidadesPorPaquete : null,
                    StockMinimo = d.StockMinimo ?? Producto.StockMinimoPredeterminado,
                    Activo = true,
                    Categoria = categoria,
                    Proveedor = proveedor,
                    FechaRegistro = DateTime.Now,
                    FechaModificacion = DateTime.Now,
                };
                db.Productos.Add(producto);
                await db.SaveChangesAsync();
                return Results.Created($"/api/inventario/{producto.ProductoId}", await Ficha(producto, db, admin));
            });

            // GET /api/inventario/5 : ficha con los últimos movimientos.
            g.MapGet("/{id:int}", async (int id, ColmadoContext db, ClaimsPrincipal quien) =>
            {
                var p = await db.Productos.AsNoTracking().Include(x => x.Categoria).Include(x => x.Proveedor)
                    .FirstOrDefaultAsync(x => x.ProductoId == id);
                if (p == null) return Results.NotFound(new Problema("El producto no existe."));
                return Results.Ok(await Ficha(p, db, quien.IsInRole(Roles.Admin)));
            });

            // POST /api/inventario/5/entrada {cantidad} : lo contado al llegar la mercancía.
            g.MapPost("/{id:int}/entrada", async (int id, SolicitudCantidad datos, ProductoService productos) =>
            {
                var r = await productos.RegistrarEntradaAsync(id, datos.Cantidad);
                return r switch
                {
                    ResultadoEntrada.Registrada => Results.Ok(),
                    ResultadoEntrada.ProductoNoEncontrado => Results.NotFound(new Problema("El producto no existe.")),
                    ResultadoEntrada.SinMercanciaPorRecibir => Results.BadRequest(new Problema("Este producto no tiene mercancía por recibir.")),
                    ResultadoEntrada.ConteoBloqueado => Results.BadRequest(new Problema(
                        "La cantidad no coincide y se acabaron los intentos. El administrador debe revisar y desbloquear la entrada.")),
                    _ => Results.BadRequest(new Problema(
                        $"La cantidad no coincide con lo esperado. Cuente de nuevo: quedan {await productos.ConteosRestantesAsync(id)} intento(s).")),
                };
            });

            // POST /api/inventario/5/salida {cantidad, motivo} : mercancía dañada, vencida, consumo…
            g.MapPost("/{id:int}/salida", async (int id, SolicitudCantidad datos, ProductoService productos) =>
            {
                if (string.IsNullOrWhiteSpace(datos.Motivo)) return Results.BadRequest(new Problema("Escriba el motivo de la salida."));
                if (datos.Cantidad <= 0) return Results.BadRequest(new Problema("La cantidad debe ser mayor que 0."));
                return await productos.RegistrarSalidaAsync(id, datos.Cantidad, datos.Motivo.Trim()) switch
                {
                    ResultadoSalida.Registrada => Results.Ok(),
                    ResultadoSalida.ProductoNoEncontrado => Results.NotFound(new Problema("El producto no existe.")),
                    ResultadoSalida.CantidadInvalida => Results.BadRequest(new Problema("Este producto no se vende por peso: la cantidad debe ser entera.")),
                    _ => Results.BadRequest(new Problema("No hay tanto en stock.")),
                };
            });

            // POST /api/inventario/5/abrir-paquete {cantidad} : pasa paquetes a su producto suelto.
            g.MapPost("/{id:int}/abrir-paquete", async (int id, SolicitudCantidad datos, ProductoService productos) =>
                await productos.AbrirPaqueteAsync(id, datos.Cantidad) switch
                {
                    ResultadoAbrirPaquete.Abierto => Results.Ok(),
                    ResultadoAbrirPaquete.ProductoNoEncontrado => Results.NotFound(new Problema("El producto no existe.")),
                    ResultadoAbrirPaquete.NoEsPaquete => Results.BadRequest(new Problema("Este producto no es un paquete.")),
                    ResultadoAbrirPaquete.SinProductoSuelto => Results.BadRequest(new Problema("El paquete no tiene un producto suelto vinculado. Vincúlelo en el programa.")),
                    ResultadoAbrirPaquete.CantidadInvalida => Results.BadRequest(new Problema("Escriba cuántos paquetes completos abre.")),
                    _ => Results.BadRequest(new Problema("No hay tantos paquetes en stock.")),
                });

            // Solo el administrador: lo que se espera recibir, desbloquear conteos y precio/mínimo.
            g.MapPost("/{id:int}/por-recibir", async (int id, SolicitudCantidad datos, ProductoService productos) =>
            {
                if (datos.Cantidad < 0) return Results.BadRequest(new Problema("La cantidad no puede ser negativa."));
                try
                {
                    return await productos.DefinirPorRecibirAsync(id, datos.Cantidad) ? Results.Ok() : Results.NotFound(new Problema("El producto no existe."));
                }
                catch (ArgumentException e)
                {
                    return Results.BadRequest(new Problema(e.Message.Split(" (Parameter")[0]));
                }
            }).RequireAuthorization(Roles.SoloAdmin);

            g.MapPost("/{id:int}/desbloquear", async (int id, ProductoService productos) =>
                await productos.DesbloquearConteoAsync(id) ? Results.Ok() : Results.NotFound(new Problema("El producto no existe.")))
                .RequireAuthorization(Roles.SoloAdmin);

            g.MapPut("/{id:int}/precio", async (int id, SolicitudPrecio datos, ColmadoContext db) =>
            {
                if (datos.PrecioVenta <= 0) return Results.BadRequest(new Problema("El precio debe ser mayor que 0."));
                if (datos.StockMinimo < 0) return Results.BadRequest(new Problema("El mínimo no puede ser negativo."));
                var p = await db.Productos.FirstOrDefaultAsync(x => x.ProductoId == id);
                if (p == null) return Results.NotFound(new Problema("El producto no existe."));
                // Solo estos dos datos: el stock y lo demás no se tocan.
                p.PrecioVenta = Math.Round(datos.PrecioVenta, 2, MidpointRounding.AwayFromZero);
                if (datos.StockMinimo.HasValue) p.StockMinimo = datos.StockMinimo;
                p.FechaModificacion = DateTime.Now;
                await db.SaveChangesAsync();
                return Results.Ok();
            }).RequireAuthorization(Roles.SoloAdmin);
        }

        public static readonly decimal[] TasasItbis = [0m, 10m, 18m, 28m];

        internal static string? ErrorProducto(SolicitudProducto d, bool admin) => d switch
        {
            _ when string.IsNullOrWhiteSpace(d.Codigo) => "El código de barras es obligatorio.",
            _ when d.Codigo.Trim().Length > 50 => "El código es demasiado largo.",
            _ when string.IsNullOrWhiteSpace(d.Nombre) => "El nombre del producto es obligatorio.",
            _ when d.Nombre.Trim().Length > 100 => "El nombre es demasiado largo.",
            _ when string.IsNullOrWhiteSpace(d.Categoria) => "Elija o escriba la categoría.",
            _ when string.IsNullOrWhiteSpace(d.Proveedor) => "Elija o escriba el proveedor.",
            _ when d.Categoria.Trim().Length > 50 || d.Proveedor.Trim().Length > 100 => "La categoría o el proveedor tiene un nombre demasiado largo.",
            _ when ProductoService.ErrorUnidad(d.SeVendePor, d.UnidadesPorPaquete) is string e => e,
            _ when d.PrecioCompra < 0 || d.PrecioVenta <= 0 => "Escriba los precios de compra y de venta.",
            _ when d.PrecioVenta < d.PrecioCompra => "El precio de venta no debe ser menor que el de compra.",
            _ when !TasasItbis.Contains(d.TasaItbis) => "El ITBIS debe ser 0, 10, 18 o 28 %.",
            _ when d.StockMinimo < 0 => "El mínimo no puede ser negativo.",
            _ when admin && (d.PorRecibir < 0 || (d.PorRecibir > 0 && !UnidadVenta.CantidadValida(d.SeVendePor, d.PorRecibir)))
                => "La cantidad esperada no es válida para esa unidad.",
            _ => null,
        };

        internal static async Task<FichaProducto> Ficha(Producto p, ColmadoContext db, bool admin)
        {
            var movimientos = await db.MovimientosInventario.AsNoTracking()
                .Where(m => m.ProductoId == p.ProductoId)
                .OrderByDescending(m => m.Fecha).ThenByDescending(m => m.MovimientoId)
                .Take(30)
                .Select(m => new MovimientoDto(m.Fecha, m.Tipo, m.Cantidad, m.StockResultante, m.Usuario != null ? m.Usuario.Username : null, m.Nota, m.VentaId))
                .ToListAsync();
            string? suelto = p.UnidadVenta == UnidadVenta.Paquete && p.ProductoSueltoId is int sid
                ? await db.Productos.Where(x => x.ProductoId == sid).Select(x => x.Nombre).FirstOrDefaultAsync()
                : null;
            int restantes = Math.Max(0, ProductoService.MaxConteosFallidos - p.ConteosFallidos);
            return new FichaProducto(ProductosEndpoints.Dto(p), admin ? p.PrecioCompra : null, p.Proveedor?.Nombre,
                p.CantidadPorRecibir > 0, admin ? p.CantidadPorRecibir : null, restantes, restantes == 0 && p.CantidadPorRecibir > 0,
                admin ? p.UltimoConteoFallido : null, suelto, movimientos);
        }
    }
}
