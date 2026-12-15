using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using System.Threading.Tasks;
using ListarModel = GBPColmadoNet.Data.Models.Producto;

namespace GBPColmadoNet.UI.Forms.Inventario.ESForm
{

    public partial class ListarProductosList : FormularioBase
    {
        private readonly ProductoService _service;
        // para la barra de busqueda
        private CancellationTokenSource? _cancellationTokenSource;
        private bool _isSearching = false;
        private bool _viendoInactivos = false;

        public ListarProductosList(ProductoService service)
        {
            InitializeComponent();
            _service = service;

            encabezado.Icono = Tema.Iconos.Paquete;
            productoDataGridView.DataBindingComplete += (_, _) => ColumnasTabla.Configurar(productoDataGridView,
                new ColumnaTabla("ProductoId", "ID", 50),
                new ColumnaTabla("CodigoBarras", "Código", 110),
                new ColumnaTabla("Nombre", "Producto", 240),
                new ColumnaTabla("UnidadTexto", "Se vende por", 115),
                new ColumnaTabla("PrecioCompra", "Costo", 85, "N2"),
                new ColumnaTabla("PrecioVenta", "Precio", 85, "N2"),
                new ColumnaTabla("Stock", "Stock", 75, "N2"),
                new ColumnaTabla("TasaItbis", "ITBIS %", 70, "N0"));
            productoDataGridView.CellFormatting += ResaltarStockCritico;
            ColumnasTabla.MostrarConteo(productoDataGridView, lblConteo, "producto", "productos");
            ColumnasTabla.AlActivarFila(productoDataGridView, () => btnModificar.PerformClick());
        }

        // Mismo umbral que el panel principal: el stock bajo se ve en rojo.
        private void ResaltarStockCritico(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || productoDataGridView.Columns[e.ColumnIndex].Name != "Stock") return;
            if (productoDataGridView.Rows[e.RowIndex].DataBoundItem is ListarModel p && (p.Stock ?? 0) <= DashboardService.UmbralStockCritico)
            {
                e.CellStyle!.ForeColor = Tema.Rojo;
                e.CellStyle.Font = new Font(Tema.FuenteTexto, 9.5F, FontStyle.Bold);
            }
        }

        private async void ESList_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                bool estadoBuscado = !_viendoInactivos;
                var productosParaMostrar = await _service.GetList(d => (d.Activo ?? true) == estadoBuscado);
                productoDataGridView.DataSource = null;
                productoDataGridView.DataSource = productosParaMostrar;

                ConfigurarDiseñoGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los datos: {ex.Message}", "Error de Carga",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarDiseñoGrid()
        {
            // Las columnas se configuran en DataBindingComplete (ver constructor).
        }

        private async void btnEntrada_Click(object sender, EventArgs e)
        {
            var EForm = Program.ServiceProvider.GetRequiredService<CrearProductoForm>();
            EForm.ShowDialog();
            await LoadDataAsync();
        }

        private async void btnSalida_Click(object sender, EventArgs e)
        {
            var eForm = Program.ServiceProvider.GetRequiredService<EForm>();
            eForm.ShowDialog();
            await LoadDataAsync();
        }

        /// <summary>Acciones menos frecuentes: abrir paquete e importar/exportar el inventario.</summary>
        private void btnMas_Click(object sender, EventArgs e)
        {
            var menu = new ContextMenuStrip { Font = btnMas.Font, ShowImageMargin = false };
            menu.Items.Add("Abrir paquete...", null, async (_, _) => await AbrirPaqueteAsync());
            menu.Items.Add(new ToolStripSeparator());
            var importar = menu.Items.Add("Importar desde Excel o CSV...", null, async (_, _) =>
            {
                var form = Program.ServiceProvider.GetRequiredService<ImportarInventarioForm>();
                if (form.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
            });
            importar.Enabled = SessionManager.EsAdmin;
            if (!importar.Enabled) importar.ToolTipText = "Solo el administrador puede importar.";
            menu.Items.Add("Exportar inventario...", null, async (_, _) =>
            {
                try
                {
                    var filas = await Program.ServiceProvider.GetRequiredService<InventarioArchivoService>().FilasInventarioAsync();
                    ArchivoUI.Exportar(this, "Inventario", "Inventario", InventarioArchivoService.Encabezados, filas);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"No se pudo exportar: {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Descargar plantilla para importar...", null, (_, _) => ArchivoUI.GuardarPlantilla(this));
            menu.Closed += (_, _) => BeginInvoke(menu.Dispose);
            menu.Show(btnMas, new Point(0, btnMas.Height));
        }

        private async Task AbrirPaqueteAsync()
        {
            if (productoDataGridView.CurrentRow?.DataBoundItem is not ListarModel entidad)
            {
                MessageBox.Show("Seleccione el paquete que quiere abrir.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var form = Program.ServiceProvider.GetRequiredService<AbrirPaqueteForm>();
            form.PaqueteId = entidad.ProductoId;
            if (form.ShowDialog(this) == DialogResult.OK) await LoadDataAsync();
        }

        private void btnMovimientos_Click(object sender, EventArgs e)
        {
            if (productoDataGridView.CurrentRow?.DataBoundItem is not ListarModel entidad)
            {
                MessageBox.Show("Seleccione un producto para ver sus movimientos.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var form = Program.ServiceProvider.GetRequiredService<GBPColmadoNet.UI.Forms.Historial.HMovimientosList.HMovimientosList>();
            form.Producto = entidad;
            form.ShowDialog(this);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (productoDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un registro para modificar.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var entidad = (ListarModel)productoDataGridView.CurrentRow.DataBoundItem!;

            var form = ActivatorUtilities.CreateInstance<ModificarInventarioForm>(
                Program.ServiceProvider, entidad!);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _ = LoadDataAsync();
            }
        }

        private void btnELiminar_Click(object sender, EventArgs e)
        {
            if (productoDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un registro.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var entidad = (ListarModel)productoDataGridView.CurrentRow.DataBoundItem!;

            string accion = _viendoInactivos ? "activar" : "desactivar";
            var result = MessageBox.Show(
                $"¿Desea {accion} el producto '{entidad.Nombre ?? "Producto"}'?",
                $"Confirmar {accion}", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _ = CambiarEstadoAsync(entidad);
            }
        }

        private async Task CambiarEstadoAsync(ListarModel entidad)
        {
            try
            {
                // Solo cambia el estado: no se guarda el resto del producto leído en la lista (podría estar viejo).
                var success = await _service.CambiarActivoAsync(entidad.ProductoId, _viendoInactivos);

                if (success)
                {
                    MessageBox.Show($"Producto {(_viendoInactivos ? "activado" : "desactivado")} correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                }
                else
                {
                    MessageBox.Show("No se pudo cambiar el estado del producto.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                var realMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Error al cambiar estado: {realMsg}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnToggleVista_Click(object sender, EventArgs e)
        {
            _viendoInactivos = !_viendoInactivos;
            if (_viendoInactivos)
            {
                btnToggleVista.Text = "Ver activos";
                btnELiminar.Text = "Activar";
                Estilos.Boton(btnELiminar, EstiloBoton.Secundario);
                encabezado.Titulo = "Productos inactivos";
            }
            else
            {
                btnToggleVista.Text = "Ver inactivos";
                btnELiminar.Text = "Desactivar";
                Estilos.Boton(btnELiminar, EstiloBoton.Peligro);
                encabezado.Titulo = "Productos";
            }
            await LoadDataAsync();
        }

        private async void txBuscarProducto_TextChanged(object sender, EventArgs e)
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource = new CancellationTokenSource();
            var token = _cancellationTokenSource.Token;

            try
            {
                // Esperar 400ms para evitar múltiples consultas mientras el usuario escribe (Debounce)
                await Task.Delay(400, token);
                if (token.IsCancellationRequested) return;

                // Esperar si hay otra consulta ejecutándose para evitar el error de DbContext
                while (_isSearching)
                {
                    await Task.Delay(50, token);
                    if (token.IsCancellationRequested) return;
                }

                _isSearching = true;

                string criterio = txBuscarProducto.Text.Trim();

                if (string.IsNullOrWhiteSpace(criterio))
                {
                    await LoadDataAsync();
                }
                else
                {
                    bool esNumero = int.TryParse(criterio, out int idBusqueda);

                    bool estadoBuscado = !_viendoInactivos;
                    var resultados = await _service.GetList(p =>
                        ((p.Activo ?? true) == estadoBuscado) &&
                        (p.Nombre.Contains(criterio) ||
                        (p.CodigoBarras != null && p.CodigoBarras.Contains(criterio)) ||
                        (esNumero && p.ProductoId == idBusqueda))
                    );

                    if (!token.IsCancellationRequested)
                    {
                        productoDataGridView.DataSource = resultados;
                    }
                }
            }
            catch (TaskCanceledException)
            {
                // Se ignora porque significa que el usuario siguió escribiendo
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar producto: {ex.Message}", "Error de Búsqueda",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isSearching = false;
            }
        }

        private async void lbSalidaProductoss_Click(object sender, EventArgs e)
        {
            var salidaProductos = Program.ServiceProvider.GetRequiredService<SForm>();
            salidaProductos.ShowDialog();
            await LoadDataAsync();
        }
    }
}
