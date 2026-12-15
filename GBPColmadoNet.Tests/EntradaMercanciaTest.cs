using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.Tests
{
    /// <summary>
    /// Reglas de la cantidad por recibir: el stock solo entra con una entrada por la cantidad exacta
    /// que definió el administrador.
    /// </summary>
    public class EntradaMercanciaTest
    {
        private static async Task<string> Sembrar(decimal stock, decimal porRecibir)
        {
            var db = TestDbContextFactory.NewDataBaseName();
            await using var ctx = TestDbContextFactory.CreateContext(db);
            ctx.Productos.Add(new Producto
            {
                ProductoId = 1, Nombre = "Galletas", CodigoBarras = "000002", PrecioCompra = 90m, PrecioVenta = 108m,
                Stock = stock, CantidadPorRecibir = porRecibir, FechaPorRecibir = porRecibir > 0 ? DateTime.Now : null, Activo = true
            });
            await ctx.SaveChangesAsync();
            return db;
        }

        private static async Task<Producto> Leer(string db)
        {
            await using var ctx = TestDbContextFactory.CreateContext(db);
            return (await new ProductoService(ctx).Buscar(1))!;
        }

        [Fact]
        public async Task RegistrarEntrada_CantidadExacta_SumaAlStockYLimpiaLoPendiente()
        {
            var db = await Sembrar(stock: 5m, porRecibir: 24m);
            await using (var ctx = TestDbContextFactory.CreateContext(db))
            {
                var r = await new ProductoService(ctx).RegistrarEntradaAsync(1, 24m);
                Assert.Equal(ResultadoEntrada.Registrada, r);
            }
            var p = await Leer(db);
            Assert.Equal(29m, p.Stock);
            Assert.Equal(0m, p.CantidadPorRecibir);
            Assert.Null(p.FechaPorRecibir);
        }

        [Theory]
        [InlineData(23)]
        [InlineData(25)]
        [InlineData(240)]
        public async Task RegistrarEntrada_CantidadDistinta_NoCambiaNada(int contada)
        {
            var db = await Sembrar(stock: 5m, porRecibir: 24m);
            await using (var ctx = TestDbContextFactory.CreateContext(db))
            {
                var r = await new ProductoService(ctx).RegistrarEntradaAsync(1, contada);
                Assert.Equal(ResultadoEntrada.CantidadNoCoincide, r);
            }
            var p = await Leer(db);
            Assert.Equal(5m, p.Stock);
            Assert.Equal(24m, p.CantidadPorRecibir);
        }

        [Fact]
        public async Task RegistrarEntrada_SinNadaPorRecibir_NoDejaEntrar()
        {
            var db = await Sembrar(stock: 5m, porRecibir: 0m);
            await using (var ctx = TestDbContextFactory.CreateContext(db))
            {
                var r = await new ProductoService(ctx).RegistrarEntradaAsync(1, 10m);
                Assert.Equal(ResultadoEntrada.SinMercanciaPorRecibir, r);
            }
            Assert.Equal(5m, (await Leer(db)).Stock);
        }

        [Fact]
        public async Task RegistrarEntrada_ProductoInexistente()
        {
            var db = await Sembrar(stock: 0m, porRecibir: 10m);
            await using var ctx = TestDbContextFactory.CreateContext(db);
            Assert.Equal(ResultadoEntrada.ProductoNoEncontrado, await new ProductoService(ctx).RegistrarEntradaAsync(99, 10m));
        }

        [Fact]
        public async Task DefinirPorRecibir_PoneFechaYConCeroLaCancela()
        {
            var db = await Sembrar(stock: 0m, porRecibir: 0m);
            await using (var ctx = TestDbContextFactory.CreateContext(db))
                Assert.True(await new ProductoService(ctx).DefinirPorRecibirAsync(1, 12m));
            var p = await Leer(db);
            Assert.Equal(12m, p.CantidadPorRecibir);
            Assert.NotNull(p.FechaPorRecibir);

            await using (var ctx = TestDbContextFactory.CreateContext(db))
                Assert.True(await new ProductoService(ctx).DefinirPorRecibirAsync(1, 0m));
            p = await Leer(db);
            Assert.Equal(0m, p.CantidadPorRecibir);
            Assert.Null(p.FechaPorRecibir);
        }

        [Fact]
        public async Task DefinirPorRecibir_Negativa_Falla()
        {
            var db = await Sembrar(stock: 0m, porRecibir: 0m);
            await using var ctx = TestDbContextFactory.CreateContext(db);
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => new ProductoService(ctx).DefinirPorRecibirAsync(1, -1m));
        }

        [Fact]
        public async Task ModificarDatos_NoTocaElStock_AunqueElFormularioTengaUnValorViejo()
        {
            var db = await Sembrar(stock: 5m, porRecibir: 0m);
            // Mientras el formulario estaba abierto, almacén registró ventas/entradas: stock real 40.
            await using (var ctx = TestDbContextFactory.CreateContext(db))
            {
                var real = await ctx.Productos.FindAsync(1);
                real!.Stock = 40m;
                await ctx.SaveChangesAsync();
            }
            var datosViejos = await Leer(db);
            datosViejos.Stock = 5m; // valor viejo del formulario
            datosViejos.Nombre = "Galletas princesas";
            datosViejos.PrecioVenta = 110m;

            await using (var ctx = TestDbContextFactory.CreateContext(db))
                Assert.True(await new ProductoService(ctx).ModificarDatosAsync(datosViejos, cantidadPorRecibir: null));

            var p = await Leer(db);
            Assert.Equal(40m, p.Stock);
            Assert.Equal("Galletas princesas", p.Nombre);
            Assert.Equal(110m, p.PrecioVenta);
            Assert.Equal(0m, p.CantidadPorRecibir);
        }

        [Fact]
        public async Task ModificarDatos_ConCantidadPorRecibir_LaDefine()
        {
            var db = await Sembrar(stock: 5m, porRecibir: 0m);
            var datos = await Leer(db);
            await using (var ctx = TestDbContextFactory.CreateContext(db))
                Assert.True(await new ProductoService(ctx).ModificarDatosAsync(datos, cantidadPorRecibir: 36m));
            var p = await Leer(db);
            Assert.Equal(36m, p.CantidadPorRecibir);
            Assert.Equal(5m, p.Stock);
        }
    }
}
