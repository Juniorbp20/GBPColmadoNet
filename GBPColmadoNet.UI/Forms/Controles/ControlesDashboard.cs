using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;
using static GBPColmadoNet.UI.Forms.Controles.Tema;

namespace GBPColmadoNet.UI.Forms.Controles
{
    /// <summary>Base de las tarjetas blancas con esquinas redondeadas del panel principal.</summary>
    internal abstract class TarjetaBase : Control
    {
        protected TarjetaBase()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Fondo;
            Font = new Font(FuenteTexto, 9.5F);
        }

        protected static int Radio => S(12);

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = Redondeado(r, Radio))
            using (var brush = new SolidBrush(Tarjeta))
            using (var pen = new Pen(Borde))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
            PintarContenido(g);
        }

        protected abstract void PintarContenido(Graphics g);

        protected static void DibujarTexto(Graphics g, string texto, Font fuente, Rectangle r, Color color, TextFormatFlags flags) =>
            TextRenderer.DrawText(g, texto, fuente, r, color, flags | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
    }

    /// <summary>Aviso de una línea con icono que se puede pulsar (por ejemplo, para abrir la pantalla que lo resuelve).</summary>
    internal sealed class TarjetaAviso : TarjetaBase
    {
        private readonly Font _fuenteTexto = new(FuenteTexto, 10F, FontStyle.Bold);
        private readonly Font _fuenteAccion = new(FuenteTexto, 9.5F);
        private readonly Font _fuenteIcono = new(FuenteIconos, 14F);

        public TarjetaAviso()
        {
            Height = S(56);
            Cursor = Cursors.Hand;
            AccessibleRole = AccessibleRole.PushButton;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Acento { get; set; } = Ambar;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Accion { get; set; } = "Ver";

        public void Mostrar(string texto, Color acento)
        {
            Text = texto;
            AccessibleName = texto;
            Acento = acento;
            Invalidate();
        }

        protected override void PintarContenido(Graphics g)
        {
            using (var barra = new SolidBrush(Acento))
                g.FillRectangle(barra, S(1), S(10), S(4), Height - S(20));
            var centro = TextFormatFlags.VerticalCenter;
            DibujarTexto(g, Iconos.Alerta, _fuenteIcono, new Rectangle(S(18), 0, S(28), Height), Acento, centro);
            int anchoAccion = S(140);
            DibujarTexto(g, Text, _fuenteTexto, new Rectangle(S(52), 0, Width - S(52) - anchoAccion, Height), Texto, centro);
            DibujarTexto(g, Accion + "  ›", _fuenteAccion, new Rectangle(Width - anchoAccion - S(16), 0, anchoAccion, Height), Marca,
                centro | TextFormatFlags.Right);
        }
    }

    /// <summary>Indicador con icono, título, valor grande y una línea de detalle.</summary>
    internal sealed class TarjetaKpi : TarjetaBase
    {
        private readonly Font _fuenteTitulo = new(FuenteTexto, 9.5F);
        private readonly Font _fuenteValor = new(FuenteTexto, 20F, FontStyle.Bold);
        private readonly Font _fuenteDetalle = new(FuenteTexto, 8.5F);
        private readonly Font _fuenteIcono = new(FuenteIconos, 14F);

        public TarjetaKpi(string icono, string titulo, Color acento)
        {
            Icono = icono;
            Titulo = titulo;
            Acento = acento;
            Height = S(128);
            AccessibleRole = AccessibleRole.StaticText;
        }

        public string Icono { get; }
        public string Titulo { get; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color Acento { get; set; }
        public string Valor { get; private set; } = "—";
        public string Detalle { get; private set; } = "";
        public Color ColorValor { get; private set; } = Texto;

        public void Mostrar(string valor, string detalle, Color? colorValor = null)
        {
            Valor = valor;
            Detalle = detalle;
            ColorValor = colorValor ?? Texto;
            AccessibleName = $"{Titulo}: {valor}. {detalle}";
            Invalidate();
        }

        protected override void PintarContenido(Graphics g)
        {
            int pad = S(20);
            int tamIcono = S(40);
            var chip = new Rectangle(Width - pad - tamIcono, pad, tamIcono, tamIcono);
            using (var brush = new SolidBrush(Mezclar(Acento, Tarjeta, 0.12f)))
            using (var path = Redondeado(chip, S(10)))
                g.FillPath(brush, path);
            DibujarTexto(g, Icono, _fuenteIcono, chip, Acento, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            int anchoTexto = chip.Left - pad - S(8);
            DibujarTexto(g, Titulo, _fuenteTitulo, new Rectangle(pad, pad, anchoTexto, S(20)), TextoTenue, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            DibujarTexto(g, Valor, _fuenteValor, new Rectangle(pad, pad + S(24), Width - 2 * pad, S(42)), ColorValor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            DibujarTexto(g, Detalle, _fuenteDetalle, new Rectangle(pad, Height - pad - S(18), Width - 2 * pad, S(18)), TextoTenue, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fuenteTitulo.Dispose();
                _fuenteValor.Dispose();
                _fuenteDetalle.Dispose();
                _fuenteIcono.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>Gráfico de barras de las ventas por día.</summary>
    internal sealed class GraficoVentas : TarjetaBase
    {
        private readonly Font _fuenteTitulo = new(FuenteTexto, 11F, FontStyle.Bold);
        private readonly Font _fuenteSub = new(FuenteTexto, 9F);
        private readonly Font _fuenteEje = new(FuenteTexto, 8F);
        private readonly Font _fuenteValor = new(FuenteTexto, 8F, FontStyle.Bold);
        private readonly CultureInfo _cultura = CultureInfo.GetCultureInfo("es-DO");
        private IReadOnlyList<(DateTime Dia, decimal Total)> _datos = [];
        private int _indiceHover = -1;
        private readonly List<RectangleF> _barras = [];

        public GraficoVentas()
        {
            Height = S(320);
            AccessibleRole = AccessibleRole.Chart;
            AccessibleName = "Ventas de los últimos días";
        }

        public void Mostrar(IEnumerable<(DateTime Dia, decimal Total)> datos)
        {
            _datos = datos.ToList();
            AccessibleDescription = string.Join("; ", _datos.Select(d => $"{d.Dia:dddd d}: RD$ {d.Total:N2}"));
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int indice = _barras.FindIndex(b => e.X >= b.Left - S(6) && e.X <= b.Right + S(6));
            if (indice != _indiceHover)
            {
                _indiceHover = indice;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _indiceHover = -1;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void PintarContenido(Graphics g)
        {
            int pad = S(20);
            decimal totalPeriodo = _datos.Sum(d => d.Total);
            DibujarTexto(g, $"Ventas de los últimos {_datos.Count} días", _fuenteTitulo,
                new Rectangle(pad, pad, Width - 2 * pad, S(22)), Texto, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            DibujarTexto(g, $"Total del período: RD$ {totalPeriodo:N2}", _fuenteSub,
                new Rectangle(pad, pad + S(24), Width - 2 * pad, S(18)), TextoTenue, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            _barras.Clear();
            if (_datos.Count == 0) return;

            int anchoEje = S(64);
            var area = new Rectangle(pad + anchoEje, pad + S(60), Width - 2 * pad - anchoEje, Height - pad - S(60) - pad - S(22));
            if (area.Width <= 0 || area.Height <= 0) return;

            decimal maximo = EscalaMaxima(_datos.Max(d => d.Total));
            const int lineas = 5; // con máximos 1, 2, 2.5 o 5 × 10^n da pasos redondos
            using (var penGrid = new Pen(Borde) { DashStyle = DashStyle.Dash })
            {
                for (int i = 0; i <= lineas; i++)
                {
                    float y = area.Bottom - area.Height * i / (float)lineas;
                    g.DrawLine(penGrid, area.Left, y, area.Right, y);
                    var valor = maximo * i / lineas;
                    DibujarTexto(g, Compacto(valor), _fuenteEje, new Rectangle(pad, (int)y - S(9), anchoEje - S(8), S(18)),
                        TextoTenue, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
            }

            float hueco = area.Width / (float)_datos.Count;
            float anchoBarra = Math.Min(S(44f), hueco * 0.56f);
            for (int i = 0; i < _datos.Count; i++)
            {
                var (dia, total) = _datos[i];
                float alto = maximo == 0 ? 0 : (float)(total / maximo) * area.Height;
                float x = area.Left + hueco * i + (hueco - anchoBarra) / 2;
                var barra = new RectangleF(x, area.Bottom - alto, anchoBarra, alto);
                _barras.Add(barra);

                bool esHoy = i == _datos.Count - 1;
                bool hover = i == _indiceHover;
                var color = hover ? Mezclar(Marca, Color.Black, 0.85f) : esHoy ? Marca : Mezclar(Marca, Tarjeta, 0.45f);
                if (alto > 0.5f)
                {
                    using var brush = new SolidBrush(color);
                    using var path = Redondeado(barra, Math.Min(S(6f), Math.Min(anchoBarra, alto) / 2));
                    g.FillPath(brush, path);
                }

                var etiqueta = esHoy ? "Hoy" : dia.ToString("ddd d", _cultura);
                DibujarTexto(g, etiqueta, _fuenteEje, new Rectangle((int)(area.Left + hueco * i), area.Bottom + S(6), (int)hueco, S(18)),
                    esHoy ? Texto : TextoTenue, TextFormatFlags.HorizontalCenter | TextFormatFlags.Top);

                if ((hover || esHoy) && total > 0)
                {
                    var texto = $"RD$ {total:N0}";
                    var tam = TextRenderer.MeasureText(g, texto, _fuenteValor, Size.Empty, TextFormatFlags.NoPadding);
                    var caja = new Rectangle((int)(x + anchoBarra / 2 - tam.Width / 2) - S(6), (int)barra.Top - tam.Height - S(12), tam.Width + S(12), tam.Height + S(6));
                    caja.X = Math.Clamp(caja.X, area.Left, Math.Max(area.Left, area.Right - caja.Width));
                    using (var brush = new SolidBrush(Texto))
                    using (var path = Redondeado(caja, S(5)))
                        g.FillPath(brush, path);
                    DibujarTexto(g, texto, _fuenteValor, caja, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
        }

        private static decimal EscalaMaxima(decimal maximo)
        {
            if (maximo <= 0) return 1000m;
            // Redondear hacia arriba a 1, 2, 2.5 o 5 × 10^n para que el eje tenga números limpios.
            double magnitud = Math.Pow(10, Math.Floor(Math.Log10((double)maximo)));
            foreach (var paso in new[] { 1, 2, 2.5, 5, 10 })
            {
                var candidato = (decimal)(paso * magnitud);
                if (candidato >= maximo) return candidato;
            }
            return maximo;
        }

        private static string Compacto(decimal valor) => valor switch
        {
            >= 1_000_000 => $"{valor / 1_000_000:0.#}M",
            >= 1_000 => $"{valor / 1_000:0.#}k",
            _ => valor.ToString("0")
        };

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fuenteTitulo.Dispose();
                _fuenteSub.Dispose();
                _fuenteEje.Dispose();
                _fuenteValor.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    internal sealed record FilaLista(string Principal, string Secundario, string Valor, Color? ColorValor = null);

    /// <summary>Tarjeta con título y una lista de filas (texto, detalle y valor a la derecha).</summary>
    internal sealed class TarjetaLista : TarjetaBase
    {
        private readonly Font _fuenteTitulo = new(FuenteTexto, 11F, FontStyle.Bold);
        private readonly Font _fuenteSub = new(FuenteTexto, 9F);
        private readonly Font _fuentePrincipal = new(FuenteTexto, 9.5F, FontStyle.Bold);
        private readonly Font _fuenteSecundario = new(FuenteTexto, 8.5F);
        private readonly Font _fuenteValor = new(FuenteTexto, 9.5F, FontStyle.Bold);
        private IReadOnlyList<FilaLista> _filas = [];

        public TarjetaLista(string titulo, string mensajeVacio)
        {
            Titulo = titulo;
            MensajeVacio = mensajeVacio;
            Height = S(320);
            AccessibleRole = AccessibleRole.List;
            AccessibleName = titulo;
        }

        public string Titulo { get; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Subtitulo { get; set; } = "";
        public string MensajeVacio { get; }

        public static int AltoFila => S(48);
        public static int AltoEncabezado => S(72);

        public void Mostrar(IEnumerable<FilaLista> filas, string subtitulo)
        {
            _filas = filas.ToList();
            Subtitulo = subtitulo;
            AccessibleDescription = string.Join("; ", _filas.Select(f => $"{f.Principal} {f.Secundario} {f.Valor}"));
            Invalidate();
        }

        public int CantidadFilas => _filas.Count;

        protected override void PintarContenido(Graphics g)
        {
            int pad = S(20);
            DibujarTexto(g, Titulo, _fuenteTitulo, new Rectangle(pad, pad, Width - 2 * pad, S(22)), Texto, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            DibujarTexto(g, Subtitulo, _fuenteSub, new Rectangle(pad, pad + S(24), Width - 2 * pad, S(18)), TextoTenue, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            int y = AltoEncabezado;
            if (_filas.Count == 0)
            {
                DibujarTexto(g, MensajeVacio, _fuenteSub, new Rectangle(pad, y, Width - 2 * pad, Height - y - pad), TextoTenue,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                return;
            }

            using var pen = new Pen(Borde);
            foreach (var fila in _filas)
            {
                if (y + AltoFila > Height - S(8)) break;
                g.DrawLine(pen, pad, y, Width - pad, y);

                var tamValor = TextRenderer.MeasureText(g, fila.Valor, _fuenteValor, Size.Empty, TextFormatFlags.NoPadding);
                int anchoValor = Math.Min(tamValor.Width + S(4), (Width - 2 * pad) / 2);
                int anchoTexto = Width - 2 * pad - anchoValor - S(12);

                DibujarTexto(g, fila.Principal, _fuentePrincipal, new Rectangle(pad, y + S(7), anchoTexto, S(18)), Texto, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                DibujarTexto(g, fila.Secundario, _fuenteSecundario, new Rectangle(pad, y + S(26), anchoTexto, S(16)), TextoTenue, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                DibujarTexto(g, fila.Valor, _fuenteValor, new Rectangle(Width - pad - anchoValor, y, anchoValor, AltoFila), fila.ColorValor ?? Texto,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                y += AltoFila;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fuenteTitulo.Dispose();
                _fuenteSub.Dispose();
                _fuentePrincipal.Dispose();
                _fuenteSecundario.Dispose();
                _fuenteValor.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
