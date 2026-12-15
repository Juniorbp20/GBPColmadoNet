using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.Tests
{
    public class UnidadVentaTest
    {
        [Theory]
        [InlineData("Unidad", 3, true)]
        [InlineData("Unidad", 1.5, false)]
        [InlineData("Paquete", 2, true)]
        [InlineData("Paquete", 0.5, false)]
        [InlineData("Libra", 1.5, true)]
        [InlineData("Onza", 0.25, true)]
        [InlineData("Libra", 0, false)]
        public void CantidadValida_SegunUnidad(string unidad, double cantidad, bool esperado)
        {
            Assert.Equal(esperado, UnidadVenta.CantidadValida(unidad, (decimal)cantidad));
        }

        [Theory]
        [InlineData("Unidad", null, false)]
        [InlineData("Libra", null, false)]
        [InlineData("Paquete", 12, false)]
        [InlineData("Paquete", null, true)]
        [InlineData("Paquete", 1, true)]
        [InlineData("Caja", null, true)]
        [InlineData(null, null, true)]
        public void ErrorUnidad_ExigePaqueteConUnidades(string? unidad, int? porPaquete, bool hayError)
        {
            Assert.Equal(hayError, ProductoService.ErrorUnidad(unidad, porPaquete) != null);
        }

        [Fact]
        public void UnidadTexto_DescribePaquete()
        {
            Assert.Equal("Paquete de 12", new Producto { Nombre = "G", UnidadVenta = UnidadVenta.Paquete, UnidadesPorPaquete = 12 }.UnidadTexto);
            Assert.Equal("Libra", new Producto { Nombre = "A", UnidadVenta = UnidadVenta.Libra }.UnidadTexto);
            Assert.Equal("Unidad", new Producto { Nombre = "B" }.UnidadTexto);
        }

        private static async Task<string> SeedAsync()
        {
            var dbName = Guid.NewGuid().ToString();
            await using var c = TestDbContextFactory.CreateContext(dbName);
            c.Productos.Add(new Producto { ProductoId = 1, Nombre = "Galletas paquete", PrecioVenta = 100, Stock = 10, Activo = true, UnidadVenta = UnidadVenta.Paquete, UnidadesPorPaquete = 12 });
            c.Productos.Add(new Producto { ProductoId = 2, Nombre = "Arroz", PrecioVenta = 35, Stock = 50, Activo = true, UnidadVenta = UnidadVenta.Libra });
            await c.SaveChangesAsync();
            return dbName;
        }

        [Fact]
        public async Task Venta_PorPeso_AceptaDecimalesYDescuenta()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);
            var r = await new VentasService(context).ProcesarVentaAsync(new SolicitudVenta
            {
                UsuarioId = 1, TipoPago = TiposPago.Efectivo, MontoRecibido = 100m,
                Lineas = [new LineaVenta(2, 2.5m, 35m, 0m)]
            });

            Assert.True(r.Exito, r.Error);
            await using var verify = TestDbContextFactory.CreateContext(db);
            Assert.Equal(47.5m, (await verify.Productos.FindAsync(2))!.Stock);
        }

        [Fact]
        public async Task Venta_PaqueteConDecimales_FallaSinTocarStock()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);
            var r = await new VentasService(context).ProcesarVentaAsync(new SolicitudVenta
            {
                UsuarioId = 1, TipoPago = TiposPago.Efectivo, MontoRecibido = 500m,
                Lineas = [new LineaVenta(1, 1.5m, 100m, 0m)]
            });

            Assert.False(r.Exito);
            Assert.Contains("entera", r.Error);
            await using var verify = TestDbContextFactory.CreateContext(db);
            Assert.Equal(10m, (await verify.Productos.FindAsync(1))!.Stock);
        }

        [Fact]
        public async Task PorRecibir_PaqueteConDecimales_Rechaza()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);
            var service = new ProductoService(context);

            await Assert.ThrowsAsync<ArgumentException>(() => service.DefinirPorRecibirAsync(1, 2.5m));
            Assert.True(await service.DefinirPorRecibirAsync(2, 12.75m));
        }

        [Fact]
        public async Task ModificarDatos_GuardaUnidadYLimpiaPaqueteSiYaNoLoEs()
        {
            var db = await SeedAsync();
            await using (var context = TestDbContextFactory.CreateContext(db))
            {
                var datos = (await context.Productos.FindAsync(1))!;
                context.ChangeTracker.Clear();
                datos.UnidadVenta = UnidadVenta.Unidad; // el formulario conserva el 12 viejo
                await new ProductoService(context).ModificarDatosAsync(datos, null);
            }

            await using var verify = TestDbContextFactory.CreateContext(db);
            var p = (await verify.Productos.FindAsync(1))!;
            Assert.Equal(UnidadVenta.Unidad, p.UnidadVenta);
            Assert.Null(p.UnidadesPorPaquete);
            Assert.Equal(10m, p.Stock);
        }
    }
}
