using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.Tests
{
    public class VentaPorPesoTest
    {
        [Theory]
        [InlineData(50.0, 185.0, 18.0, 0.229)]   // 50 / 218.30
        [InlineData(100.0, 160.0, 0.0, 0.625)]
        [InlineData(20.0, 12.0, 18.0, 1.412)]    // onzas
        [InlineData(0.0, 160.0, 18.0, 0.0)]
        [InlineData(50.0, 0.0, 18.0, 0.0)]
        public void CantidadPorMonto(double monto, double precio, double itbis, double esperado) =>
            Assert.Equal((decimal)esperado, VentaPorPeso.CantidadPorMonto((decimal)monto, (decimal)precio, (decimal)itbis));

        [Fact]
        public void ElImporteDeLaCantidadCalculada_QuedaAMenosDeUnPesoDelMonto()
        {
            foreach (var (monto, precio) in new[] { (50m, 185m), (25m, 160m), (100m, 37.5m), (15m, 12m) })
            {
                decimal c = VentaPorPeso.CantidadPorMonto(monto, precio, 18);
                Assert.True(Math.Abs(VentaPorPeso.Importe(c, precio, 18) - monto) < 1m);
            }
        }

        [Fact]
        public void Importe_IncluyeItbis() => Assert.Equal(109.15m, VentaPorPeso.Importe(0.5m, 185, 18));

        [Fact]
        public void Rapidas_SoloParaPeso()
        {
            Assert.Equal(new[] { 0.25m, 0.5m, 0.75m, 1m, 1.5m, 2m }, VentaPorPeso.Rapidas(UnidadVenta.Libra));
            Assert.Contains(16m, VentaPorPeso.Rapidas(UnidadVenta.Onza));
            Assert.Empty(VentaPorPeso.Rapidas(UnidadVenta.Unidad));
            Assert.Empty(VentaPorPeso.Rapidas(UnidadVenta.Paquete));
        }

        [Theory]
        [InlineData(0.25, "¼")]
        [InlineData(0.5, "½")]
        [InlineData(1.5, "1½")]
        [InlineData(2.0, "2")]
        [InlineData(0.3, "0.3")]
        public void Fraccion(double cantidad, string texto) => Assert.Equal(texto, VentaPorPeso.Fraccion((decimal)cantidad));
    }
}
