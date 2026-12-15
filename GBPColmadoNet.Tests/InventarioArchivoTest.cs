using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Tests
{
    public class InventarioArchivoTest : IDisposable
    {
        private readonly string _carpeta = Path.Combine(Path.GetTempPath(), "gbp_inv_" + Guid.NewGuid().ToString("N"));

        public InventarioArchivoTest() => Directory.CreateDirectory(_carpeta);
        public void Dispose() { try { Directory.Delete(_carpeta, true); } catch { } }

        private static async Task<string> SeedAsync()
        {
            var db = TestDbContextFactory.NewDataBaseName();
            await using var c = TestDbContextFactory.CreateContext(db);
            c.Categorias.Add(new Categoria { CategoriaId = 1, Nombre = "Granos" });
            c.Proveedores.Add(new Proveedore { ProveedorId = 1, Nombre = "Distribuidora Caribe" });
            c.Productos.Add(new Producto { ProductoId = 1, CodigoBarras = "111", Nombre = "Arroz", PrecioCompra = 25, PrecioVenta = 35,
                Stock = 40, TasaItbis = 0, CategoriaId = 1, ProveedorId = 1, Activo = true, UnidadVenta = UnidadVenta.Libra, StockMinimo = 10 });
            await c.SaveChangesAsync();
            return db;
        }

        private static List<string[]> Tabla(params string[] lineas) => InventarioArchivoService.LeerTexto(string.Join("\n", lineas));

        [Theory]
        [InlineData("1,500.50", 1500.50)]
        [InlineData("1.500,50", 1500.50)]
        [InlineData("1,500", 1500)]
        [InlineData("2,5", 2.5)]
        [InlineData("0,75", 0.75)]
        [InlineData("RD$ 95", 95)]
        [InlineData("18%", 18)]
        [InlineData("1.500.000", 1500000)]
        [InlineData("-3", -3)]
        public void Numero_EntiendeLosFormatosComunes(string texto, double esperado)
        {
            Assert.True(InventarioArchivoService.TryNumero(texto, out decimal v));
            Assert.Equal((decimal)esperado, v);
        }

        [Fact]
        public void LeerTexto_DetectaSeparadorYRespetaComillas()
        {
            var t = Tabla("Código;Nombre;Precio de venta", "1;\"Pan; sobao\";10,5", "2;\"Dice \"\"hola\"\"\";3");
            Assert.Equal(new[] { "1", "Pan; sobao", "10,5" }, t[1]);
            Assert.Equal("Dice \"hola\"", t[2][1]);

            var tab = Tabla("Código\tNombre\tPrecio", "9\tLeche\t80");
            Assert.Equal("Leche", tab[1][1]);
        }

        [Fact]
        public async Task Revisar_ColumnasEnOtroOrdenYConOtrosNombres()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);
            var filas = await new InventarioArchivoService(context).RevisarAsync(Tabla(
                "PRECIO,descripcion,Codigo de barras,Unidad,Existencia",
                "150,Galletas,222,Paquete de 12,6"));

            var f = Assert.Single(filas);
            Assert.True(f.Valida, f.Observaciones);
            Assert.Equal("Nuevo", f.Accion);
            Assert.Equal(UnidadVenta.Paquete, f.UnidadVenta);
            Assert.Equal(12, f.UnidadesPorPaquete);
            Assert.Equal(150m, f.PrecioVenta);
            Assert.Equal(6m, f.Stock);
        }

        [Fact]
        public async Task Revisar_SinColumnaObligatoria_ExplicaCual()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);
            var ex = await Assert.ThrowsAsync<FormatException>(() =>
                new InventarioArchivoService(context).RevisarAsync(Tabla("Nombre,Precio", "Pan,10")));
            Assert.Contains("Código", ex.Message);
        }

        [Fact]
        public async Task Revisar_MarcaErroresPorFila()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);
            var filas = await new InventarioArchivoService(context).RevisarAsync(Tabla(
                "Código,Nombre,Se vende por,Unidades por paquete,Precio de venta,ITBIS (%),Stock",
                "300,Pan,,,10,18,5",
                ",Sin código,,,10,,",
                "300,Repetido,,,10,,",
                "301,Malo,Caja,,10,,",
                "302,Paquete sin unidades,Paquete,,10,,",
                "303,Itbis raro,,,10,16,",
                "304,Precio texto,,,diez,,",
                "305,Medio huevo,Unidad,,10,,1.5",
                "306,Arroz suelto,Libra,,35,0.18,2.5",
                ",,,,,,"));

            Assert.Equal(9, filas.Count); // la fila vacía se salta
            Assert.True(filas[0].Valida);
            Assert.Contains("Falta el código", filas[1].Errores);
            Assert.Contains(filas[2].Errores, e => e.Contains("línea 2"));
            Assert.Contains(filas[3].Errores, e => e.Contains("no es una unidad"));
            Assert.Contains("Falta cuántas unidades trae el paquete", filas[4].Errores);
            Assert.Contains(filas[5].Errores, e => e.Contains("ITBIS"));
            Assert.Contains(filas[6].Errores, e => e.Contains("no es un número"));
            Assert.Contains(filas[7].Errores, e => e.Contains("entero"));
            Assert.True(filas[8].Valida, filas[8].Observaciones);
            Assert.Equal(18m, filas[8].TasaItbis);
        }

        [Fact]
        public async Task Importar_CreaProductosCategoriasYProveedores_ConSaldoInicial()
        {
            var db = await SeedAsync();
            await using (var context = TestDbContextFactory.CreateContext(db))
            {
                var service = new InventarioArchivoService(context);
                var filas = await service.RevisarAsync(Tabla(
                    "Código,Nombre,Categoría,Proveedor,Se vende por,Unidades por paquete,Precio de compra,Precio de venta,ITBIS (%),Stock,Stock mínimo",
                    "222,Galletas,Galletas,Nestlé,Paquete,12,90,150,18,6,2",
                    "333,Sal,granos,distribuidora caribe,,,5,10,,0,",
                    "444,Con error,,,,,,,,,"));
                var r = await service.ImportarAsync(filas);

                Assert.Equal(new ResultadoImportacion(2, 0, 1, 1), r);
            }

            await using var v = TestDbContextFactory.CreateContext(db);
            var galletas = await v.Productos.Include(p => p.Categoria).Include(p => p.Proveedor).SingleAsync(p => p.CodigoBarras == "222");
            Assert.Equal(6m, galletas.Stock);
            Assert.Equal(12, galletas.UnidadesPorPaquete);
            Assert.Equal("Nestlé", galletas.Proveedor!.Nombre);
            var sal = await v.Productos.SingleAsync(p => p.CodigoBarras == "333");
            Assert.Equal(1, sal.CategoriaId);   // "granos" = "Granos"
            Assert.Equal(1, sal.ProveedorId);
            Assert.Equal(18m, sal.TasaItbis);   // vacío = 18
            Assert.Null(sal.StockMinimo);       // vacío = predeterminado
            Assert.False(await v.Productos.AnyAsync(p => p.CodigoBarras == "444"));

            var mov = await v.MovimientosInventario.SingleAsync();
            Assert.Equal(galletas.ProductoId, mov.ProductoId);
            Assert.Equal(TiposMovimiento.SaldoInicial, mov.Tipo);
            Assert.Equal(6m, mov.Cantidad);
        }

        [Fact]
        public async Task Importar_ProductoExistente_ActualizaDatosPeroNoElStock()
        {
            var db = await SeedAsync();
            await using (var context = TestDbContextFactory.CreateContext(db))
            {
                var service = new InventarioArchivoService(context);
                var filas = await service.RevisarAsync(Tabla(
                    "Código,Nombre,Categoría,Precio de compra,Precio de venta,Stock,Stock mínimo",
                    "111,Arroz selecto,,,38,999,"));
                var f = Assert.Single(filas);
                Assert.Equal("Actualizar", f.Accion);
                Assert.Contains(f.Avisos, a => a.Contains("stock no cambia"));

                Assert.Equal(new ResultadoImportacion(0, 1, 0, 0), await service.ImportarAsync(filas));
            }

            await using var v = TestDbContextFactory.CreateContext(db);
            var p = await v.Productos.SingleAsync();
            Assert.Equal("Arroz selecto", p.Nombre);
            Assert.Equal(38m, p.PrecioVenta);
            Assert.Equal(40m, p.Stock);           // no cambia
            Assert.Equal(25m, p.PrecioCompra);    // celda vacía: se queda igual
            Assert.Equal(1, p.CategoriaId);
            Assert.Equal(10m, p.StockMinimo);
            Assert.Equal(UnidadVenta.Libra, p.UnidadVenta);
            Assert.Empty(v.MovimientosInventario);
        }

        [Theory]
        [InlineData("inventario.xlsx")]
        [InlineData("inventario.csv")]
        [InlineData("inventario.txt")]
        public async Task Exportar_YVolverAImportar_DaLosMismosDatos(string archivo)
        {
            var db = await SeedAsync();
            string ruta = Path.Combine(_carpeta, archivo);
            await using (var context = TestDbContextFactory.CreateContext(db))
            {
                var service = new InventarioArchivoService(context);
                InventarioArchivoService.Exportar(ruta, "Inventario", InventarioArchivoService.Encabezados, await service.FilasInventarioAsync());
            }

            await using var c2 = TestDbContextFactory.CreateContext(db);
            var filas = await new InventarioArchivoService(c2).PrepararAsync(ruta);
            var f = Assert.Single(filas);
            Assert.True(f.Valida, f.Observaciones);
            Assert.Equal("Actualizar", f.Accion);
            Assert.Empty(f.Avisos);
            Assert.Equal("111", f.Codigo);
            Assert.Equal("Arroz", f.Nombre);
            Assert.Equal("Granos", f.Categoria);
            Assert.Equal(UnidadVenta.Libra, f.UnidadVenta);
            Assert.Equal(25m, f.PrecioCompra);
            Assert.Equal(35m, f.PrecioVenta);
            Assert.Equal(0m, f.TasaItbis);
            Assert.Equal(40m, f.Stock);
            Assert.Equal(10m, f.StockMinimo);
        }

        [Fact]
        public async Task Plantilla_SeLeeSinErrores()
        {
            var db = await SeedAsync();
            string ruta = Path.Combine(_carpeta, "plantilla.xlsx");
            InventarioArchivoService.CrearPlantilla(ruta);

            await using var context = TestDbContextFactory.CreateContext(db);
            var filas = await new InventarioArchivoService(context).PrepararAsync(ruta);

            Assert.Equal(2, filas.Count);
            Assert.All(filas, f => Assert.True(f.Valida, f.Observaciones));
            Assert.Equal(12, filas[0].UnidadesPorPaquete);
        }

        [Fact]
        public void Xls_Antiguo_PideGuardarComoXlsx()
        {
            string ruta = Path.Combine(_carpeta, "viejo.xls");
            File.WriteAllText(ruta, "x");
            var ex = Assert.Throws<FormatException>(() => InventarioArchivoService.LeerTabla(ruta));
            Assert.Contains(".xlsx", ex.Message);
        }

        [Fact]
        public void Csv_DeExcelEnWindows1252_LeeLasTildes()
        {
            string ruta = Path.Combine(_carpeta, "latin.csv");
            File.WriteAllBytes(ruta, System.Text.Encoding.Latin1.GetBytes("Código;Nombre;Precio de venta\n1;Café;95\n"));
            var t = InventarioArchivoService.LeerTabla(ruta);
            Assert.Equal("Código", t[0][0]);
            Assert.Equal("Café", t[1][1]);
        }
    }
}
