using System.Drawing.Printing;
using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;
using QuestPDF.Fluent;
using IDocument = QuestPDF.Infrastructure.IDocument;
using ImageFormat = QuestPDF.Infrastructure.ImageFormat;
using ImageGenerationSettings = QuestPDF.Infrastructure.ImageGenerationSettings;

namespace GBPColmadoNet.UI.Forms.Ventas
{
    /// <summary>
    /// La factura dentro del programa: se ve, se imprime en la impresora configurada y la ventana se cierra.
    /// Así no se abre ningún visor de PDF fuera de Cuadra POS.
    /// </summary>
    public sealed class VistaFacturaForm : Form
    {
        /// <summary>Resolución de la imagen: suficiente para la térmica y nítida en pantalla.</summary>
        private const int Dpi = 203;

        private readonly List<Bitmap> _paginas;
        private readonly string? _impresora;
        private readonly Label _estado = new() { AutoSize = true, ForeColor = Tema.TextoTenue, Anchor = AnchorStyles.Left };
        private int _paginaImpresa;
        private int _desdeY;

        public VistaFacturaForm(IDocument factura, string titulo, string? impresora)
        {
            _impresora = impresora;
            _paginas = factura.GenerateImages(new ImageGenerationSettings { RasterDpi = Dpi, ImageFormat = ImageFormat.Png })
                .Select(b => new Bitmap(new MemoryStream(b))).ToList();

            Text = titulo;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MinimizeBox = false;
            MaximizeBox = false;
            KeyPreview = true;
            BackColor = Tema.Fondo;
            Font = new Font("Segoe UI", 10F);
            Size = new Size(Tema.S(460), Math.Min(Screen.FromPoint(Cursor.Position).WorkingArea.Height - 40, Tema.S(760)));
            Icon = Tema.IconoApp;

            // El ticket a lo ancho de la ventana, con barra para bajar si es largo.
            var hoja = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false,
                Padding = new Padding(Tema.S(16)), BackColor = Tema.Fondo,
            };
            int ancho = Tema.S(380);
            foreach (var p in _paginas)
                hoja.Controls.Add(new PictureBox
                {
                    Image = p, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White,
                    Size = new Size(ancho, (int)(ancho * (double)p.Height / p.Width)),
                    Margin = new Padding(0, 0, 0, Tema.S(8)),
                });

            var imprimir = new Button { Text = "🖨  Imprimir", AutoSize = true, MinimumSize = new Size(Tema.S(120), Tema.S(38)) };
            Estilos.Boton(imprimir, EstiloBoton.Primario);
            imprimir.Click += (_, _) => Imprimir();
            var guardar = new Button { Text = "Guardar PDF", AutoSize = true, MinimumSize = new Size(0, Tema.S(38)) };
            Estilos.Boton(guardar, EstiloBoton.Secundario);
            guardar.Click += (_, _) => GuardarPdf(factura);
            var cerrar = new Button { Text = "Cerrar", AutoSize = true, MinimumSize = new Size(Tema.S(90), Tema.S(38)), DialogResult = DialogResult.Cancel };
            Estilos.Boton(cerrar, EstiloBoton.Secundario);

            var barra = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.RightToLeft, WrapContents = false,
                Padding = new Padding(Tema.S(12)), BackColor = Color.White,
            };
            barra.Controls.AddRange([cerrar, imprimir, guardar]);
            _estado.Text = string.IsNullOrWhiteSpace(impresora) ? "Impresora: la predeterminada de Windows" : $"Impresora: {impresora}";
            var pie = new Panel { Dock = DockStyle.Bottom, Height = Tema.S(26), Padding = new Padding(Tema.S(14), Tema.S(4), 0, 0), BackColor = Color.White };
            pie.Controls.Add(_estado);

            Controls.Add(hoja);
            Controls.Add(pie);
            Controls.Add(barra);
            AcceptButton = imprimir;
            CancelButton = cerrar;
            Shown += (_, _) => imprimir.Focus();
        }

        /// <summary>Imprime todo el ticket y cierra la ventana.</summary>
        private void Imprimir()
        {
            try
            {
                using var doc = new PrintDocument { DocumentName = Text };
                doc.PrintController = new StandardPrintController(); // sin la ventanita de "Imprimiendo página 1"
                if (!string.IsNullOrWhiteSpace(_impresora))
                {
                    doc.PrinterSettings.PrinterName = _impresora;
                    if (!doc.PrinterSettings.IsValid)
                    {
                        MessageBox.Show(this, $"No se encontró la impresora \"{_impresora}\". Revise Configuración → Ticket e impresión.",
                            Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                _paginaImpresa = 0;
                _desdeY = 0;
                doc.PrintPage += ImprimirPagina;
                doc.Print();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"No se pudo imprimir: {ex.GetBaseException().Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Cada imagen del ticket se pone al ancho imprimible del papel (80 mm en la térmica).
        /// Si no cabe en una hoja (impresora de carta con un ticket largo), sigue en la próxima.
        /// </summary>
        private void ImprimirPagina(object? sender, PrintPageEventArgs e)
        {
            var g = e.Graphics!;
            var area = e.PageSettings.PrintableArea; // en centésimas de pulgada
            float anchoPapel = Math.Min(area.Width, 315f); // nunca más de 80 mm
            var img = _paginas[_paginaImpresa];
            float escala = anchoPapel / img.Width;
            float altoHoja = area.Height;
            int altoRestante = img.Height - _desdeY;
            int altoTrozo = (int)Math.Min(altoRestante, altoHoja / escala);

            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(img, new RectangleF(0, 0, anchoPapel, altoTrozo * escala),
                new RectangleF(0, _desdeY, img.Width, altoTrozo), GraphicsUnit.Pixel);

            _desdeY += altoTrozo;
            if (_desdeY >= img.Height) { _paginaImpresa++; _desdeY = 0; }
            e.HasMorePages = _paginaImpresa < _paginas.Count;
        }

        private void GuardarPdf(IDocument factura)
        {
            using var dialogo = new SaveFileDialog
            {
                Filter = "PDF (*.pdf)|*.pdf", FileName = Text.Replace(" ", "_").Replace("#", "") + ".pdf", OverwritePrompt = true,
            };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                factura.GeneratePdf(dialogo.FileName);
                _estado.Text = $"Guardado en {Path.GetFileName(dialogo.FileName)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"No se pudo guardar: {ex.GetBaseException().Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _paginas.ForEach(p => p.Dispose());
            base.Dispose(disposing);
        }

        /// <summary>Muestra la factura de la venta dentro del programa (al vender y al reimprimir).</summary>
        public static void Mostrar(IWin32Window? dueno, ConfiguracionesNegocio? config, Venta venta, PagoFactura? pago)
        {
            var documento = Factura.Crear(config, venta, pago, LogoNegocio.LeerBytes());
            using var vista = new VistaFacturaForm(documento, $"Factura #{venta.VentaId:D6}", config?.ImpresoraPredeterminada);
            vista.ShowDialog(dueno);
        }
    }
}
