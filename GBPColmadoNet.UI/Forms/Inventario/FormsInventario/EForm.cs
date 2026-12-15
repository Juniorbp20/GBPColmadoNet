using GBPColmadoNet.Data.Context;
using GBPColmadoNet.UI.Services;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.UI.Forms.Inventario.ESForm
{
    public partial class EForm : GBPColmadoNet.UI.Forms.Controles.FormularioBase
    {
        private readonly ProductoService _service;
        private Data.Models.Producto? _productoActual;

        /// <summary>Código que se busca al abrir (desde "Por recibir").</summary>
        [System.ComponentModel.Browsable(false), System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string? CodigoInicial { get; set; }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (string.IsNullOrWhiteSpace(CodigoInicial)) return;
            txCodigoBarras.Text = CodigoInicial;
            await BuscarProducto(CodigoInicial);
        }

        public EForm(ProductoService service)
        {
            InitializeComponent();
            encabezado.Icono = GBPColmadoNet.UI.Forms.Controles.Tema.Iconos.Paquete;
            _service = service;
            BloquearCampos(false);

            numericUpDownPrecioCompra.ValueChanged += (_, _) => CalcularValores();
            numericUpDownPrecioVenta.ValueChanged += (_, _) => CalcularValores();
            foreach (var rb in new[] { EbtnNoItebis, RbtnItbis10, RbtnItbis18, RbtnItebis28 })
                rb.CheckedChanged += (_, _) => CalcularValores();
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

                if (_productoActual != null && _productoActual.CantidadPorRecibir > 0 &&
                    _productoActual.ConteosFallidos >= ProductoService.MaxConteosFallidos)
                {
                    // Se acabaron los intentos: solo el administrador puede desbloquear.
                    CargarDatosEnPantalla();
                    BloquearCampos(false);
                    MessageBox.Show($"La entrada de \"{_productoActual.Nombre}\" está bloqueada por conteos que no coincidieron.\n\n" +
                        "Avise al administrador para que la desbloquee en Inventario > Por recibir.",
                        "Entrada bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    _productoActual = null;
                    RestablecerValores(); // no se puede registrar: no dejar cifras a la vista
                    txCodigoBarras.Focus();
                    txCodigoBarras.SelectAll();
                    return;
                }

                if (_productoActual != null && _productoActual.CantidadPorRecibir <= 0)
                {
                    // Sin cantidad por recibir no hay entrada: la define el administrador en el producto.
                    CargarDatosEnPantalla();
                    BloquearCampos(false);
                    MessageBox.Show($"\"{_productoActual.Nombre}\" no tiene mercancía por recibir.\n\n" +
                        "El administrador debe definir la cantidad esperada en el producto antes de registrar la entrada.",
                        "Sin mercancía por recibir", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _productoActual = null;
                    RestablecerValores(); // no se puede registrar: no dejar cifras a la vista
                    txCodigoBarras.Focus();
                    txCodigoBarras.SelectAll();
                }
                else if (_productoActual != null)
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
            lbestockIngresar.Text = $"Cantidad contada ({abrev})";
            GBPColmadoNet.UI.Forms.Controles.UnidadUI.AjustarCantidad(numericUpDownStock, _productoActual.UnidadVenta);
            GBPColmadoNet.UI.Forms.Controles.UnidadUI.AjustarCantidad(numericUpDownStockIngresado, _productoActual.UnidadVenta);
            numericUpDownStock.Value = _productoActual.Stock ?? 0;

            numericUpDownStockIngresado.Value = 0;

            CalcularValores();
        }

        private decimal ObtenerTasaSeleccionada()
        {
            if (RbtnItbis18.Checked) return 18;
            if (RbtnItbis10.Checked) return 10;
            if (RbtnItebis28.Checked) return 28;
            return 0;
        }

        private void CalcularValores()
        {
            if (_productoActual == null) return;

            decimal costo = numericUpDownPrecioCompra.Value;
            decimal precioBase = numericUpDownPrecioVenta.Value;
            decimal tasa = ObtenerTasaSeleccionada();

            var d = CalculoPrecio.Calcular(costo, precioBase, tasa);

            lbInfoItbis.Text = $"ITBIS ({tasa}%): RD$ {d.Itbis:N2}";
            lbVentaFinalItbis.Text = $"Precio final: RD$ {d.PrecioFinal:N2}";
            lbGanancia.Text = $"Ganancia: RD$ {d.Ganancia:N2}";
            lbGanancia.ForeColor = d.Ganancia <= 0 ? Color.Red : Color.DarkGreen;
        }

        private void RestablecerValores()
        {
            lbInfoItbis.Text = "ITBIS: RD$ 0.00";
            lbVentaFinalItbis.Text = "Precio final: RD$ 0.00";
            lbGanancia.Text = "Ganancia: RD$ 0.00";
            lbGanancia.ForeColor = Color.DimGray;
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
            EbtnNoItebis.Checked = false;
            RbtnItbis10.Checked = false;
            RbtnItbis18.Checked = false;
            RbtnItebis28.Checked = false;
            RestablecerValores();
            txCodigoBarras.Focus();
            BloquearCampos(false);
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_productoActual == null || numericUpDownStockIngresado.Value <= 0)
            {
                MessageBox.Show("Debe cargar un producto e ingresar la cantidad contada (mayor a 0).",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnGuardar.Enabled = false;

                // Conteo a ciegas: la cantidad esperada no se muestra; tiene que coincidir exactamente.
                var resultado = await _service.RegistrarEntradaAsync(_productoActual.ProductoId, numericUpDownStockIngresado.Value);
                switch (resultado)
                {
                    case ResultadoEntrada.Registrada:
                        var actualizado = await _service.Buscar(_productoActual.ProductoId);
                        MessageBox.Show($"Entrada registrada. Nuevo stock: {actualizado?.Stock:N2}",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                        return;

                    case ResultadoEntrada.CantidadNoCoincide:
                        int restantes = await _service.ConteosRestantesAsync(_productoActual.ProductoId);
                        MessageBox.Show("La cantidad contada no coincide con la mercancía esperada.\n\n" +
                            $"Cuente de nuevo con calma. No se registró nada. " +
                            (restantes == 1 ? "Le queda 1 intento." : $"Le quedan {restantes} intentos."),
                            "Cantidad incorrecta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        numericUpDownStockIngresado.Focus();
                        numericUpDownStockIngresado.Select(0, numericUpDownStockIngresado.Text.Length);
                        return;

                    case ResultadoEntrada.ConteoBloqueado:
                        MessageBox.Show($"Se agotaron los {ProductoService.MaxConteosFallidos} intentos para \"{_productoActual.Nombre}\".\n\n" +
                            "La entrada quedó bloqueada. Avise al administrador para que revise la mercancía y la desbloquee.",
                            "Entrada bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        LimpiarFormulario();
                        return;

                    case ResultadoEntrada.SinMercanciaPorRecibir:
                        MessageBox.Show("Este producto ya no tiene mercancía por recibir (otra entrada la registró o el administrador la canceló).",
                            "Sin mercancía por recibir", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormulario();
                        return;

                    default:
                        MessageBox.Show("El producto ya no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        LimpiarFormulario();
                        return;
                }
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Error al guardar la entrada: {msg}", "Error de Base de Datos");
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