using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.Tests
{
    public class ReportesServiceTest
    {
        private static readonly DateTime Lunes = new(2026, 12, 7);

        // Arroz (Granos, costo 25, precio 35, por libra), Leche (Lácteos, costo 60, precio 80, ITBIS 18),
        // Café (sin categoría, con stock y sin ventas). Dos cajeros.
        private static async Task<string> SeedAsync()
        {
            var db = TestDbContextFactory.NewDataBaseName();
            await using var c = TestDbContextFactory.CreateContext(db);
            c.Categorias.AddRange(new Categoria { CategoriaId = 1, Nombre = "Granos" }, new Categoria { CategoriaId = 2, Nombre = "Lácteos" });
            c.Usuarios.AddRange(
                new Usuario { UsuarioId = 1, Username = "ana", PasswordHash = "x", Rol = "Cajero" },
                new Usuario { UsuarioId = 2, Username = "luis", PasswordHash = "x", Rol = "Cajero" });
            c.Productos.AddRange(
                new Producto { ProductoId = 1, CodigoBarras = "1", Nombre = "Arroz", CategoriaId = 1, PrecioCompra = 25, PrecioVenta = 35, Stock = 50, TasaItbis = 0, Activo = true, UnidadVenta = UnidadVenta.Libra },
                new Producto { ProductoId = 2, CodigoBarras = "2", Nombre = "Leche", CategoriaId = 2, PrecioCompra = 60, PrecioVenta = 80, Stock = 10, TasaItbis = 18, Activo = true },
                new Producto { ProductoId = 3, CodigoBarras = "3", Nombre = "Café", PrecioCompra = 100, PrecioVenta = 150, Stock = 4, TasaItbis = 18, Activo = true });

            // Lunes: ana vende 2 lb de arroz (70) y 1 leche (80 + 14.40 ITBIS), con 4.40 de descuento.
            c.Ventas.Add(new Venta
            {
                VentaId = 1, Fecha = Lunes.AddHours(9), UsuarioId = 1, TotalNeto = 150 - 4.40m, TotalItbis = 14.40m,
                VentasDetalles =
                {
                    new VentasDetalle { ProductoId = 1, Cantidad = 2, PrecioUnitario = 35, TasaItbis = 0 },
                    new VentasDetalle { ProductoId = 2, Cantidad = 1, PrecioUnitario = 80, TasaItbis = 18 },
                },
            });
            // Miércoles: luis vende 0.5 lb de arroz.
            c.Ventas.Add(new Venta
            {
                VentaId = 2, Fecha = Lunes.AddDays(2).AddHours(18), UsuarioId = 2, TotalNeto = 17.50m, TotalItbis = 0,
                VentasDetalles = { new VentasDetalle { ProductoId = 1, Cantidad = 0.5m, PrecioUnitario = 35, TasaItbis = 0 } },
            });
            // Fuera del período: la semana anterior vendió café.
            c.Ventas.Add(new Venta
            {
                VentaId = 3, Fecha = Lunes.AddDays(-3), UsuarioId = 1, TotalNeto = 150, TotalItbis = 27,
                VentasDetalles = { new VentasDetalle { ProductoId = 3, Cantidad = 1, PrecioUnitario = 150, TasaItbis = 18 } },
            });
            c.Devoluciones.Add(new Devolucion { VentaId = 1, ProductoNombre = "Leche", Cantidad = 1, MontoReembolsado = 94.40m, FechaRegistro = Lunes.AddDays(1) });
            c.Clientes.Add(new Cliente { ClienteId = 1, Nombre = "María", Activo = true });
            c.CuentasPorCobrars.Add(new CuentasPorCobrar { Id = 1, ClienteId = 1, VentaId = 2, MontoDeuda = 17.50m, Estado = "Pendiente", FechaRegistro = Lunes.AddDays(2) });
            c.Abonos.Add(new Abono { AbonoId = 1, CuentaPorCobrarId = 1, Monto = 10, UsuarioId = 1, Fecha = Lunes.AddDays(3) });
            await c.SaveChangesAsync();
            return db;
        }

        private static async Task<ReportesService> ServicioAsync()
        {
            var db = await SeedAsync();
            return new ReportesService(TestDbContextFactory.CreateContext(db));
        }

        [Fact]
        public async Task Resumen_DeLaSemana()
        {
            var r = await (await ServicioAsync()).ResumenAsync(Lunes, Lunes.AddDays(6));

            Assert.Equal(2, r.Ventas);
            Assert.Equal(145.60m + 14.40m + 17.50m, r.Vendido);
            Assert.Equal(14.40m, r.Itbis);
            Assert.Equal(4.40m, r.Descuentos);
            Assert.Equal(2.5m * 25 + 60, r.Costo);                // 122.50
            Assert.Equal(145.60m + 17.50m - 122.50m, r.Ganancia);   // 40.60
            Assert.Equal(88.75m, r.TicketPromedio);
            Assert.Equal(1, r.Devoluciones);
            Assert.Equal(94.40m, r.Devuelto);
            Assert.Equal(17.50m, r.FiadoNuevo);
            Assert.Equal(10m, r.Abonos);
        }

        [Fact]
        public async Task Resumen_FechasAlReves_DaLoMismo()
        {
            var s = await ServicioAsync();
            Assert.Equal(await s.ResumenAsync(Lunes, Lunes.AddDays(6)), await s.ResumenAsync(Lunes.AddDays(6), Lunes));
        }

        [Fact]
        public async Task PorDia_IncluyeDiasSinVentas()
        {
            var dias = await (await ServicioAsync()).VentasPorDiaAsync(Lunes, Lunes.AddDays(6));

            Assert.Equal(7, dias.Count);
            Assert.Equal(1, dias[0].Ventas);
            Assert.Equal(160m, dias[0].Vendido);
            Assert.Equal(145.60m - 110m, dias[0].Ganancia);
            Assert.Equal(0, dias[1].Ventas);
            Assert.Equal(17.50m, dias[2].Vendido);
        }

        [Fact]
        public async Task ProductosVendidos_OrdenadosPorVenta()
        {
            var filas = await (await ServicioAsync()).ProductosVendidosAsync(Lunes, Lunes.AddDays(6));

            Assert.Equal(new[] { "Arroz", "Leche" }, filas.Select(f => f.Producto));
            var arroz = filas[0];
            Assert.Equal(2.5m, arroz.Cantidad);
            Assert.Equal(87.50m, arroz.Vendido);
            Assert.Equal(62.50m, arroz.Costo);
            Assert.Equal(25m, arroz.Ganancia);
            Assert.Equal(52.2m, arroz.Porcentaje);   // 87.50 de 167.50
            Assert.Equal(UnidadVenta.Libra, arroz.SeVendePor);
        }

        [Fact]
        public async Task PorCategoria_YPorCajero()
        {
            var s = await ServicioAsync();

            var cat = await s.VentasPorCategoriaAsync(Lunes, Lunes.AddDays(6));
            Assert.Equal(new[] { "Granos", "Lácteos" }, cat.Select(c => c.Categoria));
            Assert.Equal(20m, cat[1].Ganancia);

            var cajeros = await s.VentasPorCajeroAsync(Lunes, Lunes.AddDays(6));
            Assert.Equal(new[] { "ana", "luis" }, cajeros.Select(c => c.Usuario));
            Assert.Equal(160m, cajeros[0].Vendido);
            Assert.Equal(1, cajeros[1].Ventas);
        }

        [Fact]
        public async Task InventarioValorizado()
        {
            var filas = await (await ServicioAsync()).InventarioValorizadoAsync();

            Assert.Equal(3, filas.Count);
            var arroz = filas.Single(f => f.Producto == "Arroz");
            Assert.Equal(1250m, arroz.ValorCosto);
            Assert.Equal(1750m, arroz.ValorVenta);
            Assert.Equal("Sin categoría", filas.Single(f => f.Producto == "Café").Categoria);
        }

        [Fact]
        public async Task SinVentas_MuestraLaUltimaVentaAunqueSeaDeAntes()
        {
            var filas = await (await ServicioAsync()).SinVentasAsync(Lunes, Lunes.AddDays(6));

            var cafe = Assert.Single(filas);
            Assert.Equal("Café", cafe.Producto);
            Assert.Equal(400m, cafe.ValorCosto);
            Assert.Equal(Lunes.AddDays(-3), cafe.UltimaVenta);
        }

        [Fact]
        public async Task PeriodoSinVentas_TodoEnCero()
        {
            var s = await ServicioAsync();
            var r = await s.ResumenAsync(Lunes.AddDays(30), Lunes.AddDays(31));
            Assert.Equal(0, r.Ventas);
            Assert.Equal(0m, r.TicketPromedio);
            Assert.Equal(0m, r.Margen);
            Assert.Empty(await s.ProductosVendidosAsync(Lunes.AddDays(30), Lunes.AddDays(31)));
        }
    }
}
