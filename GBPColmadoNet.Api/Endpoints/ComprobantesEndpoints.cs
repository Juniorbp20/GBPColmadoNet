using GBPColmadoNet.Api.Seguridad;
using GBPColmadoNet.Core.Services;
using GBPColmadoNet.Data.Models;

namespace GBPColmadoNet.Api.Endpoints
{
    /// <summary>Comprobantes fiscales (NCF): rangos autorizados por la DGII y los tipos que se pueden emitir.</summary>
    public static class ComprobantesEndpoints
    {
        public static void MapComprobantes(this IEndpointRouteBuilder app)
        {
            // GET /api/ncf/disponibles : los tipos que se pueden poner al cobrar ahora mismo.
            app.MapGet("/api/ncf/disponibles", async (NcfService ncf) =>
                (await ncf.TiposDisponiblesAsync()).Select(t => new TipoComprobanteDto(t, TiposNcf.Nombre(t))).ToList())
                .RequireAuthorization(Roles.PuedeVender);

            var g = app.MapGroup("/api/ncf").RequireAuthorization(Roles.SoloAdmin);

            // GET /api/ncf : secuencias registradas y avisos (se acaban o vencen).
            g.MapGet("", async (NcfService ncf) => new ComprobantesInfo(
                TiposNcf.Todos.Select(t => new TipoComprobanteDto(t, TiposNcf.Nombre(t))).ToList(),
                await ncf.ListarAsync(), await ncf.AvisosAsync()));

            // POST /api/ncf {tipo, desde, hasta, vence} : registra un rango nuevo.
            g.MapPost("", async (SolicitudSecuencia datos, NcfService ncf) =>
            {
                var error = await ncf.AgregarAsync((datos.Tipo ?? "").Trim().ToUpperInvariant(), datos.Desde, datos.Hasta, datos.Vence);
                return error == null ? Results.Ok(await ncf.ListarAsync()) : Results.BadRequest(new Problema(error));
            });

            // POST /api/ncf/3/activa {activa} : deja de usar (o vuelve a usar) una secuencia.
            g.MapPost("/{id:int}/activa", async (int id, SolicitudActiva datos, NcfService ncf) =>
                await ncf.CambiarActivaAsync(id, datos.Activa)
                    ? Results.Ok(await ncf.ListarAsync())
                    : Results.NotFound(new Problema($"No se encontró la secuencia #{id}.")));
        }
    }
}
