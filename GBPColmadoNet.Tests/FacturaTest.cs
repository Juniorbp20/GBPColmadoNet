using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Services;
using QuestPDF.Fluent;

namespace GBPColmadoNet.Tests
{
    public class FacturaTest
    {
        private static Venta Venta(decimal descuento = 0, bool credito = false)
        {
            var v = new Venta { VentaId = 7, Fecha = new DateTime(2026, 12, 16, 15, 4, 0), Usuario = new Usuario { Username = "Ps" } };
            v.VentasDetalles.Add(new VentasDetalle { ProductoId = 1, Cantidad = 2, PrecioUnitario = 45m, TasaItbis = 18, Producto = new Producto { Nombre = "Refresco" } });
            v.VentasDetalles.Add(new VentasDetalle { ProductoId = 2, Cantidad = 1.5m, PrecioUnitario = 60m, TasaItbis = 0, Producto = new Producto { Nombre = "Arroz", UnidadVenta = UnidadVenta.Libra } });
            v.TotalNeto = 180m - descuento; // como lo guarda VentasService: subtotal - descuento
            v.TotalItbis = 16.20m;
            if (credito)
            {
                v.Cliente = new Cliente { Nombre = "María" };
                v.CuentasPorCobrars.Add(new CuentasPorCobrar { MontoDeuda = 196.20m - descuento });
            }
            return v;
        }

        [Fact]
        public void Calcular_SinDescuento_SumaSubtotalEItbis()
        {
            var t = Factura.Calcular(Venta());

            Assert.Equal(180m, t.Subtotal);
            Assert.Equal(0m, t.Descuento);
            Assert.Equal(16.20m, t.Itbis);
            Assert.Equal(196.20m, t.Total);
            Assert.Equal(2, t.Articulos);
        }

        [Fact]
        public void Calcular_ConDescuento_LoMuestraAparteYLoRestaDelTotal()
        {
            var t = Factura.Calcular(Venta(descuento: 20m));

            Assert.Equal(180m, t.Subtotal); // antes salía 160 como "Subtotal" y el descuento no aparecía
            Assert.Equal(20m, t.Descuento);
            Assert.Equal(176.20m, t.Total);
        }

        [Fact]
        public void Calcular_RedondeaElTotalComoAlCobrar()
        {
            // 3 x 33.33 con 18 %: subtotal 99.99, ITBIS 17.9982. Al cobrar: Round(117.9882) = 117.99.
            var v = new Venta { TotalNeto = 99.99m, TotalItbis = 18.00m };
            v.VentasDetalles.Add(new VentasDetalle { Cantidad = 3, PrecioUnitario = 33.33m, TasaItbis = 18 });

            Assert.Equal(117.99m, Factura.Calcular(v).Total);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Crear_GeneraElPdf(bool credito)
        {
            var config = new ConfiguracionesNegocio { NombreComercial = "Colmado Junior", Rnc = "131-12345-6" };
            var pago = credito ? null : new PagoFactura(500m, 303.80m);

            byte[] pdf = Factura.Crear(config, Venta(credito: credito), pago).GeneratePdf();

            Assert.True(pdf.Length > 1000);
            Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(pdf, 0, 4));
        }
    
        [Fact]
        public void DatosFiscales_SinNcf_NoAgregaNada()
        {
            Assert.Empty(Factura.DatosFiscales(Venta()));
        }

        [Fact]
        public void DatosFiscales_CreditoFiscal_TraeTipoNcfVenceRncYRazonSocial()
        {
            var v = Venta();
            v.Ncf = "B0100000012";
            v.NcfVence = new DateTime(2027, 12, 31);
            v.RncCliente = "101123456";
            v.RazonSocial = "Colmado El Sol SRL";

            var datos = Factura.DatosFiscales(v);

            Assert.Equal(
                [("Comprobante:", "Factura de crédito fiscal"), ("NCF:", "B0100000012"), ("Válido hasta:", "31/12/2027"),
                 ("RNC cliente:", "101123456"), ("Razón social:", "Colmado El Sol SRL")],
                datos);
            byte[] pdf = Factura.Crear(new ConfiguracionesNegocio { NombreComercial = "Colmado" }, v, new PagoFactura(200, 3.80m)).GeneratePdf();
            Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(pdf, 0, 4));
        }
    }
}
