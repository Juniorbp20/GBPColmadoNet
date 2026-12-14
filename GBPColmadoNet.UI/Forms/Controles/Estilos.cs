using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using static GBPColmadoNet.UI.Forms.Controles.Tema;

namespace GBPColmadoNet.UI.Forms.Controles
{
    public enum EstiloBoton
    {
        /// <summary>Acción principal del formulario (Guardar, Confirmar…).</summary>
        Primario,
        /// <summary>Acciones secundarias (Cancelar, Limpiar, Buscar…).</summary>
        Secundario,
        /// <summary>Acciones destructivas (Eliminar, Anular…).</summary>
        Peligro,
        /// <summary>Botón sin fondo, como un enlace.</summary>
        Texto
    }

    /// <summary>
    /// Aplica el estilo visual de la aplicación a formularios hechos con el diseñador,
    /// sin cambiar los tipos de sus controles. Se usa desde <see cref="FormularioBase"/>
    /// o llamando a <see cref="Aplicar(Control)"/>.
    /// </summary>
    public static class Estilos
    {
        /// <summary>El color que usan hoy los botones de acción principal en los formularios.</summary>
        private static readonly Color VerdeAzuladoAnterior = Color.Teal;

        private static readonly ConditionalWeakTable<Button, PintorBoton> Pintores = new();

        /// <summary>Recorre el control y sus hijos y les aplica el estilo según su tipo.</summary>
        public static void Aplicar(Control raiz)
        {
            if (raiz is Form form)
            {
                if (EsColorSistema(form.BackColor)) form.BackColor = Fondo;
                if (EsColorTexto(form.ForeColor)) form.ForeColor = Texto;
            }

            foreach (Control control in raiz.Controls)
            {
                switch (control)
                {
                    case EncabezadoFormulario or BarraAcciones:
                        break;
                    case Button boton:
                        Boton(boton, InferirEstilo(boton));
                        break;
                    case DataGridView tabla:
                        Tabla(tabla);
                        break;
                    case TextBox or MaskedTextBox or NumericUpDown or ComboBox or DateTimePicker:
                        Campo(control);
                        break;
                    case Label etiqueta:
                        Etiqueta(etiqueta);
                        break;
                    case Panel or GroupBox or TableLayoutPanel or FlowLayoutPanel:
                        if (control.BackColor == VerdeAzuladoAnterior) control.BackColor = Marca;
                        if (EsColorTexto(control.ForeColor)) control.ForeColor = Texto;
                        break;
                }

                if (control.HasChildren && control is not DataGridView)
                    Aplicar(control);
            }
        }

        /// <summary>
        /// Botón de acción principal: el AcceptButton del formulario o el que ya tenía fondo verde azulado.
        /// Eliminar/Anular se marcan como peligro. El resto, secundario.
        /// </summary>
        private static EstiloBoton InferirEstilo(Button boton)
        {
            if (boton.FindForm()?.AcceptButton == boton || boton.BackColor == VerdeAzuladoAnterior)
                return EstiloBoton.Primario;

            var texto = $"{boton.Name} {boton.Text}".ToLowerInvariant();
            if (texto.Contains("eliminar") || texto.Contains("borrar") || texto.Contains("anular"))
                return EstiloBoton.Peligro;

            return EstiloBoton.Secundario;
        }

        public static void Boton(Button boton, EstiloBoton estilo)
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.UseVisualStyleBackColor = false;
            boton.Cursor = Cursors.Hand;

            var (fondo, texto, borde) = Colores(estilo);
            boton.BackColor = fondo;
            boton.ForeColor = texto;
            boton.FlatAppearance.BorderColor = borde;

            if (Pintores.TryGetValue(boton, out var pintor))
            {
                pintor.Estilo = estilo;
                boton.Invalidate();
            }
            else
            {
                Pintores.Add(boton, new PintorBoton(boton, estilo));
            }
        }

        internal static (Color Fondo, Color Texto, Color Borde) Colores(EstiloBoton estilo) => estilo switch
        {
            EstiloBoton.Primario => (Marca, Color.White, Marca),
            EstiloBoton.Peligro => (Rojo, Color.White, Rojo),
            EstiloBoton.Texto => (Color.Transparent, Marca, Color.Transparent),
            _ => (Tarjeta, Texto, Borde)
        };

        public static void Tabla(DataGridView tabla)
        {
            tabla.BorderStyle = BorderStyle.None;
            tabla.BackgroundColor = Tarjeta;
            tabla.GridColor = Borde;
            tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tabla.RowHeadersVisible = false;
            tabla.EnableHeadersVisualStyles = false;
            tabla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabla.ColumnHeadersHeight = S(42);
            tabla.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            tabla.RowTemplate.Height = S(38);
            foreach (DataGridViewRow fila in tabla.Rows)
                fila.Height = S(38);
            if (tabla.ReadOnly)
                tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            var seleccion = Mezclar(Marca, Tarjeta, 0.14f);
            // Margen interno pequeño: muchas tablas tienen columnas angostas y no hay que esconder su contenido.
            var padding = new Padding(S(6), 0, S(2), 0);

            tabla.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = TextoTenue,
                SelectionBackColor = Color.FromArgb(248, 250, 252),
                SelectionForeColor = TextoTenue,
                Font = new Font(FuenteTexto, 9F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                Padding = padding,
                WrapMode = DataGridViewTriState.False
            };
            tabla.DefaultCellStyle = new DataGridViewCellStyle(tabla.DefaultCellStyle)
            {
                BackColor = Tarjeta,
                ForeColor = Texto,
                SelectionBackColor = seleccion,
                SelectionForeColor = Texto,
                Font = new Font(FuenteTexto, 9.5F),
                Padding = padding,
                // Con alto de fila fijo, el texto largo se corta con "…" en vez de partirse en líneas ocultas.
                WrapMode = DataGridViewTriState.False
            };
            tabla.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle(tabla.AlternatingRowsDefaultCellStyle)
            {
                BackColor = Color.FromArgb(248, 250, 252),
                SelectionBackColor = seleccion,
                SelectionForeColor = Texto
            };

            // Las columnas con estilo propio del diseñador (p. ej. formato de moneda) conservan su formato.
            foreach (DataGridViewColumn columna in tabla.Columns)
            {
                if (columna.HasDefaultCellStyle)
                {
                    columna.DefaultCellStyle.Padding = padding;
                    columna.DefaultCellStyle.SelectionBackColor = seleccion;
                    columna.DefaultCellStyle.SelectionForeColor = Texto;
                }
            }
        }

        public static void Campo(Control campo)
        {
            switch (campo)
            {
                case TextBox t:
                    t.BorderStyle = BorderStyle.FixedSingle;
                    if (!t.ReadOnly && EsColorSistema(t.BackColor, SystemColors.Window)) t.BackColor = Tarjeta;
                    // Los montos (alineados a la derecha) se comportan como los campos numéricos.
                    if (t.TextAlign == HorizontalAlignment.Right && !t.Multiline) ProtegerEntrada(t);
                    break;
                case MaskedTextBox m:
                    m.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case NumericUpDown n:
                    n.BorderStyle = BorderStyle.FixedSingle;
                    ProtegerEntrada(n);
                    break;
                case ComboBox c:
                    ProtegerEntrada(c);
                    break;
            }
            if (EsColorTexto(campo.ForeColor)) campo.ForeColor = Texto;
        }

        private static readonly ConditionalWeakTable<Control, object> Protegidos = new();

        /// <summary>
        /// Evita cambiar cantidades sin querer:
        /// - Números y montos: al entrar (con Tab o con clic) se selecciona todo el valor, así lo que
        ///   se escribe lo reemplaza; antes el "0.00" quedaba y escribir 5 podía dar 50 o 0.005.
        /// - Números y listas: la rueda del mouse ya no cambia el valor; solo desplaza la ventana.
        ///   Con la lista desplegada la rueda sigue moviéndose por las opciones.
        /// </summary>
        public static void ProtegerEntrada(Control campo)
        {
            if (Protegidos.TryGetValue(campo, out _)) return;
            Protegidos.Add(campo, new object());

            if (campo is NumericUpDown or TextBox)
            {
                campo.Enter += (_, _) =>
                {
                    // Después del clic: si se selecciona dentro del Enter, el clic mueve el cursor y la deshace.
                    if (campo.IsHandleCreated) campo.BeginInvoke(() => SeleccionarTodo(campo));
                };
            }

            if (campo is NumericUpDown or ComboBox)
            {
                campo.MouseWheel += (_, e) =>
                {
                    if (campo is ComboBox { DroppedDown: true }) return;
                    if (e is HandledMouseEventArgs h) h.Handled = true;
                    // La rueda desplaza el contenedor con barra de desplazamiento, si lo hay.
                    for (var padre = campo.Parent; padre != null; padre = padre.Parent)
                    {
                        if (padre is ScrollableControl { AutoScroll: true, VerticalScroll.Visible: true } sc)
                        {
                            int y = Math.Max(0, -sc.AutoScrollPosition.Y - e.Delta / 2);
                            sc.AutoScrollPosition = new Point(-sc.AutoScrollPosition.X, y);
                            break;
                        }
                    }
                };
            }
        }

        private static void SeleccionarTodo(Control campo)
        {
            if (!campo.Focused && !campo.ContainsFocus) return;
            switch (campo)
            {
                case NumericUpDown n:
                    n.Select(0, n.Text.Length);
                    break;
                case TextBox t:
                    t.SelectAll();
                    break;
            }
        }

        public static void Etiqueta(Label etiqueta)
        {
            if (EsColorTexto(etiqueta.ForeColor)) etiqueta.ForeColor = Texto;
            else if (etiqueta.ForeColor == Color.DimGray || etiqueta.ForeColor == Color.Gray) etiqueta.ForeColor = TextoTenue;
            else if (etiqueta.ForeColor == VerdeAzuladoAnterior) etiqueta.ForeColor = Marca;
        }

        /// <summary>Permite agrandar y maximizar el formulario; el tamaño actual queda como mínimo.</summary>
        public static void HacerRedimensionable(Form form, Size? minimo = null)
        {
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;
            form.MinimumSize = minimo ?? form.Size;
        }

        private static bool EsColorTexto(Color c) =>
            c == Color.Black || c == SystemColors.ControlText || c == SystemColors.WindowText;

        private static bool EsColorSistema(Color c) =>
            c == SystemColors.Control || c == Color.FromKnownColor(KnownColor.Control);

        private static bool EsColorSistema(Color c, Color sistema) => c == sistema;

        /// <summary>
        /// Dibuja el botón con esquinas redondeadas sobre el pintado estándar, para que
        /// los botones existentes se vean modernos sin cambiar su tipo en el diseñador.
        /// </summary>
        private sealed class PintorBoton
        {
            private readonly Button _boton;
            private bool _hover;
            private bool _presionado;

            public PintorBoton(Button boton, EstiloBoton estilo)
            {
                _boton = boton;
                Estilo = estilo;
                boton.Paint += Pintar;
                boton.MouseEnter += (_, _) => { _hover = true; boton.Invalidate(); };
                boton.MouseLeave += (_, _) => { _hover = false; _presionado = false; boton.Invalidate(); };
                boton.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) { _presionado = true; boton.Invalidate(); } };
                boton.MouseUp += (_, _) => { _presionado = false; boton.Invalidate(); };
                boton.EnabledChanged += (_, _) => boton.Invalidate();
                boton.GotFocus += (_, _) => boton.Invalidate();
                boton.LostFocus += (_, _) => boton.Invalidate();
            }

            public EstiloBoton Estilo { get; set; }

            private void Pintar(object? sender, PaintEventArgs e)
            {
                var g = e.Graphics;
                var fondoPadre = ColorFondoPadre(_boton);
                g.Clear(fondoPadre);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                var (fondo, texto, borde) = Colores(Estilo);
                if (Estilo == EstiloBoton.Texto) fondo = fondoPadre;

                if (!_boton.Enabled)
                {
                    fondo = Mezclar(fondo, fondoPadre, 0.45f);
                    texto = Mezclar(texto, fondo, 0.6f);
                    borde = Mezclar(borde, fondoPadre, 0.45f);
                }
                else if (_presionado)
                {
                    fondo = Estilo is EstiloBoton.Secundario or EstiloBoton.Texto
                        ? Mezclar(Marca, fondoPadre, 0.16f)
                        : Mezclar(fondo, Color.Black, 0.8f);
                }
                else if (_hover)
                {
                    fondo = Estilo is EstiloBoton.Secundario or EstiloBoton.Texto
                        ? Mezclar(Marca, fondoPadre, 0.08f)
                        : Mezclar(fondo, Color.Black, 0.9f);
                }

                var r = new RectangleF(0.5f, 0.5f, _boton.Width - 1.5f, _boton.Height - 1.5f);
                using (var path = Redondeado(r, S(8)))
                {
                    using (var brush = new SolidBrush(fondo))
                        g.FillPath(brush, path);
                    if (Estilo == EstiloBoton.Secundario)
                    {
                        using var pen = new Pen(_hover && _boton.Enabled ? Mezclar(Marca, Borde, 0.5f) : borde);
                        g.DrawPath(pen, path);
                    }
                }

                if (_boton.Focused && _boton.Enabled)
                {
                    using var pen = new Pen(Mezclar(Marca, fondoPadre, 0.55f), S(2f));
                    using var foco = Redondeado(new RectangleF(S(2f), S(2f), _boton.Width - S(4f) - 1, _boton.Height - S(4f) - 1), S(6));
                    g.DrawPath(pen, foco);
                }

                var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
                flags |= _boton.TextAlign switch
                {
                    ContentAlignment.MiddleLeft or ContentAlignment.TopLeft or ContentAlignment.BottomLeft => TextFormatFlags.Left,
                    ContentAlignment.MiddleRight or ContentAlignment.TopRight or ContentAlignment.BottomRight => TextFormatFlags.Right,
                    _ => TextFormatFlags.HorizontalCenter
                };
                if (!_boton.UseMnemonic) flags |= TextFormatFlags.NoPrefix;

                // Margen pequeño: los botones existentes están dimensionados para su texto.
                var areaTexto = new Rectangle(S(2), 0, _boton.Width - S(4), _boton.Height);
                if (_boton.Image != null)
                {
                    var img = _boton.Image;
                    int alto = Math.Min(img.Height, _boton.Height - S(12));
                    int ancho = img.Width * alto / Math.Max(1, img.Height);
                    var tamTexto = TextRenderer.MeasureText(g, _boton.Text, _boton.Font);
                    int total = ancho + (string.IsNullOrEmpty(_boton.Text) ? 0 : S(8) + tamTexto.Width);
                    int x = Math.Max(S(8), (_boton.Width - total) / 2);
                    g.DrawImage(img, new Rectangle(x, (_boton.Height - alto) / 2, ancho, alto));
                    areaTexto = new Rectangle(x + ancho + S(8), 0, _boton.Width - x - ancho - S(16), _boton.Height);
                    flags = (flags & ~(TextFormatFlags.HorizontalCenter | TextFormatFlags.Right)) | TextFormatFlags.Left;
                }

                // Misma fuente del botón (no negrita) para que el texto quepa en el ancho que ya tiene.
                TextRenderer.DrawText(g, _boton.Text, _boton.Font, areaTexto, texto, flags);
            }

            private static Color ColorFondoPadre(Control control)
            {
                for (var p = control.Parent; p != null; p = p.Parent)
                {
                    if (p.BackColor.A == 255) return p.BackColor;
                }
                return Fondo;
            }
        }
    }
}
