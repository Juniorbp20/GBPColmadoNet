using System.Drawing;
using System.Windows.Forms;
using GBPColmadoNet.UI.Forms.Controles;

namespace GBPColmadoNet.Tests
{
    public class LogoNegocioTest
    {
        [Fact]
        public void AjustarFuente_NombreLargo_BajaLaLetraHastaQueQuepa()
        {
            using var etiqueta = new Label { Size = new Size(170, 48), Font = new Font("Segoe UI", 12F, FontStyle.Bold), Text = "Colmado y Supermercado Los Hermanos Bonifacio" };

            LogoNegocio.AjustarFuente(etiqueta, 12F, 8F);

            Assert.True(etiqueta.Font.Size < 12F);
            var medida = TextRenderer.MeasureText(etiqueta.Text, etiqueta.Font, new Size(etiqueta.Width, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            Assert.True(medida.Height <= etiqueta.Height);
        }

        [Fact]
        public void AjustarFuente_NombreCorto_DejaElTamanoMaximo()
        {
            using var etiqueta = new Label { Size = new Size(170, 48), Font = new Font("Segoe UI", 12F, FontStyle.Bold), Text = "GBP" };

            LogoNegocio.AjustarFuente(etiqueta, 12F, 8F);

            Assert.Equal(12F, etiqueta.Font.Size);
            Assert.True(etiqueta.Font.Bold);
        }

        [Fact]
        public void Cargar_SinArchivo_DevuelveNull()
        {
            Assert.Null(LogoNegocio.Cargar(Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".png")));
        }
    }
}
