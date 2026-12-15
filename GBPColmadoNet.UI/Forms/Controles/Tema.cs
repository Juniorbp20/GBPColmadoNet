using System.Drawing.Drawing2D;

namespace GBPColmadoNet.UI.Forms.Controles
{
    /// <summary>Colores, fuentes e iconos compartidos por la ventana principal.</summary>
    internal static class Tema
    {
        // Menú lateral
        public static readonly Color MenuFondo = Color.FromArgb(15, 23, 42);
        public static readonly Color MenuHover = Color.FromArgb(30, 41, 59);
        public static readonly Color MenuActivo = Color.FromArgb(19, 78, 74);
        public static readonly Color MenuTexto = Color.FromArgb(203, 213, 225);
        public static readonly Color MenuTextoTenue = Color.FromArgb(100, 116, 139);
        public static readonly Color MenuSeparador = Color.FromArgb(30, 41, 59);

        // Contenido
        public static readonly Color Fondo = Color.FromArgb(241, 245, 249);
        public static readonly Color Tarjeta = Color.White;
        public static readonly Color Borde = Color.FromArgb(226, 232, 240);
        public static readonly Color Texto = Color.FromArgb(15, 23, 42);
        public static readonly Color TextoTenue = Color.FromArgb(100, 116, 139);

        // Acentos
        public static readonly Color Marca = Color.FromArgb(13, 148, 136);
        public static readonly Color Verde = Color.FromArgb(22, 163, 74);
        public static readonly Color Azul = Color.FromArgb(37, 99, 235);
        public static readonly Color Ambar = Color.FromArgb(217, 119, 6);
        public static readonly Color Rojo = Color.FromArgb(220, 38, 38);
        public static readonly Color Violeta = Color.FromArgb(124, 58, 237);

        /// <summary>Factor de escala de pantalla (1 = 100 %). Las fuentes en puntos ya escalan solas.</summary>
        public static readonly float Escala = ObtenerEscala();

        /// <summary>Convierte píxeles de diseño (a 96 ppp) a píxeles reales.</summary>
        public static int S(int pixeles) => (int)Math.Round(pixeles * Escala);
        public static float S(float pixeles) => pixeles * Escala;

        private static float ObtenerEscala()
        {
            try
            {
                using var g = Graphics.FromHwnd(IntPtr.Zero);
                return Math.Max(1f, g.DpiX / 96f);
            }
            catch
            {
                return 1f;
            }
        }

        public const string FuenteTexto = "Segoe UI";
        public const string FuenteIconos = "Segoe MDL2 Assets";

        public static class Iconos
        {
            public const string Menu = "";
            public const string Inicio = "";
            public const string Paquete = "";
            public const string Devolver = "";
            public const string Lista = "";
            public const string Carrito = "";
            public const string Calculadora = "";
            public const string Personas = "";
            public const string Tarjeta = "";
            public const string Contacto = "";
            public const string Camion = "";
            public const string Historial = "";
            public const string Ajustes = "";
            public const string Info = "";
            public const string Salir = "";
            public const string Refrescar = "";
            public const string Dinero = "";
            public const string Tendencia = "";
            public const string Alerta = "";
            public const string Tienda = "";
            public const string Recibir = "";
        }

        private static Icon? _iconoApp;

        /// <summary>Icono de la aplicación (Recursos/app.ico, incrustado). Compartido por todas las ventanas.</summary>
        public static Icon? IconoApp
        {
            get
            {
                if (_iconoApp != null) return _iconoApp;
                using var stream = typeof(Tema).Assembly.GetManifestResourceStream("GBPColmadoNet.UI.app.ico");
                return _iconoApp = stream == null ? null : new Icon(stream);
            }
        }

        public static Color Mezclar(Color color, Color fondo, float opacidad) => Color.FromArgb(
            (int)(color.R * opacidad + fondo.R * (1 - opacidad)),
            (int)(color.G * opacidad + fondo.G * (1 - opacidad)),
            (int)(color.B * opacidad + fondo.B * (1 - opacidad)));

        public static GraphicsPath Redondeado(RectangleF r, float radio)
        {
            var path = new GraphicsPath();
            float d = radio * 2;
            if (d <= 0 || r.Width < d || r.Height < d)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
