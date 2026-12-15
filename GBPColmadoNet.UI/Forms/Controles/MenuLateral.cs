using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using static GBPColmadoNet.UI.Forms.Controles.Tema;

namespace GBPColmadoNet.UI.Forms.Controles
{
    /// <summary>
    /// Menú lateral oscuro con secciones, elementos con icono y modo contraído (solo iconos).
    /// </summary>
    internal sealed class MenuLateral : Panel
    {
        public static int AnchoExpandido => S(248);
        public static int AnchoContraido => S(72);

        private readonly Panel _encabezado;
        private readonly Panel _cuerpo;
        private readonly Panel _pie;
        private readonly Label _lblMarca;
        private readonly Label _lblMarcaIcono;
        private readonly BotonIcono _btnContraer;
        private readonly TarjetaUsuario _tarjetaUsuario;
        private readonly List<Control> _elementosCuerpo = [];
        private readonly List<ElementoMenu> _elementosPie = [];
        private readonly ToolTip _toolTip = new();
        private bool _contraido;
        private int _desplazamiento;
        private int _altoContenido;

        public event EventHandler? ContraidoCambiado;

        public MenuLateral()
        {
            DoubleBuffered = true;
            BackColor = MenuFondo;
            Width = AnchoExpandido;
            Dock = DockStyle.Left;

            _encabezado = new Panel { Dock = DockStyle.Top, Height = S(68), BackColor = MenuFondo };
            _lblMarcaIcono = new Label
            {
                Text = Iconos.Tienda,
                Font = new Font(FuenteIconos, 15F),
                ForeColor = Color.White,
                BackColor = Marca,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(S(36), S(36)),
                Location = new Point(S(18), S(16))
            };
            _lblMarca = new Label
            {
                Text = "GBPColmadoNet",
                Font = new Font(FuenteTexto, 12F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(S(62), S(10)),
                Height = S(48)
            };
            _lblMarcaIcono.Paint += PintarLogo;
            _btnContraer = new BotonIcono(Iconos.Menu, MenuTexto, MenuHover)
            {
                Size = new Size(S(36), S(36)),
                AccessibleName = "Contraer o expandir el menú"
            };
            _btnContraer.Click += (_, _) => Contraido = !Contraido;
            _toolTip.SetToolTip(_btnContraer, "Contraer o expandir el menú");
            _encabezado.Controls.AddRange([_lblMarcaIcono, _lblMarca, _btnContraer]);

            _pie = new Panel { Dock = DockStyle.Bottom, Height = S(124), BackColor = MenuFondo };
            _tarjetaUsuario = new TarjetaUsuario { Height = S(64) };
            _pie.Controls.Add(_tarjetaUsuario);
            _pie.Paint += (_, e) =>
            {
                using var pen = new Pen(MenuSeparador);
                e.Graphics.DrawLine(pen, S(12), 0, _pie.Width - S(12), 0);
            };

            // Sin AutoScroll: la barra nativa gris no encaja en el menú oscuro; se desplaza con la rueda.
            _cuerpo = new Panel { Dock = DockStyle.Fill, BackColor = MenuFondo };
            _cuerpo.Resize += (_, _) => OrganizarCuerpo();
            _cuerpo.MouseWheel += (_, e) => Desplazar(e.Delta);

            Controls.Add(_cuerpo);
            Controls.Add(_pie);
            Controls.Add(_encabezado);

            _encabezado.Resize += (_, _) => OrganizarEncabezado();
            _pie.Resize += (_, _) => OrganizarPie();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TituloMarca
        {
            get => _lblMarca.Text;
            set
            {
                _lblMarca.Text = value;
                _toolTip.SetToolTip(_lblMarca, value);
                AjustarNombre();
            }
        }

        private Image? _logo;

        /// <summary>Logo del negocio; null muestra el icono de tienda. El menú se queda con la imagen y la libera.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image? LogoMarca
        {
            get => _logo;
            set
            {
                if (ReferenceEquals(_logo, value)) return;
                _logo?.Dispose();
                _logo = value;
                _lblMarcaIcono.Text = value == null ? Iconos.Tienda : "";
                _lblMarcaIcono.BackColor = value == null ? Marca : Color.White;
                _lblMarcaIcono.Invalidate();
            }
        }

        private void PintarLogo(object? sender, PaintEventArgs e)
        {
            if (_logo == null) return;
            var g = e.Graphics;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            // Se ajusta sin deformar, centrado en el cuadro.
            var area = _lblMarcaIcono.ClientRectangle;
            float escala = Math.Min((float)area.Width / _logo.Width, (float)area.Height / _logo.Height);
            float ancho = _logo.Width * escala, alto = _logo.Height * escala;
            g.DrawImage(_logo, (area.Width - ancho) / 2f, (area.Height - alto) / 2f, ancho, alto);
        }

        /// <summary>El nombre se muestra completo: baja el tamaño de letra y usa dos líneas si hace falta.</summary>
        private void AjustarNombre()
        {
            if (_lblMarca.Width > 0) LogoNegocio.AjustarFuente(_lblMarca, 12F, 8F);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Contraido
        {
            get => _contraido;
            set
            {
                if (_contraido == value) return;
                _contraido = value;
                Width = value ? AnchoContraido : AnchoExpandido;
                foreach (var e in _elementosCuerpo.OfType<ElementoMenu>().Concat(_elementosPie))
                {
                    e.Contraido = value;
                    _toolTip.SetToolTip(e, value ? e.Texto : null);
                }
                foreach (var s in _elementosCuerpo.OfType<EtiquetaSeccion>())
                    s.Contraido = value;
                _tarjetaUsuario.Contraido = value;
                _toolTip.SetToolTip(_tarjetaUsuario, value ? _tarjetaUsuario.Descripcion : null);
                OrganizarEncabezado();
                OrganizarCuerpo();
                OrganizarPie();
                ContraidoCambiado?.Invoke(this, EventArgs.Empty);
            }
        }

        public void EstablecerUsuario(string nombre, string rol)
        {
            _tarjetaUsuario.Nombre = nombre;
            _tarjetaUsuario.Rol = rol;
            _tarjetaUsuario.Invalidate();
        }

        public EtiquetaSeccion AgregarSeccion(string titulo)
        {
            var seccion = new EtiquetaSeccion(titulo);
            seccion.MouseWheel += (_, e) => Desplazar(e.Delta);
            _elementosCuerpo.Add(seccion);
            _cuerpo.Controls.Add(seccion);
            return seccion;
        }

        public ElementoMenu AgregarElemento(string icono, string texto, EventHandler alHacerClic)
        {
            var elemento = new ElementoMenu(icono, texto);
            elemento.Click += alHacerClic;
            elemento.MostrarCambiado += (_, _) => OrganizarCuerpo();
            elemento.MouseWheel += (_, e) => Desplazar(e.Delta);
            elemento.GotFocus += (_, _) => AsegurarVisible(elemento);
            _elementosCuerpo.Add(elemento);
            _cuerpo.Controls.Add(elemento);
            return elemento;
        }

        public ElementoMenu AgregarElementoPie(string icono, string texto, EventHandler alHacerClic)
        {
            var elemento = new ElementoMenu(icono, texto);
            elemento.Click += alHacerClic;
            _elementosPie.Add(elemento);
            _pie.Controls.Add(elemento);
            OrganizarPie();
            return elemento;
        }

        public void Organizar() => OrganizarCuerpo();

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            // Se llama también desde el constructor (al fijar Width), antes de crear los paneles.
            if (_encabezado is null || _pie is null) return;
            OrganizarEncabezado();
            OrganizarPie();
        }

        private void Desplazar(int delta)
        {
            int maximo = Math.Max(0, _altoContenido - _cuerpo.ClientSize.Height);
            int nuevo = Math.Clamp(_desplazamiento - delta / 120 * S(48), 0, maximo);
            if (nuevo == _desplazamiento) return;
            _desplazamiento = nuevo;
            OrganizarCuerpo();
        }

        private void AsegurarVisible(Control control)
        {
            if (control.Top < 0)
                Desplazar((-control.Top + S(8)) * 120 / S(48) + 120);
            else if (control.Bottom > _cuerpo.ClientSize.Height)
                Desplazar(-((control.Bottom - _cuerpo.ClientSize.Height + S(8)) * 120 / S(48) + 120));
        }

        private void OrganizarEncabezado()
        {
            _lblMarca.Visible = !_contraido;
            _lblMarcaIcono.Visible = !_contraido;
            if (_contraido)
            {
                _btnContraer.Location = new Point((_encabezado.Width - _btnContraer.Width) / 2, S(16));
            }
            else
            {
                _btnContraer.Location = new Point(_encabezado.Width - _btnContraer.Width - S(12), S(16));
                _lblMarca.Width = Math.Max(0, _btnContraer.Left - _lblMarca.Left - S(4));
                AjustarNombre();
            }
        }

        private void OrganizarCuerpo()
        {
            _cuerpo.SuspendLayout();

            // Una sección solo se muestra si tiene algún elemento visible (según permisos).
            EtiquetaSeccion? seccionActual = null;
            bool seccionConElementos = false;

            void CerrarSeccion()
            {
                if (seccionActual == null) return;
                seccionActual.Mostrar = seccionConElementos;
                seccionActual.Visible = seccionConElementos;
            }

            foreach (var control in _elementosCuerpo)
            {
                if (control is EtiquetaSeccion s)
                {
                    CerrarSeccion();
                    seccionActual = s;
                    seccionConElementos = false;
                }
                else if (control is ElementoMenu m)
                {
                    m.Visible = m.Mostrar;
                    seccionConElementos |= m.Mostrar;
                }
            }
            CerrarSeccion();

            int alto = S(4);
            foreach (var control in _elementosCuerpo)
            {
                if (control is ElementoMenu { Mostrar: true } || control is EtiquetaSeccion { Mostrar: true })
                    alto += control.Height;
            }
            _altoContenido = alto + S(8);
            _desplazamiento = Math.Clamp(_desplazamiento, 0, Math.Max(0, _altoContenido - _cuerpo.ClientSize.Height));

            int y = S(4) - _desplazamiento;
            int ancho = _cuerpo.ClientSize.Width;
            foreach (var control in _elementosCuerpo)
            {
                bool visible = control switch
                {
                    ElementoMenu m => m.Mostrar,
                    EtiquetaSeccion s => s.Mostrar,
                    _ => true
                };
                if (!visible) continue;
                control.SetBounds(0, y, ancho, control.Height);
                y += control.Height;
            }
            _cuerpo.ResumeLayout();
        }

        private void OrganizarPie()
        {
            int y = S(8);
            foreach (var e in _elementosPie)
            {
                e.SetBounds(0, y, _pie.Width, e.Height);
                y += e.Height;
            }
            _tarjetaUsuario.SetBounds(0, y + S(4), _pie.Width, _tarjetaUsuario.Height);
            _pie.Height = y + S(4) + _tarjetaUsuario.Height + S(8);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _toolTip.Dispose();
                _logo?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    internal sealed class EtiquetaSeccion : Control
    {
        private bool _contraido;

        public EtiquetaSeccion(string titulo)
        {
            Text = titulo.ToUpperInvariant();
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = MenuFondo;
            Font = new Font(FuenteTexto, 7.5F, FontStyle.Bold);
            Height = S(36);
        }

        /// <summary>Se calcula según si la sección tiene elementos a mostrar.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Mostrar { get; set; } = true;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Contraido
        {
            get => _contraido;
            set
            {
                _contraido = value;
                Height = value ? S(18) : S(36);
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (_contraido)
            {
                using var pen = new Pen(MenuSeparador);
                e.Graphics.DrawLine(pen, S(16), Height / 2, Width - S(16), Height / 2);
                return;
            }
            var r = new Rectangle(S(24), S(14), Width - S(32), Height - S(14));
            TextRenderer.DrawText(e.Graphics, Text, Font, r, MenuTextoTenue,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis);
        }
    }

    internal sealed class ElementoMenu : Control
    {
        private readonly string _icono;
        private readonly Font _fuenteIcono = new(FuenteIconos, 12F);
        private bool _hover;
        private bool _activo;
        private bool _contraido;
        private bool _mostrar = true;

        public event EventHandler? MostrarCambiado;

        public ElementoMenu(string icono, string texto)
        {
            _icono = icono;
            Texto = texto;
            AccessibleName = texto;
            AccessibleRole = AccessibleRole.MenuItem;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = MenuFondo;
            Font = new Font(FuenteTexto, 10F);
            Height = S(42);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        public string Texto { get; }

        /// <summary>Si el elemento debe mostrarse (según permisos). No depende de que el formulario esté visible.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Mostrar
        {
            get => _mostrar;
            set
            {
                if (_mostrar == value) return;
                _mostrar = value;
                MostrarCambiado?.Invoke(this, EventArgs.Empty);
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Activo
        {
            get => _activo;
            set { _activo = value; Invalidate(); }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Contraido
        {
            get => _contraido;
            set { _contraido = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode is Keys.Enter or Keys.Space)
            {
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            var fondo = new RectangleF(S(10), S(3), Width - S(20), Height - S(6));
            Color? colorFondo = _activo ? MenuActivo : (_hover || Focused) ? MenuHover : null;
            if (colorFondo is Color c)
            {
                using var brush = new SolidBrush(c);
                using var path = Redondeado(fondo, S(8));
                g.FillPath(brush, path);
            }
            if (_activo)
            {
                using var acento = new SolidBrush(Marca);
                using var barra = Redondeado(new RectangleF(S(10), S(11), S(4), Height - S(22)), S(2));
                g.FillPath(acento, barra);
            }

            var colorTexto = _activo || _hover ? Color.White : MenuTexto;
            if (_contraido)
            {
                TextRenderer.DrawText(g, _icono, _fuenteIcono, new Rectangle(0, 0, Width, Height), colorTexto,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                return;
            }

            TextRenderer.DrawText(g, _icono, _fuenteIcono, new Rectangle(S(24), 0, S(24), Height), colorTexto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, Texto, Font, new Rectangle(S(58), 0, Width - S(68), Height), colorTexto,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _fuenteIcono.Dispose();
            base.Dispose(disposing);
        }
    }

    internal sealed class TarjetaUsuario : Control
    {
        private bool _contraido;

        public TarjetaUsuario()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = MenuFondo;
            Font = new Font(FuenteTexto, 9.5F, FontStyle.Bold);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Nombre { get; set; } = "";
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Rol { get; set; } = "";
        public string Descripcion => $"{Nombre} · {Rol}";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Contraido
        {
            get => _contraido;
            set { _contraido = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int tam = S(38);
            int x = _contraido ? (Width - tam) / 2 : S(18);
            var circulo = new Rectangle(x, (Height - tam) / 2, tam, tam);
            using (var brush = new SolidBrush(Marca))
                g.FillEllipse(brush, circulo);

            var inicial = string.IsNullOrWhiteSpace(Nombre) ? "?" : Nombre.Trim()[..1].ToUpperInvariant();
            using (var fInicial = new Font(FuenteTexto, 12F, FontStyle.Bold))
                TextRenderer.DrawText(g, inicial, fInicial, circulo, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            if (_contraido) return;

            int tx = circulo.Right + S(12);
            int ancho = Width - tx - S(12);
            TextRenderer.DrawText(g, Nombre, Font, new Rectangle(tx, Height / 2 - S(19), ancho, S(19)), Color.White,
                TextFormatFlags.Left | TextFormatFlags.Bottom | TextFormatFlags.EndEllipsis);
            using var fRol = new Font(FuenteTexto, 8.5F);
            TextRenderer.DrawText(g, Rol, fRol, new Rectangle(tx, Height / 2 + S(1), ancho, S(18)), MenuTextoTenue,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Botón plano que muestra un icono de Segoe MDL2.</summary>
    internal sealed class BotonIcono : Control
    {
        private readonly Color _hoverColor;
        private readonly Font _fuente = new(FuenteIconos, 12F);
        private bool _hover;

        public BotonIcono(string icono, Color colorIcono, Color hover)
        {
            Text = icono;
            ForeColor = colorIcono;
            _hoverColor = hover;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode is Keys.Enter or Keys.Space) { OnClick(EventArgs.Empty); e.Handled = true; }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (_hover || Focused)
            {
                using var brush = new SolidBrush(_hoverColor);
                using var path = Redondeado(new RectangleF(0, 0, Width - 1, Height - 1), S(8));
                g.FillPath(brush, path);
            }
            TextRenderer.DrawText(g, Text, _fuente, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _fuente.Dispose();
            base.Dispose(disposing);
        }
    }
}
