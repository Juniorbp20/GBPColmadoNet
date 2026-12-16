using GBPColmadoNet.Api.Seguridad;
using GBPColmadoNet.Core.Services;
using GBPColmadoNet.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Api.Endpoints
{
    /// <summary>Fiao: quién debe, cuánto, y registrar lo que abona. Las mismas reglas que Cuentas por cobrar del programa.</summary>
    public static class FiaoEndpoints
    {
        public static void MapFiao(this IEndpointRouteBuilder app)
        {
            var g = app.MapGroup("/api/fiao").RequireAuthorization(Roles.PuedeVender);

            // GET /api/fiao?buscar=maria : clientes con balance pendiente, el que más debe primero.
            g.MapGet("", async (string? buscar, ColmadoContext db) =>
            {
                var q = db.CuentasPorCobrars.AsNoTracking().Where(c => c.Estado == "Pendiente");
                if (!string.IsNullOrWhiteSpace(buscar)) q = q.Where(c => c.Cliente.Nombre.Contains(buscar.Trim()));
                var filas = await q
                    .Select(c => new { c.ClienteId, c.Cliente.Nombre, c.Cliente.Telefono, Balance = c.MontoDeuda - (c.MontoAbonado ?? 0), c.FechaRegistro })
                    .ToListAsync();
                return filas
                    .GroupBy(f => new { f.ClienteId, f.Nombre, f.Telefono })
                    .Select(x => new ClienteConDeuda(x.Key.ClienteId, x.Key.Nombre, x.Key.Telefono,
                        x.Sum(f => f.Balance), x.Count(), x.Min(f => f.FechaRegistro)))
                    .Where(c => c.Balance > 0)
                    .OrderByDescending(c => c.Balance)
                    .Take(100)
                    .ToList();
            });

            // GET /api/fiao/5 : las cuentas pendientes del cliente y sus últimos abonos.
            g.MapGet("/{clienteId:int}", async (int clienteId, ColmadoContext db) =>
            {
                var cliente = await db.Clientes.AsNoTracking().FirstOrDefaultAsync(c => c.ClienteId == clienteId);
                if (cliente == null) return Results.NotFound(new Problema("El cliente no existe."));

                var cuentas = await db.CuentasPorCobrars.AsNoTracking()
                    .Where(c => c.ClienteId == clienteId && c.Estado == "Pendiente")
                    .OrderBy(c => c.FechaRegistro)
                    .Select(c => new CuentaPendiente(c.Id, c.VentaId, c.FechaRegistro, c.MontoDeuda, c.MontoAbonado ?? 0,
                        c.MontoDeuda - (c.MontoAbonado ?? 0)))
                    .ToListAsync();
                var abonos = await db.Abonos.AsNoTracking()
                    .Where(a => a.CuentaPorCobrar.ClienteId == clienteId)
                    .OrderByDescending(a => a.Fecha)
                    .Take(10)
                    .Select(a => new AbonoHecho(a.AbonoId, a.Fecha ?? DateTime.MinValue, a.Monto, a.CuentaPorCobrar.VentaId))
                    .ToListAsync();
                return Results.Ok(new FiaoCliente(cliente.ClienteId, cliente.Nombre, cliente.Telefono, cuentas.Sum(c => c.Balance), cuentas, abonos));
            });

            // POST /api/fiao/abonos : abono a una cuenta (no más que su balance).
            g.MapPost("/abonos", async (SolicitudAbono datos, CuentasPorCobrarService cuentas, ColmadoContext db, IUsuarioActual usuario) =>
            {
                if (usuario.UsuarioId is not int usuarioId) return Results.Unauthorized();
                var resultado = await cuentas.RegistrarAbonoAsync(datos.CuentaId, datos.Monto, usuarioId);
                if (resultado != ResultadoAbono.Registrado)
                    return Results.BadRequest(new Problema(resultado switch
                    {
                        ResultadoAbono.CuentaNoEncontrada => "La cuenta no existe.",
                        ResultadoAbono.CuentaCerrada => "Esa cuenta ya está saldada.",
                        ResultadoAbono.MontoInvalido => "El abono debe ser mayor que cero.",
                        ResultadoAbono.MontoMayorQueBalance => "El abono es mayor que lo que se debe en esa cuenta.",
                        _ => "No se pudo registrar el abono.",
                    }));

                var cuenta = await db.CuentasPorCobrars.AsNoTracking().FirstAsync(c => c.Id == datos.CuentaId);
                decimal balanceCliente = await db.CuentasPorCobrars.AsNoTracking()
                    .Where(c => c.ClienteId == cuenta.ClienteId && c.Estado == "Pendiente")
                    .SumAsync(c => c.MontoDeuda - (c.MontoAbonado ?? 0));
                return Results.Ok(new AbonoRegistrado(cuenta.Id, Math.Round(datos.Monto, 2, MidpointRounding.AwayFromZero),
                    cuenta.BalancePendiente ?? 0, balanceCliente));
            });
        }
    }
}
