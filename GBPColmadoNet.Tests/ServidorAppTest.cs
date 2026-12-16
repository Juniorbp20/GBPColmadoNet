using GBPColmadoNet.UI.Services;
using Microsoft.Win32;

namespace GBPColmadoNet.Tests
{
    /// <summary>Inicio automático del servidor de la app, en una clave del registro de prueba (no la de Windows).</summary>
    public class ServidorAppTest : IDisposable
    {
        private const string Cadena = "Server=.\\SQLEXPRESS;Database=GBPColmadoDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private readonly string _clave = $@"Software\GBPColmadoNet.Tests\Run-{Guid.NewGuid():N}";
        private readonly string _ruta = Path.Combine(Path.GetTempPath(), "GBP Colmado", "Api", "GBPColmadoNet.Api.exe");

        public void Dispose() => Registry.CurrentUser.DeleteSubKeyTree(_clave, throwOnMissingSubKey: false);

        private ServidorApp Servidor(string cadena = Cadena) => new(cadena, _ruta, _clave);

        [Fact]
        public void InicioAutomatico_ActivarYDesactivar()
        {
            var s = Servidor();
            Assert.False(s.InicioAutomatico);

            s.CambiarInicioAutomatico(true);
            Assert.True(s.InicioAutomatico);
            using (var clave = Registry.CurrentUser.OpenSubKey(_clave))
                Assert.Equal(s.Comando, clave!.GetValue(ServidorApp.NombreEnInicio));

            s.CambiarInicioAutomatico(false);
            Assert.False(s.InicioAutomatico);
            s.CambiarInicioAutomatico(false); // Desactivar dos veces no falla.
        }

        [Fact]
        public void Comando_RutaConEspaciosYCadenaComoUnSoloArgumento()
        {
            var s = Servidor();
            Assert.Equal($"\"{_ruta}\" \"--ConnectionStrings:GBPColmado={Cadena}\"", s.Comando);
        }

        [Fact]
        public void Comando_ComillasDeLaCadenaSeDuplican()
        {
            var s = Servidor("Server=x;Password=\"a;b\"");
            Assert.EndsWith("Password=\"\"a;b\"\"\"", s.Comando);
        }

        [Fact]
        public void SinLaApiJuntoAlPrograma_NoEstaInstalado()
        {
            Assert.False(Servidor().Instalado);
        }

        [Fact]
        public async Task PuertoSinServidor_Apagado()
        {
            var l = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
            l.Start();
            var puertoLibre = ((System.Net.IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();
            Assert.False(await ServidorApp.EstaEncendidoAsync(puertoLibre));
        }
    }
}
