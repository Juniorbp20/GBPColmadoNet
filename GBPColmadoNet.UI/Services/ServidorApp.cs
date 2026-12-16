using System.Diagnostics;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Microsoft.Win32;

namespace GBPColmadoNet.UI.Services
{
    /// <summary>
    /// El servidor para la app Android (GBPColmadoNet.Api), que viaja con el programa en la carpeta "Api".
    /// Lo enciende sin ventana, lo deja registrado para que arranque al iniciar Windows y abre su
    /// puerto en el Firewall. No pide permisos de administrador salvo para el Firewall.
    /// </summary>
    public sealed class ServidorApp
    {
        public const int Puerto = 5080;
        public const string NombreEnInicio = "GBPColmadoNet.Api";
        public const string ReglaFirewall = "GBP Colmado API";

        /// <summary>Clave del registro con los programas que arrancan al iniciar sesión en Windows.</summary>
        public const string ClaveInicioWindows = @"Software\Microsoft\Windows\CurrentVersion\Run";

        private readonly string _claveInicio;
        private readonly string _cadenaConexion;

        /// <param name="cadenaConexion">La base del programa: la API usa la misma, aunque su appsettings.json diga otra.</param>
        /// <param name="claveInicio">Solo para pruebas: otra clave del registro en vez de la de Windows.</param>
        public ServidorApp(string cadenaConexion, string? rutaApi = null, string claveInicio = ClaveInicioWindows)
        {
            _cadenaConexion = cadenaConexion;
            _claveInicio = claveInicio;
            RutaApi = rutaApi ?? BuscarApi(Path.Combine(AppContext.BaseDirectory, "Api"));
        }

        /// <summary>Nombre del servidor desde la 1.2.0 (Cuadra POS) y el de las versiones anteriores.</summary>
        public static readonly string[] NombresApi = { "CuadraPOS.Servidor.exe", "GBPColmadoNet.Api.exe" };

        /// <summary>El servidor que haya en la carpeta: primero el nombre nuevo; si no hay ninguno, el nuevo (para avisar que falta).</summary>
        public static string BuscarApi(string carpeta) =>
            NombresApi.Select(n => Path.Combine(carpeta, n)).FirstOrDefault(File.Exists)
            ?? Path.Combine(carpeta, NombresApi[0]);

        public string RutaApi { get; }

        /// <summary>false cuando el programa corre desde Visual Studio: la API no está junto a él.</summary>
        public bool Instalado => File.Exists(RutaApi);

        /// <summary>
        /// Lo que se guarda en el inicio de Windows: la API con la cadena de conexión del programa.
        /// Las comillas internas se duplican para que Windows pase el valor entero como un solo argumento.
        /// </summary>
        public string Comando => $"\"{RutaApi}\" {Argumentos}";

        public string Argumentos => $"\"--ConnectionStrings:GBPColmado={_cadenaConexion.Replace("\"", "\"\"")}\"";

        public bool InicioAutomatico
        {
            get
            {
                using var clave = Registry.CurrentUser.OpenSubKey(_claveInicio);
                return clave?.GetValue(NombreEnInicio) is string;
            }
        }

        public void CambiarInicioAutomatico(bool activar)
        {
            using var clave = Registry.CurrentUser.CreateSubKey(_claveInicio, writable: true);
            if (activar) clave.SetValue(NombreEnInicio, Comando, RegistryValueKind.String);
            else clave.DeleteValue(NombreEnInicio, throwOnMissingValue: false);
        }

        /// <summary>Lo enciende en segundo plano, sin ventana. No hace nada si ya responde.</summary>
        public async Task<bool> EncenderAsync()
        {
            if (await EstaEncendidoAsync()) return true;
            if (!Instalado) return false;
            Process.Start(new ProcessStartInfo(RutaApi, Argumentos)
            {
                WorkingDirectory = Path.GetDirectoryName(RutaApi)!,
                UseShellExecute = false,
                CreateNoWindow = true,
            });
            // Arranca en unos segundos: se espera a que conteste.
            for (var i = 0; i < 20; i++)
            {
                await Task.Delay(500);
                if (await EstaEncendidoAsync()) return true;
            }
            return false;
        }

        /// <summary>Si la API contesta en esta PC (aunque no llegue a la base de datos).</summary>
        public static async Task<bool> EstaEncendidoAsync(int puerto = Puerto)
        {
            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
                using var r = await http.GetAsync($"http://127.0.0.1:{puerto}/api/estado");
                return r.IsSuccessStatusCode || (int)r.StatusCode == 503;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Abre el puerto en el Firewall para las redes privadas y de dominio. Windows pide permiso de
        /// administrador. Devuelve false si la persona dice que no.
        /// </summary>
        public static bool PermitirEnFirewall()
        {
            var borrar = $"advfirewall firewall delete rule name=\"{ReglaFirewall}\"";
            var crear = $"advfirewall firewall add rule name=\"{ReglaFirewall}\" dir=in action=allow protocol=TCP localport={Puerto} profile=private,domain";
            try
            {
                using var p = Process.Start(new ProcessStartInfo("cmd.exe", $"/c netsh {borrar} >nul & netsh {crear}")
                {
                    Verb = "runas",
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Hidden,
                });
                p?.WaitForExit();
                return p?.ExitCode == 0;
            }
            catch (System.ComponentModel.Win32Exception)
            {
                return false; // Canceló el permiso de administrador.
            }
        }

        /// <summary>Las direcciones IPv4 de esta PC en la red local, para escribirlas en el teléfono si hace falta.</summary>
        public static IReadOnlyList<string> DireccionesLocales() =>
            NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up &&
                            n.NetworkInterfaceType is not (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel))
                .SelectMany(n => n.GetIPProperties().UnicastAddresses)
                .Select(a => a.Address)
                .Where(a => a.AddressFamily == AddressFamily.InterNetwork && !a.ToString().StartsWith("169.254."))
                .Select(a => a.ToString())
                .Distinct()
                .ToList();
    }
}
