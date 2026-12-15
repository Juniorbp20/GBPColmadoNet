using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.UI.Forms.Inventario.ESForm
{
    public partial class SForm : GBPColmadoNet.UI.Forms.Controles.FormularioBase
    {
        private readonly ProductoService _service;
        private Data.Models.Producto? _productoActual;

        public SForm(ProductoService service)
        {
            InitializeComponent();
            encabezado.Icono = GBPColmadoNet.UI.Forms.Controles.Tema.Iconos.Paquete;
            _service = service;
            BloquearCampos(false);
        }

        private async void txCodigoBarras_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrWhiteSpace(txCodigoBarras.Text))
                {
                    await BuscarProducto(txCodigoBarras.Text.Trim());
                    e.SuppressKeyPress = true;
                }
            }
        }

        private async Task BuscarProducto(string criterio)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(criterio)) return;

                var resultados = await _service.GetListWithDetails(p =>
                    p.CodigoBarras == criterio ||
                    p.Nombre.Contains(criterio));

                _productoActual = resultados.FirstOrDefault();

                if (_productoActual == null && int.TryParse(criterio, out int idBusqueda))
                {
                    _productoActual = await _service.Buscar(idBusqueda);
                }

                if (_productoActual != null)
                {
                    CargarDatosEnPantalla();
                    BloquearCampos(true);

                    numericUpDownStockIngresado.Focus();
                    numericUpDownStockIngresado.Select(0, numericUpDownStockIngresado.Text.Length);
                }
                else
                {
                    MessageBox.Show("Producto no encontrado. Verifique el código.", "Búsqueda",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LimpiarFormulario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en la búsqueda: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatosEnPantalla()
        {
            if (_productoActual == null) return;

            txNombreProducto.Text = _productoActual.Nombre;
            numericUpDownPrecioCompra.Value = _productoActual.PrecioCompra;
            numericUpDownPrecioVenta.Value = _productoActual.PrecioVenta;

            CboxCategoria.Text = _productoActual.Categoria?.Nombre ?? "Sin Categoría";
            CboxProveedor.Text = _productoActual.Proveedor?.Nombre ?? "Sin Proveedor";

            if (_productoActual.TasaItbis == 18) RbtnItbis18.Checked = true;
            else if (_productoActual.TasaItbis == 10) RbtnItbis10.Checked = true;
            else if (_productoActual.TasaItbis == 28) RbtnItebis28.Checked = true;
            else EbtnNoItebis.Checked = true;

            string abrev = Data.Models.UnidadVenta.Abreviatura(_productoActual.UnidadVenta);
            lbStock.Text = $"Stock actual ({abrev})";
            lbestockIngresar.Text = $"Cantidad a retirar ({abrev})";
            GBPColmadoNet.UI.Forms.Controles.UnidadUI.AjustarCantidad(numericUpDownStock, _productoActual.UnidadVenta);
            GBPColmadoNet.UI.Forms.Controles.UnidadUI.AjustarCantidad(numericUpDownStockIngresado, _productoActual.UnidadVenta);
            numericUpDownStock.Value = _productoActual.Stock ?? 0;
            numericUpDownStockIngresado.Value = 0;

            CalcularValores();
        }

        private void CalcularValores()
        {
            if (_productoActual == null) return;

            decimal costo = numericUpDownPrecioCompra.Value;
            decimal precioBase = numericUpDownPrecioVenta.Value;
            decimal tasa = _productoActual.TasaItbis ?? 0;

            decimal itbisCalculado = precioBase * (tasa / 100);
            decimal precioFinal = precioBase + itbisCalculado;
            decimal ganancia = precioBase - costo;

            lbInfoItbis.Text = $"ITBIS ({tasa}%): RD$ {itbisCalculado:N2}";
            lbVentaFinalItbis.Text = $"Total Cliente: RD$ {precioFinal:N2}";
            lbGanancia.Text = $"Ganancia: RD$ {ganancia:N2}";
            lbGanancia.ForeColor = ganancia <= 0 ? Color.Red : Color.DarkGreen;
        }

        private void BloquearCampos(bool productoEncontrado)
        {
            txNombreProducto.ReadOnly = true;
            numericUpDownPrecioCompra.Enabled = false;
            numericUpDownPrecioVenta.Enabled = false;
            CboxCategoria.Enabled = false;
            CboxProveedor.Enabled = false;
            numericUpDownStock.Enabled = false;

            numericUpDownStockIngresado.Enabled = productoEncontrado;
            btnGuardar.Enabled = productoEncontrado;
        }

        public void LimpiarFormulario()
        {
            _productoActual = null;
            txCodigoBarras.Clear();
            txNombreProducto.Clear();
            numericUpDownPrecioCompra.Value = 0;
            numericUpDownPrecioVenta.Value = 0;
            numericUpDownStock.Value = 0;
            numericUpDownStockIngresado.Value = 0;
            txMotivo.Clear();
            EbtnNoItebis.Checked = false;
            RbtnItbis10.Checked = false;
            RbtnItbis18.Checked = false;
            RbtnItebis28.Checked = false;

            lbInfoItbis.Text = "ITBIS del: (%): RD$ cantidad";
            lbVentaFinalItbis.Text = "Precio Final de Venta RD$ cantidad";
            lbGanancia.Text = "Ganancia RD$: Cantidad";
            lbGanancia.ForeColor = SystemColors.ControlText;

            txCodigoBarras.Focus();
            BloquearCampos(false);
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_productoActual == null || numericUpDownStockIngresado.Value <= 0)
            {
                MessageBox.Show("Debe cargar un producto e ingresar una cantidad a retirar válida mayor a 0.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txMotivo.Text))
            {
                MessageBox.Show("Escriba el motivo de la salida (queda en el historial del producto).",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txMotivo.Focus();
                return;
            }

            try
            {
                btnGuardar.Enabled = false;

                // El servicio lee el stock real (no el de esta pantalla) y deja el movimiento en el historial.
                var resultado = await _service.RegistrarSalidaAsync(_productoActual.ProductoId,
                    numericUpDownStockIngresado.Value, txMotivo.Text.Trim());

                switch (resultado)
                {
                    case ResultadoSalida.Registrada:
                        var actualizado = await _service.Buscar(_productoActual.ProductoId);
                        MessageBox.Show($"Salida registrada. Nuevo stock: {actualizado?.Stock:0.##}",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                        break;
                    case ResultadoSalida.StockInsuficiente:
                        MessageBox.Show("No puede retirar más de lo que hay en inventario (el stock pudo cambiar por una venta).",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        await BuscarProducto(_productoActual.CodigoBarras ?? _productoActual.ProductoId.ToString());
                        break;
                    case ResultadoSalida.CantidadInvalida:
                        MessageBox.Show("Este producto no se vende por peso: la cantidad debe ser entera.",
                            "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    default:
                        MessageBox.Show("El producto ya no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Error al guardar la salida: {msg}", "Error de Base de Datos");
            }
            finally
            {
                btnGuardar.Enabled = true;
            }
        }

        private void btnLimpiarFormulario_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }
    }
}
