using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.UI.Forms.Inventario.ESForm
{
    /// <summary>
    /// Importa productos desde un archivo. Primero muestra qué se va a crear, actualizar o descartar
    /// (con el motivo); solo guarda cuando el administrador confirma.
    /// </summary>
    public partial class ImportarInventarioForm : FormularioBase
    {
        private readonly InventarioArchivoService _service;
        private List<FilaInventario> _filas = [];
        private bool _soloErrores;

        private sealed record Vista(int Linea, string Accion, string? Codigo, string? Nombre, string? Categoria, string? Proveedor,
            string? SeVendePor, decimal? PrecioCompra, decimal? PrecioVenta, decimal? Itbis, decimal? Stock, decimal? Minimo,
            string Observaciones, bool Valida, bool ConAvisos);

        public ImportarInventarioForm(InventarioArchivoService service)
        {
            InitializeComponent();
            _service = service;
            encabezado.Icono = Tema.Iconos.Lista;
            // Muchas columnas: se abre a pantalla completa para que se lean sin cortarse.
            WindowState = FormWindowState.Maximized;

            var columnas = new[]
            {
                new ColumnaTabla("Linea", "Línea", 50),
                new ColumnaTabla("Accion", "Acción", 100),
                new ColumnaTabla("Codigo", "Código", 110),
                new ColumnaTabla("Nombre", "Nombre", 200),
                new ColumnaTabla("Categoria", "Categoría", 110),
                new ColumnaTabla("Proveedor", "Proveedor", 130),
                new ColumnaTabla("SeVendePor", "Se vende por", 110),
                new ColumnaTabla("PrecioCompra", "Compra", 85, "N2"),
                new ColumnaTabla("PrecioVenta", "Venta", 85, "N2"),
                new ColumnaTabla("Itbis", "ITBIS", 65, "0.##"),
                new ColumnaTabla("Stock", "Stock", 70, "0.##"),
                new ColumnaTabla("Minimo", "Mínimo", 75, "0.##"),
                new ColumnaTabla("Observaciones", "Observaciones", 300),
            };
            vistaPreviaDataGridView.DataBindingComplete += (_, _) =>
            {
                ColumnasTabla.Configurar(vistaPreviaDataGridView, columnas);
                foreach (DataGridViewRow fila in vistaPreviaDataGridView.Rows)
                {
                    if (fila.DataBoundItem is not Vista v) continue;
                    var color = !v.Valida ? Tema.Rojo : v.ConAvisos ? Tema.Ambar : (Color?)null;
                    if (color == null) continue;
                    foreach (string c in new[] { "Accion", "Observaciones" })
                        if (vistaPreviaDataGridView.Columns[c] is { } col) fila.Cells[col.Index].Style.ForeColor = color.Value;
                }
            };
            btnImportar.Enabled = false;
            btnSoloErrores.Enabled = false;
            lblConteo.Text = "Elija un archivo para ver la vista previa. Si no tiene uno, descargue la plantilla.";
        }

        private void ImportarInventarioForm_Load(object sender, EventArgs e)
        {
            if (!SessionManager.EsAdmin)
            {
                MessageBox.Show("Solo el administrador puede importar el inventario.", "Permiso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
            }
        }

        private async void btnElegir_Click(object sender, EventArgs e)
        {
            using var dialogo = new OpenFileDialog
            {
                Title = "Elegir archivo de inventario",
                Filter = ArchivoUI.FiltroImportar,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;
            await CargarAsync(dialogo.FileName);
        }

        /// <summary>Lee y revisa el archivo (también usado al abrir con una ruta).</summary>
        public async Task CargarAsync(string ruta)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                _filas = await _service.PrepararAsync(ruta);
                encabezado.Subtitulo = $"Archivo: {Path.GetFileName(ruta)}";
                _soloErrores = false;
                Mostrar();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "No se puede leer el archivo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IOException)
            {
                MessageBox.Show("No se pudo abrir el archivo. Si está abierto en Excel, ciérrelo o guárdelo e intente de nuevo.",
                    "Archivo en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo leer el archivo: {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void Mostrar()
        {
            vistaPreviaDataGridView.DataSource = _filas
                .Where(f => !_soloErrores || !f.Valida)
                .Select(f => new Vista(f.Linea, f.Accion, f.Codigo, f.Nombre, f.Categoria, f.Proveedor,
                    f.UnidadVenta == Data.Models.UnidadVenta.Paquete && f.UnidadesPorPaquete != null ? $"Paquete de {f.UnidadesPorPaquete}" : f.UnidadVenta,
                    f.PrecioCompra, f.PrecioVenta, f.TasaItbis, f.Stock, f.StockMinimo, f.Observaciones, f.Valida, f.Avisos.Count > 0))
                .ToList();

            int nuevos = _filas.Count(f => f.Valida && f.ProductoId == null);
            int actualizar = _filas.Count(f => f.Valida && f.ProductoId != null);
            int errores = _filas.Count(f => !f.Valida);
            lblConteo.Text = _filas.Count == 0
                ? "El archivo no tiene productos debajo de la fila de títulos."
                : $"{nuevos} nuevos · {actualizar} para actualizar · {errores} con errores (no se importan)" +
                  (errores > 0 ? ". Corrija el archivo y vuelva a elegirlo, o importe solo los correctos." : ".");
            lblConteo.ForeColor = errores > 0 ? Tema.Rojo : Color.DimGray;
            btnImportar.Enabled = nuevos + actualizar > 0;
            btnImportar.Text = nuevos + actualizar > 0 ? $"Importar {nuevos + actualizar}" : "Importar";
            btnSoloErrores.Enabled = errores > 0;
            btnSoloErrores.Text = _soloErrores ? "Ver todos" : "Ver solo errores";
        }

        private void btnSoloErrores_Click(object sender, EventArgs e)
        {
            _soloErrores = !_soloErrores;
            Mostrar();
        }

        private async void btnImportar_Click(object sender, EventArgs e)
        {
            int nuevos = _filas.Count(f => f.Valida && f.ProductoId == null);
            int actualizar = _filas.Count(f => f.Valida && f.ProductoId != null);
            int errores = _filas.Count(f => !f.Valida);
            string texto = $"Se van a crear {nuevos} productos y actualizar {actualizar}." +
                           (errores > 0 ? $"\n{errores} filas con errores no se importan." : "") +
                           "\n\nEl stock de los productos nuevos entra como saldo inicial. El de los que ya existen no cambia." +
                           "\n\n¿Importar?";
            if (MessageBox.Show(texto, "Confirmar importación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            btnImportar.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                var r = await _service.ImportarAsync(_filas);
                Cursor = Cursors.Default;
                string extra = (r.CategoriasNuevas > 0 ? $"\nCategorías nuevas: {r.CategoriasNuevas}." : "") +
                               (r.ProveedoresNuevos > 0 ? $"\nProveedores nuevos: {r.ProveedoresNuevos}." : "");
                MessageBox.Show($"Importación terminada.\n\nProductos nuevos: {r.Creados}.\nProductos actualizados: {r.Actualizados}.{extra}",
                    "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                // Todo se guarda en una sola operación: si falla, no quedó nada a medias.
                MessageBox.Show($"No se importó nada: {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnImportar.Enabled = true;
            }
        }

        private void btnPlantilla_Click(object sender, EventArgs e) => ArchivoUI.GuardarPlantilla(this);
    }
}
