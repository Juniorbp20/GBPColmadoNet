using GBPColmadoNet.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Core.Services
{
    public sealed record VentaDia(DateTime Dia, decimal Total);

    public sealed record ProductoStockCritico(string Nombre, decimal Stock, decimal Minimo, string Unidad);

    public sealed record VentaReciente(int VentaId, DateTime? Fecha, string Cliente, decimal Total);

    public sealed class DashboardResumen
    {
        public int ProductosActivos { get; init; }
        public int StockCritico { get; init; }
        public decimal VentasHoy { get; init; }
        public int CantidadVentasHoy { get; init; }
        public decimal GananciaHoy { get; init; }
        public decimal FiadosPendientes { get; init; }
        public int CuentasPendientes { get; init; }
        /// <summary>Entradas pendientes con algún conteo que no coincidió.</summary>
        public int ConteosConFallos { get; init; }
        /// <summary>Entradas bloqueadas por agotar los conteos.</summary>
        public int ConteosBloqueados { get; init; }
        /// <summary>Comprobantes fiscales que se acaban o vencen pronto ("B02: quedan solo 20 comprobantes.").</summary>
        public IReadOnlyList<string> AvisosNcf { get; init; } = [];
        public IReadOnlyList<VentaDia> VentasUltimosDias { get; init; } = [];
        public IReadOnlyList<ProductoStockCritico> ProductosStockCritico { get; init; } = [];
        public IReadOnlyList<VentaReciente> UltimasVentas { get; init; } = [];
    }

    /// <summary>Consultas del panel principal. No modifica datos.</summary>
    public class DashboardService(ColmadoContext context)
    {
        public const decimal UmbralStockCritico = GBPColmadoNet.Data.Models.Producto.StockMinimoPredeterminado;
        public const int DiasGrafico = 7;

        public async Task<DashboardResumen> ObtenerResumenAsync(DateTime? hoy = null)
        {
            var dia = (hoy ?? DateTime.Now).Date;
            var manana = dia.AddDays(1);
            var desde = dia.AddDays(-(DiasGrafico - 1));

            var productosActivos = await context.Productos.AsNoTracking()
                .CountAsync(p => p.Activo == true);

            var stockCriticoDatos = await context.Productos.AsNoTracking()
                .Where(p => p.Activo == true && (p.Stock ?? 0) <= (p.StockMinimo ?? UmbralStockCritico))
                .OrderBy(p => p.Stock)
                .ThenBy(p => p.Nombre)
                .Select(p => new { p.Nombre, p.Stock, p.StockMinimo, p.UnidadVenta })
                .ToListAsync();
            var stockCritico = stockCriticoDatos
                .Select(p => new ProductoStockCritico(p.Nombre, p.Stock ?? 0, p.StockMinimo ?? UmbralStockCritico,
                    GBPColmadoNet.Data.Models.UnidadVenta.Abreviatura(p.UnidadVenta)))
                .ToList();

            var ventasPeriodo = await context.Ventas.AsNoTracking()
                .Where(v => v.Fecha >= desde && v.Fecha < manana)
                .Select(v => new { Fecha = v.Fecha!.Value, Total = v.TotalNeto + v.TotalItbis })
                .ToListAsync();

            var ventasPorDia = Enumerable.Range(0, DiasGrafico)
                .Select(i => desde.AddDays(i))
                .Select(d => new VentaDia(d, ventasPeriodo.Where(v => v.Fecha.Date == d).Sum(v => v.Total)))
                .ToList();

            var ventasHoy = ventasPeriodo.Where(v => v.Fecha >= dia).ToList();

            var detallesHoy = await context.VentasDetalles.AsNoTracking()
                .Where(d => d.Venta != null && d.Venta.Fecha >= dia && d.Venta.Fecha < manana)
                .Select(d => new
                {
                    d.Cantidad,
                    d.PrecioUnitario,
                    PrecioCompra = d.Producto != null ? d.Producto.PrecioCompra : 0m
                })
                .ToListAsync();

            var pendientes = await context.CuentasPorCobrars.AsNoTracking()
                .Where(c => c.Estado == "Pendiente")
                .Select(c => new { c.MontoDeuda, Abonado = c.MontoAbonado ?? 0m })
                .ToListAsync();

            var ultimasVentas = await context.Ventas.AsNoTracking()
                .OrderByDescending(v => v.Fecha)
                .ThenByDescending(v => v.VentaId)
                .Take(8)
                .Select(v => new VentaReciente(
                    v.VentaId,
                    v.Fecha,
                    v.Cliente != null ? v.Cliente.Nombre : "Consumidor final",
                    v.TotalNeto + v.TotalItbis))
                .ToListAsync();

            var fallos = await context.Productos.AsNoTracking()
                .Where(p => p.CantidadPorRecibir > 0 && p.ConteosFallidos > 0)
                .Select(p => p.ConteosFallidos)
                .ToListAsync();

            var avisosNcf = await new NcfService(context).AvisosAsync();

            return new DashboardResumen
            {
                AvisosNcf = avisosNcf,
                ConteosConFallos = fallos.Count,
                ConteosBloqueados = fallos.Count(f => f >= ProductoService.MaxConteosFallidos),
                ProductosActivos = productosActivos,
                StockCritico = stockCritico.Count,
                VentasHoy = ventasHoy.Sum(v => v.Total),
                CantidadVentasHoy = ventasHoy.Count,
                GananciaHoy = detallesHoy.Sum(d => (d.PrecioUnitario - d.PrecioCompra) * d.Cantidad),
                FiadosPendientes = pendientes.Sum(c => c.MontoDeuda - c.Abonado),
                CuentasPendientes = pendientes.Count,
                VentasUltimosDias = ventasPorDia,
                ProductosStockCritico = stockCritico.Take(8).ToList(),
                UltimasVentas = ultimasVentas
            };
        }
    }
}
