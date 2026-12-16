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
                var estado = new EstadoServidor("ok", baseOk, typeof(EstadoEndpoints).Assembly.GetName().Version?.ToString(3) ?? "1.0.0", DateTime.Now);
                return baseOk ? Results.Ok(estado) : Results.Json(estado, statusCode: StatusCodes.Status503ServiceUnavailable);
            }).AllowAnonymous();
        }
    }
}
