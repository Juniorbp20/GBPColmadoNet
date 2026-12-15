using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.Tests
{
    public class CalculoPrecioTest
    {
        [Fact]
        public void Calcular_ConItbis18()
        {
            var d = CalculoPrecio.Calcular(80m, 100m, 18m);
            Assert.Equal(18m, d.Itbis);
            Assert.Equal(118m, d.PrecioFinal);
            Assert.Equal(20m, d.Ganancia);
            Assert.Equal(25m, d.MargenPorcentaje);
        }

        [Fact]
        public void Calcular_SinItbis_YSinCosto()
        {
            var d = CalculoPrecio.Calcular(0m, 50m, 0m);
            Assert.Equal(0m, d.Itbis);
            Assert.Equal(50m, d.PrecioFinal);
            Assert.Equal(50m, d.Ganancia);
            Assert.Equal(0m, d.MargenPorcentaje);
        }

        [Fact]
        public void Calcular_VentaPorDebajoDelCosto_GananciaNegativa()
        {
            var d = CalculoPrecio.Calcular(120m, 100m, 10m);
            Assert.Equal(10m, d.Itbis);
            Assert.Equal(110m, d.PrecioFinal);
            Assert.Equal(-20m, d.Ganancia);
        }
    }
}
