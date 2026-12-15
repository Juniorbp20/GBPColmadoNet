using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Tests
{
    public class MovimientosInventarioTest
    {
        private static async Task<string> SeedAsync(decimal stock = 10m, decimal porRecibir = 0m)
        {
            var db = TestDbContextFactory.NewDataBaseName();
            await using var c = TestDbContextFactory.CreateContext(db);
            c.Productos.Add(new Producto { ProductoId = 1, Nombre = "Arroz", PrecioVenta = 50, Stock = stock, Activo = true, CantidadPorRecibir = porRecibir });
            c.Usuarios.Add(new Usuario { UsuarioId = 1, Username = "caja", PasswordHash = "x", Rol = "Cajero", Activo = true });
            await c.SaveChangesAsync();
            return db;
        }

        private static async Task<List<MovimientoInventario>> MovimientosAsync(string db)
        {
            await using var c = TestDbContextFactory.CreateContext(db);
            return await c.MovimientosInventario.OrderBy(m => m.MovimientoId).ToListAsync();
        }

        [Fact]
        public async Task Venta_DejaMovimientoLigadoALaVenta()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);
            var r = await new VentasService(context).ProcesarVentaAsync(new SolicitudVenta
            {
                UsuarioId = 1, TipoPago = TiposPago.Efectivo, MontoRecibido = 500m,
                Lineas = [new LineaVenta(1, 2, 50m, 0m), new LineaVenta(1, 1, 50m, 0m)]
            });
            Assert.True(r.Exito, r.Error);

            var m = Assert.Single(await MovimientosAsync(db));
            Assert.Equal(TiposMovimiento.Venta, m.Tipo);
            Assert.Equal(-3m, m.Cantidad);
            Assert.Equal(10m, m.StockAnterior);
            Assert.Equal(7m, m.StockResultante);
            Assert.Equal(1, m.UsuarioId);
            Assert.Equal(r.Venta!.VentaId, m.VentaId);
        }

        [Fact]
        public async Task VentaFallida_NoDejaMovimiento()
        {
            var db = await SeedAsync(stock: 1m);
            await using var context = TestDbContextFactory.CreateContext(db);
            var r = await new VentasService(context).ProcesarVentaAsync(new SolicitudVenta
            {
                UsuarioId = 1, TipoPago = TiposPago.Efectivo, MontoRecibido = 500m,
                Lineas = [new LineaVenta(1, 5, 50m, 0m)]
            });

            Assert.False(r.Exito);
            Assert.Empty(await MovimientosAsync(db));
        }

        [Fact]
        public async Task Entrada_DejaMovimiento_YLaFallidaNo()
        {
            var db = await SeedAsync(porRecibir: 24m);
            await using var context = TestDbContextFactory.CreateContext(db);
            var service = new ProductoService(context);

            Assert.Equal(ResultadoEntrada.CantidadNoCoincide, await service.RegistrarEntradaAsync(1, 23m));
            Assert.Equal(ResultadoEntrada.Registrada, await service.RegistrarEntradaAsync(1, 24m));

            var m = Assert.Single(await MovimientosAsync(db));
            Assert.Equal(TiposMovimiento.Entrada, m.Tipo);
            Assert.Equal(24m, m.Cantidad);
            Assert.Equal(34m, m.StockResultante);
        }

        [Fact]
        public async Task Salida_UsaElStockRealYGuardaElMotivo()
        {
            var db = await SeedAsync(stock: 10m);
            await using var context = TestDbContextFactory.CreateContext(db);
            var service = new ProductoService(context);

            Assert.Equal(ResultadoSalida.StockInsuficiente, await service.RegistrarSalidaAsync(1, 11m, "vencido"));
            Assert.Equal(ResultadoSalida.CantidadInvalida, await service.RegistrarSalidaAsync(1, 1.5m, "roto"));
            Assert.Equal(ResultadoSalida.Registrada, await service.RegistrarSalidaAsync(1, 4m, "vencido"));

            var m = Assert.Single(await MovimientosAsync(db));
            Assert.Equal(-4m, m.Cantidad);
            Assert.Equal(6m, m.StockResultante);
            Assert.Equal("vencido", m.Nota);
            await using var verify = TestDbContextFactory.CreateContext(db);
            Assert.Equal(6m, (await verify.Productos.FindAsync(1))!.Stock);
        }

        [Theory]
        [InlineData(true, 13, "Devolución")]
        [InlineData(false, 7, "Cambio")]
        public async Task Devolucion_SumaOCambio_Resta(bool alInventario, double stockFinal, string tipo)
        {
            var db = await SeedAsync(stock: 10m);
            await using var context = TestDbContextFactory.CreateContext(db);

            Assert.True(await new ProductoService(context).MoverPorDevolucionAsync(1, 3m, alInventario, null, "defecto"));

            var m = Assert.Single(await MovimientosAsync(db));
            Assert.Equal(tipo, m.Tipo);
            Assert.Equal((decimal)stockFinal, m.StockResultante);
        }

        [Fact]
        public async Task Historial_CuadraConElStock()
        {
            var db = await SeedAsync(stock: 0m, porRecibir: 20m);
            await using (var context = TestDbContextFactory.CreateContext(db))
            {
                var service = new ProductoService(context);
                await service.RegistrarEntradaAsync(1, 20m);
                await service.RegistrarSalidaAsync(1, 2m, "dañado");
                await service.MoverPorDevolucionAsync(1, 1m, true, null, null);
            }
            await using (var context = TestDbContextFactory.CreateContext(db))
            {
                await new VentasService(context).ProcesarVentaAsync(new SolicitudVenta
                {
                    UsuarioId = 1, TipoPago = TiposPago.Efectivo, MontoRecibido = 500m,
                    Lineas = [new LineaVenta(1, 5, 50m, 0m)]
                });
            }

            var movimientos = await MovimientosAsync(db);
            await using var verify = TestDbContextFactory.CreateContext(db);
            Assert.Equal(4, movimientos.Count);
            Assert.Equal((await verify.Productos.FindAsync(1))!.Stock, movimientos.Sum(m => m.Cantidad));
            for (int i = 1; i < movimientos.Count; i++)
                Assert.Equal(movimientos[i - 1].StockResultante, movimientos[i].StockAnterior);

            var service2 = new ProductoService(verify);
            Assert.Equal(4, (await service2.GetMovimientosAsync(1, null, DateTime.Today, DateTime.Today.AddDays(1))).Count);
            Assert.Equal(4, (await service2.GetMovimientosAsync(null, "Arr", DateTime.Today, DateTime.Today.AddDays(1))).Count);
            Assert.Empty(await service2.GetMovimientosAsync(null, "Leche", DateTime.Today, DateTime.Today.AddDays(1)));
        }
    }
}
