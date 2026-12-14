using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Tests
{
    public class ProcesarVentaTest
    {
        [Fact]
        public async Task ProcesarVenta_EnEfectivo_GuardaVentaYDescuentaStock()
        {
            var dbName = await SeedAsync(stockArroz: 10, stockLeche: 5);
            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new VentasService(context);

            var resultado = await service.ProcesarVentaAsync(new SolicitudVenta
            {
                UsuarioId = 1,
                TipoPago = TiposPago.Efectivo,
                MontoRecibido = 500m,
                Lineas =
                [
                    new LineaVenta(ProductoId: 1, Cantidad: 2, PrecioUnitario: 100m, TasaItbis: 18m),
                    new LineaVenta(ProductoId: 2, Cantidad: 1, PrecioUnitario: 50m, TasaItbis: 0m)
                ]
            });

            Assert.True(resultado.Exito, resultado.Error);
            Assert.Equal(286m, resultado.TotalPagar); // 200 + 36 ITBIS + 50
            Assert.Equal(214m, resultado.Cambio);

            await using var verify = TestDbContextFactory.CreateContext(dbName);
            var venta = await verify.Ventas.Include(v => v.VentasDetalles).SingleAsync();
            Assert.Equal(250m, venta.TotalNeto);
            Assert.Equal(36m, venta.TotalItbis);
            Assert.Equal(2, venta.VentasDetalles.Count);
            Assert.Empty(await verify.CuentasPorCobrars.ToListAsync());
            Assert.Equal(8m, (await verify.Productos.FindAsync(1))!.Stock);
            Assert.Equal(4m, (await verify.Productos.FindAsync(2))!.Stock);
        }

        [Fact]
        public async Task ProcesarVenta_ACredito_CreaCuentaPorCobrar()
        {
            var dbName = await SeedAsync(stockArroz: 10, stockLeche: 5);
            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new VentasService(context);

            var resultado = await service.ProcesarVentaAsync(new SolicitudVenta
            {
                ClienteId = 1,
                TipoPago = TiposPago.Credito,
                Descuento = 10m,
                Lineas = [new LineaVenta(1, 1, 100m, 18m)]
            });

            Assert.True(resultado.Exito, resultado.Error);

            await using var verify = TestDbContextFactory.CreateContext(dbName);
            var cuenta = await verify.CuentasPorCobrars.SingleAsync();
            Assert.Equal(1, cuenta.ClienteId);
            Assert.Equal(resultado.Venta!.VentaId, cuenta.VentaId);
            Assert.Equal(108m, cuenta.MontoDeuda);
            Assert.Equal(108m, cuenta.BalancePendiente);
            Assert.Equal("Pendiente", cuenta.Estado);
            Assert.Equal(9m, (await verify.Productos.FindAsync(1))!.Stock);
        }

        [Fact]
        public async Task ProcesarVenta_ACreditoSinCliente_FallaSinGuardarNada()
        {
            var dbName = await SeedAsync(stockArroz: 10, stockLeche: 5);
            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new VentasService(context);

            var resultado = await service.ProcesarVentaAsync(new SolicitudVenta
            {
                TipoPago = TiposPago.Credito,
                Lineas = [new LineaVenta(1, 1, 100m, 0m)]
            });

            Assert.False(resultado.Exito);
            Assert.Contains("cliente", resultado.Error!, StringComparison.OrdinalIgnoreCase);
            await AssertSinCambiosAsync(dbName, stockArroz: 10);
        }

        [Fact]
        public async Task ProcesarVenta_ACreditoConClienteInactivo_Falla()
        {
            var dbName = await SeedAsync(stockArroz: 10, stockLeche: 5);
            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new VentasService(context);

            var resultado = await service.ProcesarVentaAsync(new SolicitudVenta
            {
                ClienteId = 2,
                TipoPago = TiposPago.Credito,
                Lineas = [new LineaVenta(1, 1, 100m, 0m)]
            });

            Assert.False(resultado.Exito);
            await AssertSinCambiosAsync(dbName, stockArroz: 10);
        }

        [Fact]
        public async Task ProcesarVenta_StockInsuficiente_NoDescuentaNingunProducto()
        {
            var dbName = await SeedAsync(stockArroz: 10, stockLeche: 1);
            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new VentasService(context);

            var resultado = await service.ProcesarVentaAsync(new SolicitudVenta
            {
                TipoPago = TiposPago.Efectivo,
                MontoRecibido = 10_000m,
                Lineas =
                [
                    new LineaVenta(1, 3, 100m, 0m),
                    new LineaVenta(2, 2, 50m, 0m)
                ]
            });

            Assert.False(resultado.Exito);
            Assert.Contains("Stock insuficiente", resultado.Error);
            await AssertSinCambiosAsync(dbName, stockArroz: 10, stockLeche: 1);
        }

        [Fact]
        public async Task ProcesarVenta_ProductoRepetidoEnVariasLineas_SumaCantidadesAlValidarStock()
        {
            var dbName = await SeedAsync(stockArroz: 3, stockLeche: 5);
            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new VentasService(context);

            var resultado = await service.ProcesarVentaAsync(new SolicitudVenta
            {
                TipoPago = TiposPago.Efectivo,
                MontoRecibido = 10_000m,
                Lineas =
                [
                    new LineaVenta(1, 2, 100m, 0m),
                    new LineaVenta(1, 2, 100m, 0m)
                ]
            });

            Assert.False(resultado.Exito);
            await AssertSinCambiosAsync(dbName, stockArroz: 3);
        }

        [Fact]
        public async Task ProcesarVenta_ProductoInactivo_Falla()
        {
            var dbName = await SeedAsync(stockArroz: 10, stockLeche: 5, lecheActiva: false);
            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new VentasService(context);

            var resultado = await service.ProcesarVentaAsync(new SolicitudVenta
            {
                TipoPago = TiposPago.Efectivo,
                MontoRecibido = 100m,
                Lineas = [new LineaVenta(2, 1, 50m, 0m)]
            });

            Assert.False(resultado.Exito);
            await AssertSinCambiosAsync(dbName, stockArroz: 10, stockLeche: 5);
        }

        [Theory]
        [InlineData(99.99, 0, "Pago insuficiente")]
        [InlineData(1000, 200, "descuento")]
        [InlineData(1000, -1, "descuento")]
        public async Task ProcesarVenta_PagoODescuentoInvalido_Falla(double recibido, double descuento, string mensaje)
        {
            var dbName = await SeedAsync(stockArroz: 10, stockLeche: 5);
            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new VentasService(context);

            var resultado = await service.ProcesarVentaAsync(new SolicitudVenta
            {
                TipoPago = TiposPago.Efectivo,
                MontoRecibido = (decimal)recibido,
                Descuento = (decimal)descuento,
                Lineas = [new LineaVenta(1, 1, 100m, 0m)]
            });

            Assert.False(resultado.Exito);
            Assert.Contains(mensaje, resultado.Error!, StringComparison.OrdinalIgnoreCase);
            await AssertSinCambiosAsync(dbName, stockArroz: 10);
        }

        [Fact]
        public async Task ProcesarVenta_SinProductos_Falla()
        {
            await using var context = TestDbContextFactory.CreateContext(TestDbContextFactory.NewDataBaseName());
            var service = new VentasService(context);

            var resultado = await service.ProcesarVentaAsync(new SolicitudVenta { MontoRecibido = 100m });

            Assert.False(resultado.Exito);
        }

        [Fact]
        public async Task ProcesarVenta_TotalConFraccionDeCentavo_AceptaPagoExactoMostradoEnPantalla()
        {
            var dbName = await SeedAsync(stockArroz: 10, stockLeche: 5);
            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new VentasService(context);

            // 33.33 + 18% = 39.3294 → en pantalla RD$ 39.33
            var resultado = await service.ProcesarVentaAsync(new SolicitudVenta
            {
                TipoPago = TiposPago.Efectivo,
                MontoRecibido = 39.33m,
                Lineas = [new LineaVenta(1, 1, 33.33m, 18m)]
            });

            Assert.True(resultado.Exito, resultado.Error);
            Assert.Equal(39.33m, resultado.TotalPagar);
            Assert.Equal(0m, resultado.Cambio);
        }

        [Fact]
        public async Task ProcesarVenta_DosVentasSeguidasConElMismoContexto_DescuentaStockAcumulado()
        {
            var dbName = await SeedAsync(stockArroz: 10, stockLeche: 5);
            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new VentasService(context);

            var solicitud = new SolicitudVenta
            {
                TipoPago = TiposPago.Efectivo,
                MontoRecibido = 1000m,
                Lineas = [new LineaVenta(1, 4, 100m, 0m)]
            };

            Assert.True((await service.ProcesarVentaAsync(solicitud)).Exito);
            Assert.True((await service.ProcesarVentaAsync(solicitud)).Exito);
            Assert.False((await service.ProcesarVentaAsync(solicitud)).Exito);

            await using var verify = TestDbContextFactory.CreateContext(dbName);
            Assert.Equal(2, await verify.Ventas.CountAsync());
            Assert.Equal(2m, (await verify.Productos.FindAsync(1))!.Stock);
        }

        private static async Task<string> SeedAsync(decimal stockArroz, decimal stockLeche, bool lecheActiva = true)
        {
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using var context = TestDbContextFactory.CreateContext(dbName);

            context.Productos.AddRange(
                new Producto { ProductoId = 1, Nombre = "Arroz", PrecioVenta = 100m, Stock = stockArroz, Activo = true },
                new Producto { ProductoId = 2, Nombre = "Leche", PrecioVenta = 50m, Stock = stockLeche, Activo = lecheActiva });
            context.Clientes.AddRange(
                new Cliente { ClienteId = 1, Nombre = "Juan", Activo = true },
                new Cliente { ClienteId = 2, Nombre = "Pedro", Activo = false });

            await context.SaveChangesAsync();
            return dbName;
        }

        private static async Task AssertSinCambiosAsync(string dbName, decimal stockArroz, decimal stockLeche = 5)
        {
            await using var verify = TestDbContextFactory.CreateContext(dbName);
            Assert.Empty(await verify.Ventas.ToListAsync());
            Assert.Empty(await verify.CuentasPorCobrars.ToListAsync());
            Assert.Equal(stockArroz, (await verify.Productos.FindAsync(1))!.Stock);
            Assert.Equal(stockLeche, (await verify.Productos.FindAsync(2))!.Stock);
        }
    }
}
