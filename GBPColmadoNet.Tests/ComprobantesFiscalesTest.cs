using GBPColmadoNet.Core.Services;
using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Tests
{
    /// <summary>NCF: cada venta toma el siguiente número de su secuencia y nunca se repite.</summary>
    public class ComprobantesFiscalesTest
    {
        private static async Task<string> SeedAsync()
        {
            var db = TestDbContextFactory.NewDataBaseName();
            await using var c = TestDbContextFactory.CreateContext(db);
            c.Productos.Add(new Producto { ProductoId = 1, Nombre = "Arroz", PrecioVenta = 100, TasaItbis = 18, Stock = 50, Activo = true });
            await c.SaveChangesAsync();
            return db;
        }

        private static SolicitudVenta Venta(string? tipo, string? rnc = null, string? razon = null) => new()
        {
            UsuarioId = 1, TipoPago = TiposPago.Efectivo, MontoRecibido = 1000, Lineas = [new LineaVenta(1, 1, 100m, 18m)],
            TipoNcf = tipo, RncCliente = rnc, RazonSocial = razon,
        };

        [Fact]
        public async Task CadaVenta_TomaElSiguienteNumero_YSeAgotaLaSecuencia()
        {
            var db = await SeedAsync();
            await using var c = TestDbContextFactory.CreateContext(db);
            var ncf = new NcfService(c);
            Assert.Null(await ncf.AgregarAsync(TiposNcf.Consumo, 1, 2, DateTime.Today.AddYears(1)));
            Assert.Equal([TiposNcf.Consumo], await ncf.TiposDisponiblesAsync());

            var ventas = new VentasService(c);
            var r1 = await ventas.ProcesarVentaAsync(Venta(TiposNcf.Consumo));
            var r2 = await ventas.ProcesarVentaAsync(Venta(TiposNcf.Consumo));
            Assert.Equal("B0200000001", r1.Venta!.Ncf);
            Assert.Equal("B0200000002", r2.Venta!.Ncf);
            Assert.Equal(DateTime.Today.AddYears(1), r2.Venta.NcfVence);

            var r3 = await ventas.ProcesarVentaAsync(Venta(TiposNcf.Consumo));
            Assert.False(r3.Exito);
            Assert.Contains("No hay comprobantes B02", r3.Error);

            // La venta rechazada no descontó stock; sin comprobante sí se puede vender.
            Assert.True((await ventas.ProcesarVentaAsync(Venta(null))).Exito);
            await using var v = TestDbContextFactory.CreateContext(db);
            Assert.Equal(47m, (await v.Productos.FindAsync(1))!.Stock);
            Assert.Equal(3, await v.Ventas.CountAsync());
            Assert.Contains("agotada", Assert.Single(await new NcfService(v).AvisosAsync()));
            Assert.Empty(await new NcfService(v).TiposDisponiblesAsync());
        }

        [Fact]
        public async Task CreditoFiscal_PideRncYRazonSocial()
        {
            var db = await SeedAsync();
            await using var c = TestDbContextFactory.CreateContext(db);
            Assert.Null(await new NcfService(c).AgregarAsync(TiposNcf.CreditoFiscal, 1, 100, null));
            var ventas = new VentasService(c);

            Assert.Contains("RNC", (await ventas.ProcesarVentaAsync(Venta(TiposNcf.CreditoFiscal, "123", "Ferretería X"))).Error);
            Assert.Contains("razón social", (await ventas.ProcesarVentaAsync(Venta(TiposNcf.CreditoFiscal, "101-12345-6", " "))).Error);

            var r = await ventas.ProcesarVentaAsync(Venta(TiposNcf.CreditoFiscal, "1-01-12345-6", " Ferretería X SRL "));
            Assert.True(r.Exito, r.Error);
            Assert.Equal("B0100000001", r.Venta!.Ncf);
            Assert.Equal("101123456", r.Venta.RncCliente);
            Assert.Equal("Ferretería X SRL", r.Venta.RazonSocial);
        }

        [Fact]
        public async Task Secuencias_NoSeCruzan_NiVencidas()
        {
            var db = await SeedAsync();
            await using var c = TestDbContextFactory.CreateContext(db);
            var ncf = new NcfService(c);
            Assert.Null(await ncf.AgregarAsync(TiposNcf.Consumo, 1, 500, null));
            Assert.Contains("se cruza", await ncf.AgregarAsync(TiposNcf.Consumo, 400, 900, null));
            Assert.Null(await ncf.AgregarAsync(TiposNcf.CreditoFiscal, 400, 900, null)); // otro tipo, otra numeración
            Assert.Contains("ya pasó", await ncf.AgregarAsync(TiposNcf.Consumo, 501, 600, DateTime.Today.AddDays(-1)));
            Assert.NotNull(await ncf.AgregarAsync("B99", 1, 2, null));

            // Una secuencia que vence pronto avisa en el panel.
            Assert.Null(await ncf.AgregarAsync(TiposNcf.Consumo, 501, 1000, DateTime.Today.AddDays(10)));
            Assert.Contains(await ncf.AvisosAsync(), a => a.StartsWith("B02: vence el"));
        }
    }
}
