using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.UI.Forms.Inventario.ESForm
{
    public partial class ModificarInventarioForm : GBPColmadoNet.UI.Forms.Controles.FormularioBase
    {
        private readonly ProductoService _productoService;
        private readonly CategoriaService _categoriaService;
        private readonly ProveedorService _proveedorService;
        private Producto _producto;
        private List<Producto> _sueltos = new();
        private ErrorProvider errorProviderES;

        public ModificarInventarioForm(ProductoService productoService,
            CategoriaService categoriaService,
            ProveedorService proveedorService,
            Producto producto)
        {
            InitializeComponent();
            encabezado.Icono = GBPColmadoNet.UI.Forms.Controles.Tema.Iconos.Paquete;
            _productoService = productoService;
            _categoriaService = categoriaService;
            _proveedorService = proveedorService;
            _producto = producto;
            errorProviderES = new ErrorProvider();

            numericUpDownPrecioCompra.ValueChanged += (s, e) => CalcularValores();
            numericUpDownPrecioVenta.ValueChanged += (s, e) => CalcularValores();
            RbtnItbis18.CheckedChanged += (s, e) => { if (RbtnItbis18.Checked) CalcularValores(); };
            RbtnItbis10.CheckedChanged += (s, e) => { if (RbtnItbis10.Checked) CalcularValores(); };
            RbtnItebis28.CheckedChanged += (s, e) => { if (RbtnItebis28.Checked) CalcularValores(); };

            GBPColmadoNet.UI.Forms.Controles.UnidadUI.ConfigurarSelector(cmbUnidad, numUnidadesPaquete, lbUnidadesPaquete, AlCambiarUnidad);
            numUnidadesPaquete.ValueChanged += (s, e) => AlCambiarUnidad(UnidadElegida);

            btnGuardar.Click += btnGuardar_Click;
            btnLimpiarFormulario.Click += btnLimpiarFormulario_Click;
            txCodigoBarras.KeyDown += txCodigoBarras_KeyDown;

            // Almacén recibe a ciegas: no ve ni cambia la cantidad por recibir.
            if (!SessionManager.EsAdmin)
            {
                lbPorRecibir.Visible = false;
                numericPorRecibir.Visible = false;
            }

            this.Load += async (s, e) => await CargarCombosYDatos();
        }

        /// <summary>Los precios y las cantidades se expresan en la unidad en que se vende el producto.</summary>
        private void AlCambiarUnidad(string unidad)
        {
            string por = GBPColmadoNet.UI.Forms.Controles.UnidadUI.Por(unidad, (int)numUnidadesPaquete.Value);
            lbPrecioCompra.Text = $"Precio de compra (RD$ {por})";
            lbPrecioVenta.Text = $"Precio de venta (RD$ {por})";
            string abrev = UnidadVenta.Abreviatura(unidad);
            lbStock.Text = $"Stock actual ({abrev})";
            lbPorRecibir.Text = $"Cantidad por recibir ({abrev})";
            GBPColmadoNet.UI.Forms.Controles.UnidadUI.AjustarCantidad(numericUpDownStock, unidad);
            GBPColmadoNet.UI.Forms.Controles.UnidadUI.AjustarCantidad(numericPorRecibir, unidad);
            GBPColmadoNet.UI.Forms.Controles.UnidadUI.AjustarPaqueteYMinimo(unidad, cmbProductoSuelto, lbProductoSuelto, numStockMinimo, lbStockMinimo);
        }

        private string UnidadElegida => cmbUnidad.SelectedItem as string ?? UnidadVenta.Unidad;
        private int? UnidadesPorPaqueteElegidas => UnidadElegida == UnidadVenta.Paquete ? (int)numUnidadesPaquete.Value : null;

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

                var resultados = await _productoService.GetList(p =>
                    p.CodigoBarras == criterio ||
                    p.Nombre.Contains(criterio));

                var prodEncontrado = resultados.FirstOrDefault();

                if (prodEncontrado == null && int.TryParse(criterio, out int idBusqueda))
                {
                    prodEncontrado = await _productoService.Buscar(idBusqueda);
                }

                if (prodEncontrado != null)
                {
                    _producto = prodEncontrado;
                    CargarDatosProducto();
                    txNombreProducto.Focus();
                }
                else
                {
                    MessageBox.Show("Producto no encontrado. Verifique el código.", "Búsqueda",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en la búsqueda: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CargarCombosYDatos()
        {
            try
            {
                var categorias = await _categoriaService.GetList(c => true);
                var proveedores = await _proveedorService.GetList(p => true);

                CboxCategoria.DataSource = categorias;
                CboxCategoria.DisplayMember = "Nombre";
                CboxCategoria.ValueMember = "CategoriaId";

                CboxProveedor.DataSource = proveedores;
                CboxProveedor.DisplayMember = "Nombre";
                CboxProveedor.ValueMember = "ProveedorId";

                _sueltos = await _productoService.GetList(p => p.Activo != false);

                if (_producto != null)
                {
                    CargarDatosProducto();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar catálogos: {ex.Message}");
            }
        }

        private void CargarDatosProducto()
        {
            if (_producto == null) return;

            txCodigoBarras.Text = _producto.CodigoBarras;
            txNombreProducto.Text = _producto.Nombre;
            numericUpDownPrecioCompra.Value = _producto.PrecioCompra;
            numericUpDownPrecioVenta.Value = _producto.PrecioVenta;
            cmbUnidad.SelectedItem = UnidadVenta.Todas.Contains(_producto.UnidadVenta) ? _producto.UnidadVenta : UnidadVenta.Unidad;
            numUnidadesPaquete.Value = _producto.UnidadesPorPaquete ?? 0;
            AlCambiarUnidad(UnidadElegida);
            GBPColmadoNet.UI.Forms.Controles.UnidadUI.CargarSueltos(cmbProductoSuelto, _sueltos, _producto.ProductoId,
                _producto.UnidadVenta == UnidadVenta.Paquete ? _producto.ProductoSueltoId : null);
            numStockMinimo.Value = Math.Min(numStockMinimo.Maximum, _producto.StockMinimoEfectivo);
            numericUpDownStock.Value = _producto.Stock ?? 0;
            numericPorRecibir.Value = _producto.CantidadPorRecibir;

            if (_producto.TasaItbis == 18) RbtnItbis18.Checked = true;
            else if (_producto.TasaItbis == 10) RbtnItbis10.Checked = true;
            else if (_producto.TasaItbis == 28) RbtnItebis28.Checked = true;
            else EbtnNoItebis.Checked = true;

            if (_producto.CategoriaId.HasValue)
                CboxCategoria.SelectedValue = _producto.CategoriaId.Value;

            if (_producto.ProveedorId.HasValue)
                CboxProveedor.SelectedValue = _producto.ProveedorId.Value;

            chkActivo.Checked = _producto.Activo ?? true;

            CalcularValores();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            // Cambiar la unidad no convierte el stock: 24 unidades pasarían a ser 24 libras.
            if (UnidadElegida != _producto.UnidadVenta && (_producto.Stock ?? 0) > 0 &&
                MessageBox.Show($"Este producto tiene {_producto.Stock:N2} en stock contados {GBPColmadoNet.UI.Forms.Controles.UnidadUI.Por(_producto.UnidadVenta, _producto.UnidadesPorPaquete)}.\n\n" +
                                $"Si lo cambia a \"{UnidadElegida}\", ese mismo número pasará a contarse {GBPColmadoNet.UI.Forms.Controles.UnidadUI.Por(UnidadElegida, UnidadesPorPaqueteElegidas)}. " +
                                "Revise el stock con una salida o entrada después.\n\n¿Cambiar la unidad?",
                    "Cambio de unidad", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                btnGuardar.Enabled = false;

                int? categoriaId = (int?)CboxCategoria.SelectedValue;
                if (categoriaId == null && !string.IsNullOrWhiteSpace(CboxCategoria.Text))
                {
                    var nuevaCat = new Categoria { Nombre = CboxCategoria.Text.Trim() };
                    await _categoriaService.Guardar(nuevaCat);
                    categoriaId = nuevaCat.CategoriaId;
                }

                int? proveedorId = (int?)CboxProveedor.SelectedValue;
                if (proveedorId == null && !string.IsNullOrWhiteSpace(CboxProveedor.Text))
                {
                    var nuevoProv = new Proveedore { Nombre = CboxProveedor.Text.Trim() };
                    await _proveedorService.Guardar(nuevoProv);
                    proveedorId = nuevoProv.ProveedorId;
                }

                decimal tasa = RbtnItbis18.Checked ? 18 : (RbtnItbis10.Checked ? 10 : (RbtnItebis28.Checked ? 28 : 0));

                _producto.CodigoBarras = txCodigoBarras.Text.Trim();
                _producto.Nombre = txNombreProducto.Text.Trim();
                _producto.PrecioCompra = numericUpDownPrecioCompra.Value;
                _producto.PrecioVenta = numericUpDownPrecioVenta.Value;
                _producto.TasaItbis = tasa;
                _producto.CategoriaId = categoriaId;
                _producto.ProveedorId = proveedorId;
                _producto.Activo = chkActivo.Checked;
                _producto.UnidadVenta = UnidadElegida;
                _producto.UnidadesPorPaquete = UnidadesPorPaqueteElegidas;
                _producto.ProductoSueltoId = UnidadElegida == UnidadVenta.Paquete ? GBPColmadoNet.UI.Forms.Controles.UnidadUI.SueltoElegido(cmbProductoSuelto) : null;
                _producto.StockMinimo = numStockMinimo.Value;

                // El stock no se edita aquí: solo cambia con entradas, salidas, ventas y devoluciones.
                await _productoService.ModificarDatosAsync(_producto,
                    SessionManager.EsAdmin ? numericPorRecibir.Value : null);

                MessageBox.Show("Producto actualizado correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                var realMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                if (realMsg.Contains("UNIQUE KEY") || realMsg.Contains("Cannot insert duplicate key"))
                {
                    MessageBox.Show("El Código de Barras ingresado ya pertenece a otro producto en el sistema. \n\nPor favor, asigne un código de barras único.", "Código Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show($"Error de Base de Datos: {realMsg}", "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                btnGuardar.Enabled = true;
            }
        }

        private void CalcularValores()
        {
            decimal costo = numericUpDownPrecioCompra.Value;
            decimal precioBase = numericUpDownPrecioVenta.Value;
            decimal tasa = 0;

            if (RbtnItbis18.Checked) tasa = 18;
            else if (RbtnItbis10.Checked) tasa = 10;
            else if (RbtnItebis28.Checked) tasa = 28;

            decimal itbisCalculado = precioBase * (tasa / 100);
            decimal precioFinal = precioBase + itbisCalculado;
            decimal ganancia = precioBase - costo;

            lbInfoItbis.Text = $"ITBIS ({tasa}%): RD$ {itbisCalculado:N2}";
            lbVentaFinalItbis.Text = $"Total Cliente: RD$ {precioFinal:N2}";
            lbGanancia.Text = $"Ganancia: RD$ {ganancia:N2}";

            lbGanancia.ForeColor = ganancia <= 0 ? Color.Red : Color.DarkGreen;
        }

        private bool ValidateForm()
        {
            errorProviderES.Clear();
            bool valid = true;

            if (GBPColmadoNet.UI.Services.ProductoService.ErrorUnidad(UnidadElegida, UnidadesPorPaqueteElegidas) is { } errorUnidad)
            {
                errorProviderES.SetError(UnidadElegida == UnidadVenta.Paquete ? numUnidadesPaquete : cmbUnidad, errorUnidad);
                valid = false;
            }

            if (UnidadElegida == UnidadVenta.Paquete && !string.IsNullOrWhiteSpace(cmbProductoSuelto.Text) &&
                GBPColmadoNet.UI.Forms.Controles.UnidadUI.SueltoElegido(cmbProductoSuelto) == null)
            {
                errorProviderES.SetError(cmbProductoSuelto, "Elija el producto suelto de la lista (o déjelo vacío).");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(txCodigoBarras.Text))
            {
                errorProviderES.SetError(txCodigoBarras, "El codigo de barras es obligatorio.");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(txNombreProducto.Text))
            {
                errorProviderES.SetError(txNombreProducto, "El nombre del producto es obligatorio.");
                valid = false;
            }

            if (numericUpDownPrecioCompra.Value < 0)
            {
                errorProviderES.SetError(numericUpDownPrecioCompra, "El precio de compra es obligatorio u mayor a 0.");
                valid = false;
            }

            if (numericUpDownPrecioVenta.Value < 0)
            {
                errorProviderES.SetError(numericUpDownPrecioVenta, "El  precio de venta es obligatorio y mayor a 0.");
                valid = false;
            }

            if (numericUpDownPrecioVenta.Value < numericUpDownPrecioCompra.Value)
            {
                errorProviderES.SetError(numericUpDownPrecioVenta, $"Alerta! El precio de venta no debe ser menor al de compra");
                valid = false;
            }

            if (CboxCategoria.SelectedValue == null && string.IsNullOrWhiteSpace(CboxCategoria.Text))
            {
                errorProviderES.SetError(CboxCategoria, "Debe seleccionar una categoría.");
                valid = false;
            }

            if (CboxProveedor.SelectedValue == null && string.IsNullOrWhiteSpace(CboxProveedor.Text))
            {
                errorProviderES.SetError(CboxProveedor, "Debe seleccionar un proveedor.");
                valid = false;
            }

            return valid;
        }

        private void btnLimpiarFormulario_Click(object sender, EventArgs e)
        {
            txCodigoBarras.Clear();
            txNombreProducto.Clear();
            numericUpDownPrecioCompra.Value = 0;
            numericUpDownPrecioVenta.Value = 0;
            numericUpDownStock.Value = 0;
            EbtnNoItebis.Checked = false;
            RbtnItbis10.Checked = false;
            RbtnItbis18.Checked = false;
            RbtnItebis28.Checked = false;
            CboxCategoria.SelectedIndex = -1;
            CboxProveedor.SelectedIndex = -1;
            CboxCategoria.Text = string.Empty;
            CboxProveedor.Text = string.Empty;
            txCodigoBarras.Focus();
        }
    }
}
