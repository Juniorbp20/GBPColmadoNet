using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Core.Services
{
    /// <summary>Totales del período. "Vendido" es lo que pagaron los clientes (con ITBIS y descuentos).</summary>
    public sealed record ResumenReporte(
        int Ventas, decimal Vendido, decimal Neto, decimal Itbis, decimal Descuentos, decimal Costo,
        int Devoluciones, decimal Devuelto, decimal FiadoNuevo, decimal Abonos)
    {
        /// <summary>Venta sin ITBIS (ya con descuentos) menos el costo de lo vendido.</summary>
        public decimal Ganancia => Neto - Costo;
        public decimal TicketPromedio => Ventas == 0 ? 0 : Math.Round(Vendido / Ventas, 2);
        public decimal Margen => Neto == 0 ? 0 : Math.Round(Ganancia / Neto * 100, 1);
    }

    /// <summary>Ventas de una hora del día (0 a 23), sumando todos los días del período.</summary>
    public sealed record FilaHora(int Hora, int Ventas, decimal Vendido);

    public sealed record FilaDia(DateTime Dia, int Ventas, decimal Vendido, decimal Itbis, decimal Ganancia);

    public sealed record FilaProductoVendido(string? Codigo, string Producto, string SeVendePor, decimal Cantidad,
        decimal Vendido, decimal Costo, decimal Ganancia, decimal Porcentaje);

    public sealed record FilaCategoria(string Categoria, int Productos, decimal Vendido, decimal Ganancia, decimal Porcentaje);

    public sealed record FilaCajero(string Usuario, int Ventas, decimal Vendido, decimal TicketPromedio, decimal Porcentaje);

    public sealed record FilaInventarioValor(string? Codigo, string Producto, string Categoria, string SeVendePor,
        decimal Stock, decimal Costo, decimal ValorCosto, decimal Precio, decimal ValorVenta);

    public sealed record FilaSinVentas(string? Codigo, string Producto, string SeVendePor, decimal Stock,
        decimal ValorCosto, DateTime? UltimaVenta);

    /// <summary>
    /// Reportes de un período (fechas inclusivas). No modifica datos.
    /// El costo usa el precio de compra actual de cada producto (la venta no guarda el costo de ese día),
    /// por eso la ganancia es estimada, igual que en el panel principal.
    /// </summary>
    public class ReportesService(ColmadoContext context)
    {
        private sealed record Linea(int VentaId, DateTime Fecha, int? ProductoId, string Producto, string? Codigo,
            string Unidad, int? UnidadesPaquete, string Categoria, decimal Cantidad, decimal Precio, decimal PrecioCompra);

        private static (DateTime Desde, DateTime Hasta) Rango(DateTime desde, DateTime hasta) =>
            desde.Date <= hasta.Date ? (desde.Date, hasta.Date.AddDays(1)) : (hasta.Date, desde.Date.AddDays(1));

        private async Task<List<Linea>> LineasAsync(DateTime desde, DateTime hasta)
        {
            var (d, h) = Rango(desde, hasta);
            return await context.VentasDetalles.AsNoTracking()
                .Where(x => x.Venta != null && x.Venta.Fecha >= d && x.Venta.Fecha < h)
                .Select(x => new Linea(
                    x.VentaId ?? 0,
                    x.Venta!.Fecha!.Value,
                    x.ProductoId,
                    x.Producto != null ? x.Producto.Nombre : "(producto borrado)",
                    x.Producto != null ? x.Producto.CodigoBarras : null,
                    x.Producto != null ? x.Producto.UnidadVenta : UnidadVenta.Unidad,
                    x.Producto != null ? x.Producto.UnidadesPorPaquete : null,
                    x.Producto != null && x.Producto.Categoria != null ? x.Producto.Categoria.Nombre : "Sin categoría",
                    x.Cantidad,
                    x.PrecioUnitario,
                    x.Producto != null ? x.Producto.PrecioCompra : 0m))
                .ToListAsync();
        }

        public async Task<ResumenReporte> ResumenAsync(DateTime desde, DateTime hasta)
        {
            var (d, h) = Rango(desde, hasta);
            var ventas = await context.Ventas.AsNoTracking()
                .Where(v => v.Fecha >= d && v.Fecha < h)
                .Select(v => new { v.TotalNeto, v.TotalItbis })
                .ToListAsync();
            var lineas = await LineasAsync(desde, hasta);
            var devoluciones = await context.Devoluciones.AsNoTracking()
                .Where(x => x.FechaRegistro >= d && x.FechaRegistro < h)
                .Select(x => x.MontoReembolsado ?? 0)
                .ToListAsync();
            decimal fiado = await context.CuentasPorCobrars.AsNoTracking()
                .Where(c => c.FechaRegistro >= d && c.FechaRegistro < h)
                .SumAsync(c => (decimal?)c.MontoDeuda) ?? 0;
            decimal abonos = await context.Abonos.AsNoTracking()
                .Where(a => (a.Fecha ?? a.FechaRegistro) >= d && (a.Fecha ?? a.FechaRegistro) < h)
                .SumAsync(a => (decimal?)a.Monto) ?? 0;

            decimal neto = ventas.Sum(v => v.TotalNeto);
            decimal bruto = lineas.Sum(l => l.Cantidad * l.Precio);
            return new ResumenReporte(
                Ventas: ventas.Count,
                Vendido: neto + ventas.Sum(v => v.TotalItbis),
                Neto: neto,
                Itbis: ventas.Sum(v => v.TotalItbis),
                Descuentos: Math.Max(0, Math.Round(bruto - neto, 2)),
                Costo: Math.Round(lineas.Sum(l => l.Cantidad * l.PrecioCompra), 2),
                Devoluciones: devoluciones.Count,
                Devuelto: devoluciones.Sum(),
                FiadoNuevo: fiado,
                Abonos: abonos);
        }

        /// <summary>Un renglón por día del período, también los días sin ventas.</summary>
        public async Task<List<FilaDia>> VentasPorDiaAsync(DateTime desde, DateTime hasta)
        {
            var (d, h) = Rango(desde, hasta);
            var ventas = await context.Ventas.AsNoTracking()
                .Where(v => v.Fecha >= d && v.Fecha < h)
                .Select(v => new { Fecha = v.Fecha!.Value, v.TotalNeto, v.TotalItbis })
                .ToListAsync();
            var costoPorDia = (await LineasAsync(desde, hasta))
                .GroupBy(l => l.Fecha.Date)
                .ToDictionary(g => g.Key, g => g.Sum(l => l.Cantidad * l.PrecioCompra));

            var dias = new List<FilaDia>();
            for (var dia = d; dia < h; dia = dia.AddDays(1))
            {
                var delDia = ventas.Where(v => v.Fecha.Date == dia).ToList();
                decimal neto = delDia.Sum(v => v.TotalNeto);
                dias.Add(new FilaDia(dia, delDia.Count, neto + delDia.Sum(v => v.TotalItbis), delDia.Sum(v => v.TotalItbis),
                    Math.Round(neto - costoPorDia.GetValueOrDefault(dia), 2)));
            }
            return dias;
        }

        /// <summary>Las 24 horas del día con lo vendido en cada una (para ver las horas fuertes).</summary>
        public async Task<List<FilaHora>> VentasPorHoraAsync(DateTime desde, DateTime hasta)
        {
            var (d, h) = Rango(desde, hasta);
            var ventas = await context.Ventas.AsNoTracking()
                .Where(v => v.Fecha >= d && v.Fecha < h)
                .Select(v => new { Fecha = v.Fecha!.Value, Total = v.TotalNeto + v.TotalItbis })
                .ToListAsync();
            var porHora = ventas.GroupBy(v => v.Fecha.Hour).ToDictionary(g => g.Key, g => (g.Count(), g.Sum(v => v.Total)));
            return Enumerable.Range(0, 24)
                .Select(hr => porHora.TryGetValue(hr, out var x) ? new FilaHora(hr, x.Item1, x.Item2) : new FilaHora(hr, 0, 0))
                .ToList();
        }

        /// <summary>Productos vendidos, del que más vendió (en dinero, sin ITBIS) al que menos.</summary>
        public async Task<List<FilaProductoVendido>> ProductosVendidosAsync(DateTime desde, DateTime hasta)
        {
            var lineas = await LineasAsync(desde, hasta);
            decimal total = lineas.Sum(l => l.Cantidad * l.Precio);
            return lineas
                .GroupBy(l => (l.ProductoId, l.Producto))
                .Select(g =>
                {
                    var p = g.First();
                    decimal vendido = Math.Round(g.Sum(l => l.Cantidad * l.Precio), 2);
                    decimal costo = Math.Round(g.Sum(l => l.Cantidad * l.PrecioCompra), 2);
                    return new FilaProductoVendido(p.Codigo, p.Producto, UnidadTexto(p.Unidad, p.UnidadesPaquete),
                        g.Sum(l => l.Cantidad), vendido, costo, vendido - costo, Porcentaje(vendido, total));
                })
                .OrderByDescending(f => f.Vendido)
                .ThenBy(f => f.Producto)
                .ToList();
        }

        public async Task<List<FilaCategoria>> VentasPorCategoriaAsync(DateTime desde, DateTime hasta)
        {
            var lineas = await LineasAsync(desde, hasta);
            decimal total = lineas.Sum(l => l.Cantidad * l.Precio);
            return lineas
                .GroupBy(l => l.Categoria)
                .Select(g =>
                {
                    decimal vendido = Math.Round(g.Sum(l => l.Cantidad * l.Precio), 2);
                    decimal costo = g.Sum(l => l.Cantidad * l.PrecioCompra);
                    return new FilaCategoria(g.Key, g.Select(l => l.ProductoId).Distinct().Count(), vendido,
                        Math.Round(vendido - costo, 2), Porcentaje(vendido, total));
                })
                .OrderByDescending(f => f.Vendido)
                .ToList();
        }

        public async Task<List<FilaCajero>> VentasPorCajeroAsync(DateTime desde, DateTime hasta)
        {
            var (d, h) = Rango(desde, hasta);
            var ventas = await context.Ventas.AsNoTracking()
                .Where(v => v.Fecha >= d && v.Fecha < h)
                .Select(v => new { Usuario = v.Usuario != null ? v.Usuario.Username : "(sin usuario)", Total = v.TotalNeto + v.TotalItbis })
                .ToListAsync();
            decimal total = ventas.Sum(v => v.Total);
            return ventas
                .GroupBy(v => v.Usuario)
                .Select(g => new FilaCajero(g.Key, g.Count(), g.Sum(v => v.Total), Math.Round(g.Sum(v => v.Total) / g.Count(), 2),
                    Porcentaje(g.Sum(v => v.Total), total)))
                .OrderByDescending(f => f.Vendido)
                .ToList();
        }

        /// <summary>Lo que vale el inventario de hoy, a costo y a precio de venta (sin ITBIS). No depende del período.</summary>
        public async Task<List<FilaInventarioValor>> InventarioValorizadoAsync()
        {
            var productos = await context.Productos.AsNoTracking()
                .Where(p => p.Activo != false)
                .Select(p => new
                {
                    p.CodigoBarras, p.Nombre, Categoria = p.Categoria != null ? p.Categoria.Nombre : "Sin categoría",
                    p.UnidadVenta, p.UnidadesPorPaquete, p.Stock, p.PrecioCompra, p.PrecioVenta,
                })
                .ToListAsync();
            return productos
                .Select(p =>
                {
                    decimal stock = Math.Max(p.Stock ?? 0, 0);
                    return new FilaInventarioValor(p.CodigoBarras, p.Nombre, p.Categoria, UnidadTexto(p.UnidadVenta, p.UnidadesPorPaquete),
                        stock, p.PrecioCompra, Math.Round(stock * p.PrecioCompra, 2), p.PrecioVenta, Math.Round(stock * p.PrecioVenta, 2));
                })
                .OrderByDescending(f => f.ValorCosto)
                .ThenBy(f => f.Producto)
                .ToList();
        }

        /// <summary>Productos activos con stock que no se vendieron en el período (mercancía parada).</summary>
        public async Task<List<FilaSinVentas>> SinVentasAsync(DateTime desde, DateTime hasta)
        {
            var (d, h) = Rango(desde, hasta);
            var vendidos = (await context.VentasDetalles.AsNoTracking()
                .Where(x => x.Venta != null && x.Venta.Fecha >= d && x.Venta.Fecha < h && x.ProductoId != null)
                .Select(x => x.ProductoId!.Value)
                .ToListAsync()).ToHashSet();
            var ultimas = await context.VentasDetalles.AsNoTracking()
                .Where(x => x.ProductoId != null && x.Venta != null && x.Venta.Fecha != null)
                .GroupBy(x => x.ProductoId!.Value)
                .Select(g => new { ProductoId = g.Key, Ultima = g.Max(x => x.Venta!.Fecha) })
                .ToDictionaryAsync(x => x.ProductoId, x => x.Ultima);
            var productos = await context.Productos.AsNoTracking()
                .Where(p => p.Activo != false && p.Stock > 0)
                .Select(p => new { p.ProductoId, p.CodigoBarras, p.Nombre, p.UnidadVenta, p.UnidadesPorPaquete, p.Stock, p.PrecioCompra })
                .ToListAsync();
            return productos
                .Where(p => !vendidos.Contains(p.ProductoId))
                .Select(p => new FilaSinVentas(p.CodigoBarras, p.Nombre, UnidadTexto(p.UnidadVenta, p.UnidadesPorPaquete), p.Stock ?? 0,
                    Math.Round((p.Stock ?? 0) * p.PrecioCompra, 2), ultimas.GetValueOrDefault(p.ProductoId)))
                .OrderByDescending(f => f.ValorCosto)
                .ToList();
        }

        private static decimal Porcentaje(decimal parte, decimal total) => total == 0 ? 0 : Math.Round(parte / total * 100, 1);

        private static string UnidadTexto(string unidad, int? unidades) =>
            unidad == UnidadVenta.Paquete && unidades != null ? $"Paquete de {unidades}" : unidad;
    }
}
