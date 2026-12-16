using GBPColmadoNet.Api.Seguridad;
using GBPColmadoNet.Core.Services;
using GBPColmadoNet.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Api.Endpoints
{
    public static class VentasEndpoints
    {
        public static void MapVentas(this IEndpointRouteBuilder app)
        {
            // GET /api/clientes : para elegir el cliente de una venta a crédito.
            app.MapGet("/api/clientes", async (string? buscar, ColmadoContext db) =>
            {
                var q = db.Clientes.AsNoTracking().Where(c => c.Activo != false);
                if (!string.IsNullOrWhiteSpace(buscar)) q = q.Where(c => c.Nombre.Contains(buscar.Trim()));
                return await q.OrderBy(c => c.Nombre).Take(50).Select(c => new ClienteDto(c.ClienteId, c.Nombre, c.Telefono)).ToListAsync();
            }).RequireAuthorization(Roles.PuedeVender);

            // POST /api/ventas : registra una venta con las mismas reglas que Venta rápida
            // (stock, cantidades por unidad o peso, crédito con cliente, pago suficiente, kardex).
            app.MapPost("/api/ventas", async (SolicitudVentaApi datos, ColmadoContext db, VentasService ventas, IUsuarioActual usuario) =>
            {
                if (datos.Lineas is not { Count: > 0 })
                    return Results.BadRequest(new Problema("La venta no tiene productos."));

                // Precio e ITBIS salen de la base de datos, no de la app.
                var ids = datos.Lineas.Select(l => l.ProductoId).Distinct().ToList();
                var precios = await db.Productos.AsNoTracking().Where(p => ids.Contains(p.ProductoId))
                    .ToDictionaryAsync(p => p.ProductoId, p => (p.PrecioVenta, Tasa: p.TasaItbis ?? 0));
                var faltante = ids.FirstOrDefault(id => !precios.ContainsKey(id), -1);
                if (faltante != -1)
                    return Results.BadRequest(new Problema($"El producto con ID {faltante} no existe."));

                var resultado = await ventas.ProcesarVentaAsync(new SolicitudVenta
                {
                    UsuarioId = usuario.UsuarioId,
                    ClienteId = datos.ClienteId,
                    TipoPago = datos.TipoPago ?? TiposPago.Efectivo,
                    Descuento = datos.Descuento,
                    MontoRecibido = datos.MontoRecibido,
                    Lineas = datos.Lineas.Select(l => new LineaVenta(l.ProductoId, l.Cantidad, precios[l.ProductoId].PrecioVenta, precios[l.ProductoId].Tasa)).ToList(),
                });
                if (!resultado.Exito || resultado.Venta == null)
                    return Results.BadRequest(new Problema(resultado.Error ?? "No se pudo registrar la venta."));

                var v = resultado.Venta;
                return Results.Created($"/api/ventas/{v.VentaId}",
                    new VentaRegistrada(v.VentaId, v.Fecha ?? DateTime.Now, resultado.TotalPagar, v.TotalItbis, resultado.Cambio));
            }).RequireAuthorization(Roles.PuedeVender);
        }
    }
}
