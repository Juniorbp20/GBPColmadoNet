namespace GBPColmadoNet.UI.Services
{
    /// <summary>
    /// Registra la última vez que se tocó el teclado o el ratón en cualquier ventana del programa
    /// (el lector de código de barras cuenta como teclado). MainForm la usa para bloquear el sistema.
    /// </summary>
    public sealed class Inactividad : IMessageFilter
    {
        public static Inactividad Instancia { get; } = new();

        private const int WM_KEYDOWN = 0x0100, WM_SYSKEYDOWN = 0x0104, WM_MOUSEMOVE = 0x0200,
            WM_LBUTTONDOWN = 0x0201, WM_RBUTTONDOWN = 0x0204, WM_MBUTTONDOWN = 0x0207, WM_MOUSEWHEEL = 0x020A,
            WM_NCMOUSEMOVE = 0x00A0, WM_NCLBUTTONDOWN = 0x00A1;

        private bool _activa;
        private Point _ultimaPosicion = Cursor.Position;

        private Inactividad() { }

        public DateTime UltimaActividad { get; private set; } = DateTime.Now;

        /// <summary>Empieza a escuchar los mensajes del programa (una sola vez) y reinicia la cuenta.</summary>
        public void Activar()
        {
            if (!_activa)
            {
                Application.AddMessageFilter(this);
                _activa = true;
            }
            Registrar();
        }

        public void Registrar() => UltimaActividad = DateTime.Now;

        /// <summary>True si pasaron los minutos indicados sin actividad. Con 0 minutos nunca se bloquea.</summary>
        public static bool Vencido(DateTime ultimaActividad, DateTime ahora, int minutos) =>
            minutos > 0 && ahora - ultimaActividad >= TimeSpan.FromMinutes(minutos);

        public bool PreFilterMessage(ref Message m)
        {
            switch (m.Msg)
            {
                case WM_KEYDOWN or WM_SYSKEYDOWN or WM_LBUTTONDOWN or WM_RBUTTONDOWN
                    or WM_MBUTTONDOWN or WM_MOUSEWHEEL or WM_NCLBUTTONDOWN:
                    Registrar();
                    break;
                case WM_MOUSEMOVE or WM_NCMOUSEMOVE:
                    // Windows manda WM_MOUSEMOVE aunque el ratón esté quieto (al repintar o cambiar
                    // ventanas): solo cuenta si el cursor de verdad cambió de sitio.
                    var posicion = Cursor.Position;
                    if (posicion != _ultimaPosicion)
                    {
                        _ultimaPosicion = posicion;
                        Registrar();
                    }
                    break;
            }
            return false;
        }
    }
}
