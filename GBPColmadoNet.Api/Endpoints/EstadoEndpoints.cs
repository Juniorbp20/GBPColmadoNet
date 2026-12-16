using Microsoft.EntityFrameworkCore;
using GBPColmadoNet.Data.Context;

namespace GBPColmadoNet.Api.Endpoints
{
    public static class EstadoEndpoints
    {
        /// <summary>
        /// GET /api/estado: la app lo consulta antes de dejar entrar. Si el servidor no responde,
        /// o responde 503 porque no llega a la base de datos, la app no funciona.
        /// </summary>
        public static void MapEstado(this IEndpointRouteBuilder app)
        {
            app.MapGet("/api/estado", async (ColmadoContext db, CancellationToken ct) =>
            {
                bool baseOk;
                try { baseOk = await db.Database.CanConnectAsync(ct); }
                catch { baseOk = false; }
                string? negocio = null;
                if (baseOk)
                {
                    try { negocio = await db.ConfiguracionesNegocios.Select(c => c.NombreComercial).FirstOrDefaultAsync(ct); }
                    catch { negocio = null; }
                }
                var version = typeof(EstadoEndpoints).Assembly.GetName().Version?.ToString(3) ?? "1.0.0";
                var estado = new EstadoServidor("ok", baseOk, version, DateTime.Now, Environment.MachineName, negocio);
                return baseOk ? Results.Ok(estado) : Results.Json(estado, statusCode: StatusCodes.Status503ServiceUnavailable);
            }).AllowAnonymous();
        }
    }
}
