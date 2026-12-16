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
        public void MoverDesdeRutaAnterior_CopiaElLogoAlLugarNuevo()
        {
            string dir = Path.Combine(Path.GetTempPath(), "GBPLogoTest_" + Guid.NewGuid());
            try
            {
                Directory.CreateDirectory(dir);
                string anterior = Path.Combine(dir, "SystemLogo.png");
                using (var bmp = new Bitmap(4, 4)) bmp.Save(anterior);
                string nueva = Path.Combine(dir, "nueva", "SystemLogo.png");

                LogoNegocio.MoverDesdeRutaAnterior(anterior, nueva);

                Assert.True(File.Exists(nueva));
                using var cargado = LogoNegocio.Cargar(nueva);
                Assert.NotNull(cargado);
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        }

        [Fact]
        public void MoverDesdeRutaAnterior_NoPisaUnLogoQueYaEsta()
        {
            string dir = Path.Combine(Path.GetTempPath(), "GBPLogoTest_" + Guid.NewGuid());
            try
            {
                Directory.CreateDirectory(dir);
                string anterior = Path.Combine(dir, "viejo.png");
                string nueva = Path.Combine(dir, "nuevo.png");
                using (var bmp = new Bitmap(4, 4)) bmp.Save(anterior);
                using (var bmp = new Bitmap(8, 8)) bmp.Save(nueva);

                LogoNegocio.MoverDesdeRutaAnterior(anterior, nueva);

                using var cargado = LogoNegocio.Cargar(nueva);
                Assert.Equal(8, cargado!.Width);
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        }

        [Fact]
        public void CopiarLogo_LoDejaJuntoALosRespaldos()
        {
            string dir = Path.Combine(Path.GetTempPath(), "GBPLogoTest_" + Guid.NewGuid());
            try
            {
                string respaldos = Path.Combine(dir, "Respaldos");
                Directory.CreateDirectory(respaldos);
                string logo = Path.Combine(dir, "SystemLogo.png");
                using (var bmp = new Bitmap(4, 4)) bmp.Save(logo);

                GBPColmadoNet.UI.Services.RespaldoService.CopiarLogo(logo, respaldos);

                Assert.True(File.Exists(Path.Combine(respaldos, "SystemLogo.png")));
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        }

        [Fact]
        public void AjustarFuente_NombreDeUnaPalabra_AchicaLaLetraEnVezDePartirla()
        {
            // Como en el menú lateral: "GBPColmadoNet" no cabe a 12 pt y salía "GBPColmadoNe" / "t".
            using var etiqueta = new Label
            {
                Text = "GBPColmadoNet",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Size = new Size(110, 48)
            };
            float antes = LogoNegocio.AnchoPalabra(etiqueta.Text, etiqueta.Font);
            Assert.True(antes > etiqueta.Width, "la prueba necesita una palabra que no quepa a 12 pt");

            LogoNegocio.AjustarFuente(etiqueta, 12F, 7F);

            Assert.True(etiqueta.Font.Size < 12F);
            Assert.True(LogoNegocio.AnchoPalabra(etiqueta.Text, etiqueta.Font) <= etiqueta.ClientSize.Width);
        }

        [Fact]
        public void Cargar_SinArchivo_DevuelveNull()
        {
            Assert.Null(LogoNegocio.Cargar(Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".png")));
        }
    }
}
