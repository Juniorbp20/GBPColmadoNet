using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Tests
{
    public class PaquetesYMinimosTest
    {
        // 1: galletas sueltas (Unidad), 2: paquete de 12 que se abre en 1, 3: paquete sin suelto, 4: arroz por libra
        private static async Task<string> SeedAsync(decimal sueltas = 2, decimal paquetes = 5)
        {
            var db = TestDbContextFactory.NewDataBaseName();
            await using var c = TestDbContextFactory.CreateContext(db);
            c.Productos.AddRange(
                new Producto { ProductoId = 1, Nombre = "Galleta suelta", PrecioVenta = 10, Stock = sueltas, Activo = true },
                new Producto { ProductoId = 2, Nombre = "Galletas paquete", PrecioVenta = 100, Stock = paquetes, Activo = true,
                               UnidadVenta = UnidadVenta.Paquete, UnidadesPorPaquete = 12, ProductoSueltoId = 1 },
                new Producto { ProductoId = 3, Nombre = "Salami paquete", PrecioVenta = 90, Stock = 4, Activo = true,
                               UnidadVenta = UnidadVenta.Paquete, UnidadesPorPaquete = 6 },
                new Producto { ProductoId = 4, Nombre = "Arroz", PrecioVenta = 35, Stock = 3.5m, Activo = true,
                               UnidadVenta = UnidadVenta.Libra, StockMinimo = 10 });
            await c.SaveChangesAsync();
            return db;
        }

        private static async Task<decimal> StockAsync(string db, int id)
        {
            await using var c = TestDbContextFactory.CreateContext(db);
            return (await c.Productos.FindAsync(id))!.Stock ?? 0;
        }

        [Fact]
        public async Task AbrirPaquete_PasaLasUnidadesAlSuelto_YDejaDosMovimientos()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);

            Assert.Equal(ResultadoAbrirPaquete.Abierto, await new ProductoService(context).AbrirPaqueteAsync(2, 2));

            Assert.Equal(3m, await StockAsync(db, 2));
            Assert.Equal(26m, await StockAsync(db, 1));
            await using var verify = TestDbContextFactory.CreateContext(db);
            var movs = await verify.MovimientosInventario.OrderBy(m => m.ProductoId).ToListAsync();
            Assert.Equal(2, movs.Count);
            Assert.All(movs, m => Assert.Equal(TiposMovimiento.PaqueteAbierto, m.Tipo));
            Assert.Equal(24m, movs[0].Cantidad);
            Assert.Equal(-2m, movs[1].Cantidad);
        }

        [Theory]
        [InlineData(2, 6, ResultadoAbrirPaquete.StockInsuficiente)]
        [InlineData(2, 1.5, ResultadoAbrirPaquete.CantidadInvalida)]
        [InlineData(2, 0, ResultadoAbrirPaquete.CantidadInvalida)]
        [InlineData(3, 1, ResultadoAbrirPaquete.SinProductoSuelto)]
        [InlineData(1, 1, ResultadoAbrirPaquete.NoEsPaquete)]
        [InlineData(99, 1, ResultadoAbrirPaquete.ProductoNoEncontrado)]
        public async Task AbrirPaquete_Rechaza_SinTocarStock(int id, double cantidad, ResultadoAbrirPaquete esperado)
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);

            Assert.Equal(esperado, await new ProductoService(context).AbrirPaqueteAsync(id, (decimal)cantidad));

            Assert.Equal(2m, await StockAsync(db, 1));
            Assert.Equal(5m, await StockAsync(db, 2));
            await using var verify = TestDbContextFactory.CreateContext(db);
            Assert.Empty(verify.MovimientosInventario);
        }

        [Fact]
        public async Task PaqueteParaSuelto_SoloSiTieneStock()
        {
            var db = await SeedAsync();
            await using (var context = TestDbContextFactory.CreateContext(db))
                Assert.Equal(2, (await new ProductoService(context).PaqueteParaAsync(1))?.ProductoId);

            var sinPaquetes = await SeedAsync(paquetes: 0);
            await using (var context = TestDbContextFactory.CreateContext(sinPaquetes))
                Assert.Null(await new ProductoService(context).PaqueteParaAsync(1));
        }

        [Fact]
        public async Task PorPedir_UsaElMinimoDeCadaProducto()
        {
            // Galleta suelta: 2 ≤ 5 (predeterminado). Paquete: 5 ≤ 5. Salami: 4 ≤ 5. Arroz: 3.5 ≤ 10.
            var db = await SeedAsync(sueltas: 2, paquetes: 6);
            await using var context = TestDbContextFactory.CreateContext(db);

            var lista = await new ProductoService(context).GetPorPedirAsync();

            Assert.Equal(new[] { 1, 3, 4 }, lista.Select(p => p.ProductoId).OrderBy(i => i));
        }

        [Theory]
        [InlineData(null, 2.0, "Unidad", 8.0)]     // mínimo 5 → objetivo 10
        [InlineData(10.0, 3.5, "Libra", 16.5)]  // por peso acepta decimales
        [InlineData(10.0, 3.5, "Unidad", 17.0)]   // entero hacia arriba
        [InlineData(0.0, 0.0, "Unidad", 1.0)]       // sin mínimo: al menos 1
        [InlineData(5.0, -2.0, "Unidad", 10.0)]     // stock negativo cuenta como 0
        public void CantidadSugerida_LlegaAlDobleDelMinimo(double? minimo, double stock, string unidad, double esperado)
        {
            var p = new Producto { Nombre = "X", StockMinimo = (decimal?)minimo, Stock = (decimal)stock, UnidadVenta = unidad };
            Assert.Equal((decimal)esperado, ProductoService.CantidadSugerida(p));
        }

        [Fact]
        public async Task ModificarDatos_GuardaMinimoYVinculo_YLoQuitaSiYaNoEsPaquete()
        {
            var db = await SeedAsync();
            await using (var context = TestDbContextFactory.CreateContext(db))
            {
                var datos = (await context.Productos.FindAsync(3))!;
                context.ChangeTracker.Clear();
                datos.ProductoSueltoId = 1;
                datos.StockMinimo = 2;
                await new ProductoService(context).ModificarDatosAsync(datos, null);
            }
            await using (var c = TestDbContextFactory.CreateContext(db))
            {
                var p = (await c.Productos.FindAsync(3))!;
                Assert.Equal(1, p.ProductoSueltoId);
                Assert.Equal(2m, p.StockMinimo);
            }

            await using (var context = TestDbContextFactory.CreateContext(db))
            {
                var datos = (await context.Productos.FindAsync(3))!;
                context.ChangeTracker.Clear();
                datos.UnidadVenta = UnidadVenta.Unidad;
                await new ProductoService(context).ModificarDatosAsync(datos, null);
            }
            await using var verify = TestDbContextFactory.CreateContext(db);
            Assert.Null((await verify.Productos.FindAsync(3))!.ProductoSueltoId);
        }

        [Fact]
        public async Task Dashboard_StockCritico_RespetaElMinimoDeCadaProducto()
        {
            var db = await SeedAsync(sueltas: 2, paquetes: 6);
            await using var context = TestDbContextFactory.CreateContext(db);

            var r = await new DashboardService(context).ObtenerResumenAsync();

            Assert.Equal(3, r.StockCritico); // suelta (2 ≤ 5), salami (4 ≤ 5), arroz (3.5 ≤ 10)
        }
    }
}
