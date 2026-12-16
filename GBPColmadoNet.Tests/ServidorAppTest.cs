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

        [Fact]
        public void BuscarApi_PrefiereElNombreNuevoYAceptaElAnterior()
        {
            string carpeta = Path.Combine(Path.GetTempPath(), "CuadraApi_" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(carpeta);
                // Sin servidor: devuelve el nombre nuevo, para avisar que falta.
                Assert.Equal(Path.Combine(carpeta, "CuadraPOS.Servidor.exe"), ServidorApp.BuscarApi(carpeta));

                // Instalación anterior a la 1.2.0: solo está el nombre viejo.
                File.WriteAllText(Path.Combine(carpeta, "GBPColmadoNet.Api.exe"), "");
                Assert.Equal(Path.Combine(carpeta, "GBPColmadoNet.Api.exe"), ServidorApp.BuscarApi(carpeta));

                // Al descomprimir la 1.2.0 encima quedan los dos: se usa el nuevo.
                File.WriteAllText(Path.Combine(carpeta, "CuadraPOS.Servidor.exe"), "");
                Assert.Equal(Path.Combine(carpeta, "CuadraPOS.Servidor.exe"), ServidorApp.BuscarApi(carpeta));
            }
            finally
            {
                Directory.Delete(carpeta, recursive: true);
            }
        }
    }
}
