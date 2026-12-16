using GBPColmadoNet.Api.Seguridad;
using GBPColmadoNet.Core.Services;

namespace GBPColmadoNet.Api.Endpoints
{
    public static class AdminEndpoints
    {
        public static void MapAdmin(this IEndpointRouteBuilder app)
        {
            var g = app.MapGroup("/api").RequireAuthorization(Roles.SoloAdmin);

            // GET /api/panel : lo mismo que el panel principal del programa.
            g.MapGet("/panel", async (DashboardService panel) => await panel.ObtenerResumenAsync());

            // Reportes por período (fechas incluidas). Sin fechas: el mes en curso.
            g.MapGet("/reportes/resumen", async (DateTime? desde, DateTime? hasta, ReportesService r) =>
            {
                var (d, h) = Periodo(desde, hasta);
                return await r.ResumenAsync(d, h);
            });
            g.MapGet("/reportes/por-dia", async (DateTime? desde, DateTime? hasta, ReportesService r) =>
            {
                var (d, h) = Periodo(desde, hasta);
                return await r.VentasPorDiaAsync(d, h);
            });
            g.MapGet("/reportes/por-hora", async (DateTime? desde, DateTime? hasta, ReportesService r) =>
            {
                var (d, h) = Periodo(desde, hasta);
                return await r.VentasPorHoraAsync(d, h);
            });
            g.MapGet("/reportes/productos", async (DateTime? desde, DateTime? hasta, ReportesService r) =>
            {
                var (d, h) = Periodo(desde, hasta);
                return await r.ProductosVendidosAsync(d, h);
            });
        }

        private static (DateTime, DateTime) Periodo(DateTime? desde, DateTime? hasta) =>
            (desde ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), hasta ?? DateTime.Today);
    }
}
