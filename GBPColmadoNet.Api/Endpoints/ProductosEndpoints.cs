using GBPColmadoNet.Api.Seguridad;
using GBPColmadoNet.Core.Services;
using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Api.Endpoints
{
    public static class ProductosEndpoints
    {
        public static void MapProductos(this IEndpointRouteBuilder app)
        {
            var g = app.MapGroup("/api/productos").RequireAuthorization();

            // GET /api/productos?buscar=arroz : productos activos por nombre o código (máx. 50).
            g.MapGet("", async (string? buscar, ColmadoContext db) =>
            {
                var q = db.Productos.AsNoTracking().Include(p => p.Categoria).Where(p => p.Activo != false);
                if (!string.IsNullOrWhiteSpace(buscar))
                {
                    string t = buscar.Trim();
                    q = q.Where(p => p.Nombre.Contains(t) || (p.CodigoBarras != null && p.CodigoBarras.Contains(t)));
                }
                var lista = await q.OrderBy(p => p.Nombre).Take(50).ToListAsync();
                return lista.Select(Dto);
            });

            // GET /api/productos/codigo/7460001001 : lo que hace el lector de códigos de barras.
            g.MapGet("/codigo/{codigo}", async (string codigo, ColmadoContext db) =>
            {
                var p = await db.Productos.AsNoTracking().Include(x => x.Categoria)
                    .FirstOrDefaultAsync(x => x.CodigoBarras == codigo.Trim() && x.Activo != false);
                return p == null ? Results.NotFound(new Problema($"No hay un producto activo con el código {codigo}.")) : Results.Ok(Dto(p));
            });

            // GET /api/productos/por-pedir : lo que está en su stock mínimo o por debajo.
            g.MapGet("/por-pedir", async (ProductoService productos) =>
                (await productos.GetPorPedirAsync()).Select(Dto))
                .RequireAuthorization(Roles.PuedeVerInventario);
        }

        internal static ProductoDto Dto(Producto p)
        {
            decimal tasa = p.TasaItbis ?? 0;
            return new ProductoDto(p.ProductoId, p.CodigoBarras, p.Nombre, p.Categoria?.Nombre, p.UnidadVenta, p.UnidadesPorPaquete,
                p.PrecioVenta, tasa, Math.Round(p.PrecioVenta * (1 + tasa / 100m), 2, MidpointRounding.AwayFromZero),
                p.Stock ?? 0, UnidadVenta.EsPorPeso(p.UnidadVenta),
                p.StockMinimoEfectivo, (p.Stock ?? 0) <= p.StockMinimoEfectivo);
        }
    }
}
