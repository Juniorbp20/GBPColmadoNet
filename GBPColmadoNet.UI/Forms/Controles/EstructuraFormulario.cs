using System.ComponentModel;
using System.Drawing.Drawing2D;
using static GBPColmadoNet.UI.Forms.Controles.Tema;

namespace GBPColmadoNet.UI.Forms.Controles
{
    /// <summary>
    /// Formulario con el estilo de la aplicación. Para usarlo basta con cambiar
    /// <c>: Form</c> por <c>: FormularioBase</c>; el diseñador sigue funcionando.
    /// Los estilos se aplican al cargar, antes de los manejadores Load del formulario,
    /// así que el formulario puede cambiar cualquier control después.
    /// </summary>
    public class FormularioBase : Form
    {
        /// <summary>Si es true, el formulario se puede agrandar y maximizar; su tamaño inicial queda como mínimo.</summary>
        [Category("Apariencia GBP")]
        [DefaultValue(false)]
        [Description("Permite agrandar y maximizar el formulario; el tamaño inicial queda como mínimo.")]
        public bool Redimensionable { get; set; }

        protected override void OnLoad(EventArgs e)
        {
            if (!EnDiseno)
            {
                if (Tema.IconoApp != null) Icon = Tema.IconoApp;
                Estilos.Aplicar(this);
                if (Redimensionable) Estilos.HacerRedimensionable(this);
            }
            base.OnLoad(e);
            if (!EnDiseno) AjustarAPantalla();
        }

        /// <summary>
        /// Si el formulario no cabe en la pantalla (por ejemplo en una laptop de 1366x768),
        /// lo achica al área visible y pone el contenido en un panel con scroll.
        /// El encabezado y la barra de botones (acoplados arriba y abajo) quedan siempre a la vista.
        /// </summary>
        private void AjustarAPantalla()
        {
            if (!TopLevel || WindowState != FormWindowState.Normal) return;

            Rectangle area = Screen.FromControl(Owner ?? (Control)this).WorkingArea;
            if (Width <= area.Width && Height <= area.Height) return;

            var sueltos = Controls.Cast<Control>().Where(c => c.Dock == DockStyle.None).ToList();
            bool hayRelleno = Controls.Cast<Control>().Any(c => c.Dock == DockStyle.Fill);

            SuspendLayout();
            // Los redimensionables ya acomodan sus controles con anclas al cambiar de tamaño.
            if (sueltos.Count > 0 && !hayRelleno && !Redimensionable)
            {
                var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, TabIndex = sueltos.Min(c => c.TabIndex) };
                Controls.Add(panel);
                panel.BringToFront(); // Fill se acomoda después de los acoplados arriba/abajo.
                PerformLayout();

                Point origen = panel.Location;
                panel.SuspendLayout();
                foreach (var c in sueltos)
                {
                    // Posición fija: con scroll, anclar abajo o a la derecha movería los controles.
                    c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    c.Location = new Point(c.Left - origen.X, c.Top - origen.Y);
                    panel.Controls.Add(c);
                }
                panel.ResumeLayout(false);
            }
            else
            {
                AutoScroll = true;
            }

            var tam = new Size(Math.Min(Width, area.Width), Math.Min(Height, area.Height));
            if (MinimumSize.Width > tam.Width || MinimumSize.Height > tam.Height)
                MinimumSize = new Size(Math.Min(MinimumSize.Width, tam.Width), Math.Min(MinimumSize.Height, tam.Height));
            Size = tam;
            ResumeLayout(true);
        }

        private bool EnDiseno =>
            DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime;
    }

    /// <summary>
    /// Franja superior con icono, título y subtítulo. Poner con Dock = Top.
    /// </summary>
    [DefaultProperty(nameof(Titulo))]
    public class EncabezadoFormulario : Control
    {
        private string _titulo = "Título";
        private string _subtitulo = "";
        private string _icono = "";
        private readonly Font _fuenteTitulo = new(FuenteTexto, 14F, FontStyle.Bold);
        private readonly Font _fuenteSubtitulo = new(FuenteTexto, 9.5F);
        private readonly Font _fuenteIcono = new(FuenteIconos, 15F);

        public EncabezadoFormulario()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Tarjeta;
            Dock = DockStyle.Top;
            Height = S(76);
            AccessibleRole = AccessibleRole.TitleBar;
            TabStop = false;
        }

        [Category("Apariencia GBP")]
        [DefaultValue("Título")]
        public string Titulo
        {
            get => _titulo;
            set { _titulo = value ?? ""; AccessibleName = _titulo; Invalidate(); }
        }

        [Category("Apariencia GBP")]
        [DefaultValue("")]
        public string Subtitulo
        {
            get => _subtitulo;
            set { _subtitulo = value ?? ""; AccessibleDescription = _subtitulo; Invalidate(); }
        }

        /// <summary>Carácter de la fuente Segoe MDL2 Assets (ver Tema.Iconos). Vacío para no mostrar icono.</summary>
        [Category("Apariencia GBP")]
        [DefaultValue("")]
        public string Icono
        {
            get => _icono;
            set { _icono = value ?? ""; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            int x = S(24);
            if (!string.IsNullOrEmpty(_icono))
            {
                int tam = S(42);
                var chip = new Rectangle(x, (Height - tam) / 2, tam, tam);
                using (var brush = new SolidBrush(Mezclar(Marca, BackColor, 0.12f)))
                using (var path = Redondeado(chip, S(10)))
                    g.FillPath(brush, path);
                TextRenderer.DrawText(g, _icono, _fuenteIcono, chip, Marca,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                x = chip.Right + S(14);
            }

            int ancho = Width - x - S(24);
            var flags = TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            if (string.IsNullOrEmpty(_subtitulo))
            {
                TextRenderer.DrawText(g, _titulo, _fuenteTitulo, new Rectangle(x, 0, ancho, Height), Texto, flags | TextFormatFlags.VerticalCenter);
            }
            else
            {
                int medio = Height / 2;
                TextRenderer.DrawText(g, _titulo, _fuenteTitulo, new Rectangle(x, 0, ancho, medio + S(2)), Texto, flags | TextFormatFlags.Bottom);
                TextRenderer.DrawText(g, _subtitulo, _fuenteSubtitulo, new Rectangle(x, medio + S(4), ancho, medio - S(4)), TextoTenue, flags | TextFormatFlags.Top);
            }

            using var pen = new Pen(Borde);
            g.DrawLine(pen, 0, Height - 1, Width, Height - 1);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fuenteTitulo.Dispose();
                _fuenteSubtitulo.Dispose();
                _fuenteIcono.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// Franja inferior para los botones del formulario, alineados a la derecha.
    /// Poner con Dock = Bottom. El primer botón agregado queda más a la derecha (la acción principal).
    /// </summary>
    public class BarraAcciones : FlowLayoutPanel
    {
        public BarraAcciones()
        {
            DoubleBuffered = true;
            BackColor = Tarjeta;
            Dock = DockStyle.Bottom;
            FlowDirection = FlowDirection.RightToLeft;
            WrapContents = false;
            Height = S(68);
            Padding = new Padding(S(16), S(14), S(16), S(14));
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            // Solo el margen: el alto de los botones lo decide cada formulario, porque los
            // formularios del diseñador se escalan solos y no se debe escalar dos veces.
            e.Control!.Margin = new Padding(S(8), 0, 0, 0);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using var pen = new Pen(Borde);
            e.Graphics.DrawLine(pen, 0, 0, Width, 0);
        }
    }
}
