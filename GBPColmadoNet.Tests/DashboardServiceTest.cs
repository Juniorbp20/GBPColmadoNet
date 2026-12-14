using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.Tests
{
    public class DashboardServiceTest
    {
        private static readonly DateTime Hoy = new(2026, 12, 15, 10, 30, 0);

        [Fact]
        public async Task ObtenerResumen_SinDatos_RetornaCerosYSieteDias()
        {
            await using var context = TestDbContextFactory.CreateContext(TestDbContextFactory.NewDataBaseName());
            var service = new DashboardService(context);

            var r = await service.ObtenerResumenAsync(Hoy);

            Assert.Equal(0, r.ProductosActivos);
            Assert.Equal(0m, r.VentasHoy);
            Assert.Equal(0, r.CantidadVentasHoy);
            Assert.Equal(0m, r.FiadosPendientes);
            Assert.Empty(r.UltimasVentas);
            Assert.Equal(DashboardService.DiasGrafico, r.VentasUltimosDias.Count);
            Assert.Equal(Hoy.Date, r.VentasUltimosDias[^1].Dia);
            Assert.Equal(Hoy.Date.AddDays(-6), r.VentasUltimosDias[0].Dia);
            Assert.All(r.VentasUltimosDias, d => Assert.Equal(0m, d.Total));
        }

        [Fact]
        public async Task ObtenerResumen_CalculaVentasGananciaYGraficoPorDia()
        {
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seed = TestDbContextFactory.CreateContext(dbName))
            {
                seed.Productos.Add(new Producto { ProductoId = 1, Nombre = "Arroz", PrecioCompra = 60m, PrecioVenta = 100m, Stock = 50, Activo = true });
                seed.Clientes.Add(new Cliente { ClienteId = 1, Nombre = "Juan", Activo = true });
                seed.Ventas.AddRange(
                    Venta(1, Hoy.AddHours(-1), 200m, 36m, clienteId: 1, cantidad: 2),
                    Venta(2, Hoy.AddHours(-2), 100m, 18m, cantidad: 1),
                    Venta(3, Hoy.AddDays(-1), 300m, 0m, cantidad: 3),
                    Venta(4, Hoy.AddDays(-10), 999m, 0m, cantidad: 1)); // fuera del gráfico
                await seed.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var r = await new DashboardService(context).ObtenerResumenAsync(Hoy);

            Assert.Equal(354m, r.VentasHoy);
            Assert.Equal(2, r.CantidadVentasHoy);
            Assert.Equal(120m, r.GananciaHoy); // (100 - 60) × 3 unidades vendidas hoy
            Assert.Equal(354m, r.VentasUltimosDias[^1].Total);
            Assert.Equal(300m, r.VentasUltimosDias[^2].Total);
            Assert.Equal(654m, r.VentasUltimosDias.Sum(d => d.Total));

            Assert.Equal(4, r.UltimasVentas.Count);
            Assert.Equal(1, r.UltimasVentas[0].VentaId);
            Assert.Equal("Juan", r.UltimasVentas[0].Cliente);
            Assert.Equal("Consumidor final", r.UltimasVentas[1].Cliente);
            Assert.Equal(236m, r.UltimasVentas[0].Total);
        }

        [Fact]
        public async Task ObtenerResumen_StockCriticoSoloActivosOrdenadoDeMenorAMayor()
        {
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seed = TestDbContextFactory.CreateContext(dbName))
            {
                seed.Productos.AddRange(
                    new Producto { ProductoId = 1, Nombre = "Leche", Stock = 4, Activo = true },
                    new Producto { ProductoId = 2, Nombre = "Pan", Stock = 0, Activo = true },
                    new Producto { ProductoId = 3, Nombre = "Arroz", Stock = 50, Activo = true },
                    new Producto { ProductoId = 4, Nombre = "Viejo", Stock = 1, Activo = false },
                    new Producto { ProductoId = 5, Nombre = "Café", Stock = 5, Activo = true });
                await seed.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var r = await new DashboardService(context).ObtenerResumenAsync(Hoy);

            Assert.Equal(4, r.ProductosActivos);
            Assert.Equal(3, r.StockCritico);
            Assert.Equal(["Pan", "Leche", "Café"], r.ProductosStockCritico.Select(p => p.Nombre));
        }

        [Fact]
        public async Task ObtenerResumen_FiadosSumaSaldoDeCuentasPendientes()
        {
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seed = TestDbContextFactory.CreateContext(dbName))
            {
                seed.Clientes.Add(new Cliente { ClienteId = 1, Nombre = "Juan", Activo = true });
                seed.CuentasPorCobrars.AddRange(
                    new CuentasPorCobrar { Id = 1, ClienteId = 1, MontoDeuda = 500m, MontoAbonado = 200m, Estado = "Pendiente" },
                    new CuentasPorCobrar { Id = 2, ClienteId = 1, MontoDeuda = 100m, MontoAbonado = null, Estado = "Pendiente" },
                    new CuentasPorCobrar { Id = 3, ClienteId = 1, MontoDeuda = 900m, MontoAbonado = 900m, Estado = "Pagada" });
                await seed.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var r = await new DashboardService(context).ObtenerResumenAsync(Hoy);

            Assert.Equal(400m, r.FiadosPendientes);
            Assert.Equal(2, r.CuentasPendientes);
        }

        private static Venta Venta(int id, DateTime fecha, decimal neto, decimal itbis, int? clienteId = null, decimal cantidad = 1)
        {
            var venta = new Venta { VentaId = id, Fecha = fecha, TotalNeto = neto, TotalItbis = itbis, ClienteId = clienteId };
            venta.VentasDetalles.Add(new VentasDetalle { ProductoId = 1, Cantidad = cantidad, PrecioUnitario = 100m });
            return venta;
        }
    }
}
