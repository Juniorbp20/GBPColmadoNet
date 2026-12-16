using GBPColmadoNet.Api.Seguridad;
using GBPColmadoNet.Core.Services;
using GBPColmadoNet.Data.Context;
using System.Security.Claims;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Api.Endpoints
{
    public static class VentasEndpoints
    {
        public static void MapVentas(this IEndpointRouteBuilder app)
        {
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
                    TipoNcf = string.IsNullOrWhiteSpace(datos.TipoNcf) ? null : datos.TipoNcf.Trim().ToUpperInvariant(),
                    RncCliente = datos.RncCliente,
                    RazonSocial = datos.RazonSocial,
                    Lineas = datos.Lineas.Select(l => new LineaVenta(l.ProductoId, l.Cantidad, precios[l.ProductoId].PrecioVenta, precios[l.ProductoId].Tasa)).ToList(),
                });
                if (!resultado.Exito || resultado.Venta == null)
                    return Results.BadRequest(new Problema(resultado.Error ?? "No se pudo registrar la venta."));

                var v = resultado.Venta;
                return Results.Created($"/api/ventas/{v.VentaId}",
                    new VentaRegistrada(v.VentaId, v.Fecha ?? DateTime.Now, resultado.TotalPagar, v.TotalItbis, resultado.Cambio, v.Ncf));
            }).RequireAuthorization(Roles.PuedeVender);

            // GET /api/ventas?fecha=2026-12-16 : ventas del día (sin fecha: hoy). El cajero ve solo las suyas.
            app.MapGet("/api/ventas", async (DateTime? fecha, ColmadoContext db, IUsuarioActual usuario, ClaimsPrincipal quien) =>
            {
                var dia = (fecha ?? DateTime.Today).Date;
                var q = db.Ventas.AsNoTracking().Where(v => v.Fecha >= dia && v.Fecha < dia.AddDays(1));
                if (!quien.IsInRole(Roles.Admin)) q = q.Where(v => v.UsuarioId == usuario.UsuarioId);
                return await q.OrderByDescending(v => v.Fecha)
                    .Select(v => new VentaResumen(v.VentaId, v.Fecha, v.Cliente != null ? v.Cliente.Nombre : "Consumidor final",
                        v.Usuario != null ? v.Usuario.Username : null, v.TotalNeto + v.TotalItbis,
                        v.CuentasPorCobrars.Any(), v.VentasDetalles.Count, v.Ncf))
                    .ToListAsync();
            }).RequireAuthorization(Roles.PuedeVender);

            // GET /api/ventas/12 : detalle de una venta, con los mismos totales que la factura.
            app.MapGet("/api/ventas/{id:int}", async (int id, ColmadoContext db, IUsuarioActual usuario, ClaimsPrincipal quien) =>
            {
                var v = await db.Ventas.AsNoTracking()
                    .Include(x => x.Cliente).Include(x => x.Usuario).Include(x => x.CuentasPorCobrars)
                    .Include(x => x.VentasDetalles).ThenInclude(d => d.Producto)
                    .FirstOrDefaultAsync(x => x.VentaId == id);
                if (v == null || (!quien.IsInRole(Roles.Admin) && v.UsuarioId != usuario.UsuarioId))
                    return Results.NotFound(new Problema($"No se encontró la venta #{id}."));
                return Results.Ok(Detalle(v));
            }).RequireAuthorization(Roles.PuedeVender);
        }

        /// <summary>Totales recalculados desde las líneas igual que al cobrar (y que la factura impresa).</summary>
        internal static VentaDetalle Detalle(Venta v)
        {
            static decimal R(decimal x) => Math.Round(x, 2, MidpointRounding.AwayFromZero);
            decimal subtotalExacto = v.VentasDetalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            decimal itbisExacto = v.VentasDetalles.Sum(d => d.Cantidad * d.PrecioUnitario * d.TasaItbis / 100m);
            decimal subtotal = R(subtotalExacto);
            decimal descuento = Math.Max(0, subtotal - v.TotalNeto);
            var lineas = v.VentasDetalles.Select(d => new LineaVendida(d.Producto?.Nombre ?? $"Producto {d.ProductoId}",
                d.Producto?.UnidadVenta ?? UnidadVenta.Unidad, d.Cantidad, d.PrecioUnitario, d.TasaItbis, R(d.Cantidad * d.PrecioUnitario), d.ProductoId)).ToList();
            return new VentaDetalle(v.VentaId, v.Fecha, v.Cliente?.Nombre ?? "Consumidor final", v.Usuario?.Username,
                v.CuentasPorCobrars.Any(), subtotal, descuento, v.TotalItbis, R(subtotalExacto + itbisExacto) - descuento, lineas,
                v.Ncf, v.Ncf == null ? null : TiposNcf.Nombre(v.Ncf[..3]), v.NcfVence, v.RncCliente, v.RazonSocial);
        }
    }
}
