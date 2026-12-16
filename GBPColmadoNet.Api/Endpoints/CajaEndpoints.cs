using GBPColmadoNet.Api.Seguridad;
using GBPColmadoNet.Core.Services;
using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Api.Endpoints
{
    /// <summary>Apertura y cuadre de caja, con las mismas cuentas que el programa (CuadreForm).</summary>
    public static class CajaEndpoints
    {
        public static void MapCaja(this IEndpointRouteBuilder app)
        {
            var g = app.MapGroup("/api/caja").RequireAuthorization(Roles.PuedeVender);

            // GET /api/caja : la caja abierta de quien pregunta y cuánto debería haber en ella.
            g.MapGet("", async (ColmadoContext db, CierreCajaService cajas, IUsuarioActual usuario) =>
            {
                if (usuario.UsuarioId is not int id) return Results.Unauthorized();
                var caja = await cajas.ObtenerCajaAbiertaAsync(id);
                return Results.Ok(caja == null ? new EstadoCaja(false, null, null, 0, 0, 0, 0, 0) : await Cuadre(caja, db));
            });

            // POST /api/caja/abrir {monto} : el efectivo con que empieza el turno.
            g.MapPost("/abrir", async (SolicitudMonto datos, ColmadoContext db, CierreCajaService cajas, IUsuarioActual usuario) =>
            {
                if (usuario.UsuarioId is not int id) return Results.Unauthorized();
                if (datos.Monto < 0) return Results.BadRequest(new Problema("Escriba un monto válido (0 o mayor)."));
                if (await cajas.ObtenerCajaAbiertaAsync(id) != null) return Results.BadRequest(new Problema("Ya tiene una caja abierta."));
                var caja = new CierresCaja { UsuarioId = id, FechaApertura = DateTime.Now, MontoInicial = datos.Monto, Estado = EstadosCaja.Abierta };
                if (!await cajas.Guardar(caja)) return Results.BadRequest(new Problema("No se pudo abrir la caja."));
                return Results.Ok(await Cuadre(caja, db));
            });

            // POST /api/caja/cerrar {monto} : lo que se entrega al cuadrar; guarda la diferencia.
            g.MapPost("/cerrar", async (SolicitudMonto datos, ColmadoContext db, CierreCajaService cajas, IUsuarioActual usuario) =>
            {
                if (usuario.UsuarioId is not int id) return Results.Unauthorized();
                if (datos.Monto < 0) return Results.BadRequest(new Problema("Escriba un monto válido (0 o mayor)."));
                var caja = await cajas.ObtenerCajaAbiertaAsync(id);
                if (caja == null) return Results.BadRequest(new Problema("No hay una caja abierta para cuadrar."));
                var e = await Cuadre(caja, db);
                caja.VentasEfectivo = e.VentasEfectivo;
                caja.VentasCredito = e.VentasCredito;
                caja.AbonosRecibidos = e.Abonos;
                caja.MontoFinalEsperado = e.Esperado;
                caja.MontoRealEntregado = datos.Monto;
                caja.Diferencia = datos.Monto - e.Esperado;
                if (!await cajas.CerrarCajaAsync(caja)) return Results.BadRequest(new Problema("No se pudo cerrar la caja."));
                return Results.Ok(new CajaCerrada(caja.CierreId, e.Esperado, datos.Monto, caja.Diferencia.Value));
            });

            // GET /api/caja/cierres?dias=7 : cuadres cerrados recientes. El admin ve los de todos; el cajero, los suyos.
            g.MapGet("/cierres", async (int? dias, ColmadoContext db, IUsuarioActual usuario, System.Security.Claims.ClaimsPrincipal quien) =>
            {
                var desde = DateTime.Today.AddDays(-Math.Clamp(dias ?? 7, 1, 90));
                var q = db.CierresCajas.AsNoTracking().Where(c => c.FechaCierre != null && c.FechaCierre >= desde);
                if (!quien.IsInRole(Roles.Admin)) q = q.Where(c => c.UsuarioId == usuario.UsuarioId);
                return await q.OrderByDescending(c => c.FechaCierre).Take(100)
                    .Select(c => new CierreDto(c.CierreId, c.Usuario.Username, c.FechaApertura, c.FechaCierre, c.MontoInicial,
                        c.VentasEfectivo ?? 0, c.VentasCredito ?? 0, c.AbonosRecibidos ?? 0, c.MontoFinalEsperado,
                        c.MontoRealEntregado, c.Diferencia))
                    .ToListAsync();
            });
        }

        internal static async Task<EstadoCaja> Cuadre(CierresCaja caja, ColmadoContext db)
        {
            int u = caja.UsuarioId;
            var desde = caja.FechaApertura;
            decimal efectivo = await db.Ventas.Where(v => v.UsuarioId == u && v.Fecha >= desde && !v.CuentasPorCobrars.Any())
                .SumAsync(v => v.TotalNeto + v.TotalItbis);
            decimal credito = await db.Ventas.Where(v => v.UsuarioId == u && v.Fecha >= desde && v.CuentasPorCobrars.Any())
                .SumAsync(v => v.TotalNeto + v.TotalItbis);
            decimal abonos = await db.Abonos.Where(a => a.UsuarioId == u && a.Fecha >= desde).SumAsync(a => a.Monto);
            return new EstadoCaja(true, caja.CierreId, caja.FechaApertura, caja.MontoInicial, efectivo, credito, abonos,
                caja.MontoInicial + efectivo + abonos);
        }
    }
}
