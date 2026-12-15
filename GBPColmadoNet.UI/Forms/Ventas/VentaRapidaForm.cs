using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Diagnostics;namespace GBPColmadoNet.UI.Forms.Ventas
{
    public partial class VentaRapidaForm : FormularioBase
    {
        private readonly ProductoService _productoService;
        private readonly VentasService _ventasService;
        private readonly ClienteService _clienteService;
        private readonly ConfiguracionService _configuracionService;
        private BindingList<CarritoItem> _carrito;
        private List<Producto>? _productosDisponibles;

        public VentaRapidaForm(ProductoService productoService, VentasService ventasService, ClienteService clienteService, ConfiguracionService configuracionService)
        {
            InitializeComponent();
            _productoService = productoService;
            _ventasService = ventasService;
            _clienteService = clienteService;
            _configuracionService = configuracionService;

            _carrito = new BindingList<CarritoItem>();
            dgvVenta.DataSource = _carrito;

            dgvVenta.CellValueChanged += DgvVenta_CellValueChanged;
            dgvVenta.DataBindingComplete += DgvVenta_DataBindingComplete;

            encabezado.Icono = Tema.Iconos.Carrito;

            CrearFilaPeso();

            // Enter en la cantidad agrega el producto seleccionado, sin tener que ir al mouse.
            numCantidad.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                BtnAgregarVenta_Click(btnAgregarVenta, EventArgs.Empty);
            };
        }

        // Columnas del carrito que ve el cajero: (propiedad, encabezado, peso de ancho, formato numérico).
        private static readonly (string Columna, string Titulo, float Peso, string? Formato)[] ColumnasVisibles =
        {
            ("Codigo", "Código", 90, null),
            ("Nombre", "Producto", 220, null),
            ("Cantidad", "Cant.", 70, "0.###"),
            ("PrecioUnitario", "Precio", 80, "N2"),
            ("Itbis", "ITBIS", 70, "N2"),
            ("Total", "Total", 90, "N2"),
        };

        private void DgvVenta_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewColumn col in dgvVenta.Columns)
            {
                col.ReadOnly = col.Name != "Cantidad";
                col.Visible = false;
            }

            int orden = 0;
            foreach (var (columna, titulo, peso, formato) in ColumnasVisibles)
            {
                if (dgvVenta.Columns[columna] is not { } col) continue;
                col.Visible = true;
                col.DisplayIndex = orden++;
                col.HeaderText = titulo;
                col.FillWeight = peso;
                col.MinimumWidth = 64;
                if (formato != null)
                {
                    col.DefaultCellStyle.Format = formato;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }

            if (dgvVenta.Columns["Total"] is { } total)
                total.DefaultCellStyle.Font = new System.Drawing.Font(Tema.FuenteTexto, 9.5F, System.Drawing.FontStyle.Bold);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F2:
                    cmbProducto.Focus();
                    cmbProducto.SelectAll();
                    return true;
                case Keys.F12:
                    btnConfirmarVenta.PerformClick();
                    return true;
                case Keys.Delete when dgvVenta.Focused && !dgvVenta.IsCurrentCellInEditMode:
                    btnEliminarItem.PerformClick();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private async void DgvVenta_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvVenta.Columns[e.ColumnIndex].Name == "Cantidad")
            {
                var item = _carrito[e.RowIndex];
                
                var prod = await _productoService.Buscar(item.ProductoId);
                if (prod != null && prod.Stock < item.Cantidad)
                {
                    MessageBox.Show($"Stock insuficiente. Stock disponible: {prod.Stock}", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    item.Cantidad = prod.Stock ?? 0;
                    _carrito.ResetBindings();
                }
                else if (item.Cantidad <= 0)
                {
                    item.Cantidad = 1;
                    _carrito.ResetBindings();
                }
                else if (prod != null && !UnidadVenta.CantidadValida(prod.UnidadVenta, item.Cantidad))
                {
                    // Paquetes y unidades no se venden en pedazos.
                    item.Cantidad = Math.Max(1, decimal.Round(item.Cantidad));
                    _carrito.ResetBindings();
                }
                
                CalcularTotales();
            }
        }

        private async void VentaRapidaForm_Load(object sender, EventArgs e)
        {
            await CargarDatosIniciales();
        }

        private void BtnCancelarVenta_Click(object sender, EventArgs e)
        {
            LimpiarVenta();
        }

        private void TxtDescuento_TextChanged(object sender, EventArgs e)
        {
            CalcularTotales();
        }

        private void TxtDineroRecibido_TextChanged(object sender, EventArgs e)
        {
            CalcularCambio();
        }

        private async Task CargarDatosIniciales()
        {
            try
            {
                // Cargar Clientes
                var clientes = await _clienteService.GetList(c => true);
                var listaClientes = new List<Cliente> { new Cliente { ClienteId = 0, Nombre = "Consumidor Final" } };
                listaClientes.AddRange(clientes);

                cmbCliente.DataSource = listaClientes;
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "ClienteId";
                cmbCliente.SelectedIndex = 0;
                
                // Configurar Tipo de Pago por defecto
                if (cmbTipoPago.Items.Count > 0)
                {
                    cmbTipoPago.SelectedIndex = 0;
                }

                // Cargar Productos
                _productosDisponibles = await _productoService.GetList(p => p.Activo == true);
                cmbProducto.DataSource = _productosDisponibles;
                cmbProducto.DisplayMember = "Nombre";
                cmbProducto.ValueMember = "ProductoId";
                cmbProducto.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}");
            }
        }

        private void CmbCliente_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue is int cId && cId > 0)
            {
                lblTipoPago.Visible = true;
                cmbTipoPago.Visible = true;
            }
            else
            {
                lblTipoPago.Visible = false;
                cmbTipoPago.Visible = false;
                if (cmbTipoPago.Items.Count > 0)
                    cmbTipoPago.SelectedIndex = 0; // Por defecto Efectivo
            }
        }

        private void CmbTipoPago_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbTipoPago.SelectedItem != null && cmbTipoPago.SelectedItem.ToString() == "Crédito")
            {
                txtDineroRecibido.Text = "0.00";
                txtDineroRecibido.Enabled = false;
            }
            else
            {
                txtDineroRecibido.Enabled = true;
                txtDineroRecibido.Text = string.Empty;
            }
        }

        private void CmbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            MostrarInfoProductoSeleccionado();
        }

        private void CmbProducto_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (_productosDisponibles == null)
                    return;

                string text = cmbProducto.Text.Trim();
                if (text.Length == 0)
                    return;

                // Código de barras exacto (lector): se agrega directo al carrito.
                var porCodigo = _productosDisponibles.FirstOrDefault(p => p.CodigoBarras == text);
                if (porCodigo != null)
                {
                    cmbProducto.SelectedValue = porCodigo.ProductoId;
                    MostrarInfoProductoSeleccionado();
                    e.SuppressKeyPress = true;
                    BtnAgregarVenta_Click(btnAgregarVenta, EventArgs.Empty);
                    return;
                }

                // Por nombre solo se selecciona, para que el cajero confirme cantidad y producto.
                var prod = _productosDisponibles.FirstOrDefault(p => p.Nombre.Contains(text, StringComparison.CurrentCultureIgnoreCase));
                if (prod != null)
                {
                    cmbProducto.SelectedValue = prod.ProductoId;
                    MostrarInfoProductoSeleccionado();
                    e.SuppressKeyPress = true;
                    numCantidad.Focus();
                    numCantidad.Select(0, numCantidad.Text.Length);
                }
            }
        }

        private void MostrarInfoProductoSeleccionado()
        {
            if (cmbProducto.SelectedItem is Producto prod)
            {
                lblStockDisp.Text = $"{prod.Stock ?? 0:0.##} {prod.UnidadAbreviada}";
                lblPrecioU.Text = $"{prod.PrecioVenta:C2} / {prod.UnidadAbreviada}";
                GBPColmadoNet.UI.Forms.Controles.UnidadUI.AjustarCantidad(numCantidad, prod.UnidadVenta);
                // Al vender por peso se aceptan milésimas (para cobrar justo un monto).
                if (UnidadVenta.EsPorPeso(prod.UnidadVenta)) numCantidad.DecimalPlaces = VentaPorPeso.DecimalesVenta;
            }
            else
            {
                lblStockDisp.Text = "-";
                lblPrecioU.Text = "-";
            }
            MostrarFilaPeso();
        }

        /// <summary>
        /// Ofrece abrir paquetes del producto suelto que falta. Devuelve true si se abrieron
        /// (y actualiza el stock en la lista de la venta); false si no hay paquete o el cajero no quiso.
        /// </summary>
        private async Task<bool> OfrecerAbrirPaqueteAsync(Producto suelto, decimal falta)
        {
            var paquete = await _productoService.PaqueteParaAsync(suelto.ProductoId);
            if (paquete == null || (paquete.UnidadesPorPaquete ?? 0) < 1)
            {
                MessageBox.Show($"Stock insuficiente de \"{suelto.Nombre}\". Disponible: {suelto.Stock ?? 0:0.##}.",
                    "Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int paquetes = (int)Math.Ceiling(falta / paquete.UnidadesPorPaquete!.Value);
            var respuesta = MessageBox.Show(
                $"No alcanzan las unidades sueltas de \"{suelto.Nombre}\" (faltan {falta:0.##}).\n\n" +
                $"Hay {paquete.Stock:0.##} de \"{paquete.Nombre}\" ({paquete.UnidadesPorPaquete} c/u). ¿Abrir paquetes para venderlos sueltos?",
                "Abrir paquete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return false;

            var form = Program.ServiceProvider.GetRequiredService<GBPColmadoNet.UI.Forms.Inventario.ESForm.AbrirPaqueteForm>();
            form.PaqueteId = paquete.ProductoId;
            form.PaquetesSugeridos = paquetes;
            if (form.ShowDialog(this) != DialogResult.OK) return false;

            // Refresca el stock de los dos productos en la lista que usa la venta.
            foreach (int id in new[] { suelto.ProductoId, paquete.ProductoId })
            {
                var fresco = await _productoService.Buscar(id);
                if (fresco == null) continue;
                var enLista = _productosDisponibles?.FirstOrDefault(p => p.ProductoId == id);
                if (enLista != null) enLista.Stock = fresco.Stock;
                if (id == suelto.ProductoId) suelto.Stock = fresco.Stock;
            }
            return true;
        }

        private async void BtnAgregarVenta_Click(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedItem is not Producto prod)
            {
                MessageBox.Show("Seleccione un producto válido.");
                return;
            }

            decimal cantidadSolicitada = numCantidad.Value;
            if (!UnidadVenta.CantidadValida(prod.UnidadVenta, cantidadSolicitada))
            {
                MessageBox.Show($"\"{prod.Nombre}\" se vende {GBPColmadoNet.UI.Forms.Controles.UnidadUI.Por(prod.UnidadVenta, prod.UnidadesPorPaquete)}: la cantidad debe ser entera.",
                    "Cantidad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var itemEnCarrito = _carrito.FirstOrDefault(c => c.ProductoId == prod.ProductoId);
            decimal cantActualEnCarrito = itemEnCarrito != null ? itemEnCarrito.Cantidad : 0;

            decimal stockDisp = prod.Stock ?? 0;

            if (stockDisp < (cantActualEnCarrito + cantidadSolicitada))
            {
                // Si hay un paquete que se abre en este producto, se ofrece abrirlo antes de rechazar.
                decimal falta = cantActualEnCarrito + cantidadSolicitada - stockDisp;
                if (!await OfrecerAbrirPaqueteAsync(prod, falta)) return;
                stockDisp = prod.Stock ?? 0;
                if (stockDisp < (cantActualEnCarrito + cantidadSolicitada))
                {
                    MessageBox.Show($"Stock insuficiente. Disp: {stockDisp:0.##}, En carrito: {cantActualEnCarrito:0.##}");
                    return;
                }
            }

            if (itemEnCarrito != null)
            {
                itemEnCarrito.Cantidad += cantidadSolicitada;
                _carrito.ResetBindings();
            }
            else
            {
                _carrito.Add(new CarritoItem
                {
                    ProductoId = prod.ProductoId,
                    Codigo = prod.CodigoBarras ?? string.Empty,
                    // La unidad va en el nombre para que el cajero vea si es paquete o libra.
                    Nombre = prod.UnidadVenta == UnidadVenta.Unidad ? prod.Nombre : $"{prod.Nombre} ({(UnidadVenta.EsPorPeso(prod.UnidadVenta) ? prod.UnidadAbreviada : prod.UnidadTexto.ToLower())})",
                    Cantidad = cantidadSolicitada,
                    PrecioUnitario = prod.PrecioVenta,
                    TasaItbis = prod.TasaItbis ?? 0
                });
            }

            // Resetear inputs top
            cmbProducto.SelectedIndex = -1;
            cmbProducto.Text = "";
            GBPColmadoNet.UI.Forms.Controles.UnidadUI.AjustarCantidad(numCantidad, UnidadVenta.Unidad);
            numCantidad.Value = 1;
            lblStockDisp.Text = "-";
            lblPrecioU.Text = "-";
            MostrarFilaPeso();
            cmbProducto.Focus();

            CalcularTotales();
        }

        private void BtnEliminarItem_Click(object sender, EventArgs e)
        {
            if (dgvVenta.CurrentRow?.DataBoundItem is CarritoItem item)
            {
                if (item.Cantidad > 1)
                {
                    using var prompt = new Form()
                    {
                        Width = 350,
                        Height = 150,
                        FormBorderStyle = FormBorderStyle.FixedDialog,
                        Text = "Eliminar Cantidad",
                        StartPosition = FormStartPosition.CenterParent,
                        MaximizeBox = false,
                        MinimizeBox = false
                    };
                    Label textLabel = new Label() { Left = 20, Top = 20, Width = 300, Text = $"¿Cuántas unidades de '{item.Nombre}' desea eliminar?" };
                    NumericUpDown inputBox = new NumericUpDown() { Left = 20, Top = 50, Width = 100, Minimum = 1, Maximum = item.Cantidad, Value = 1 };
                    Button confirmation = new Button() { Text = "Aceptar", Left = 140, Width = 80, Top = 48, DialogResult = DialogResult.OK };
                    Button cancel = new Button() { Text = "Cancelar", Left = 230, Width = 80, Top = 48, DialogResult = DialogResult.Cancel };
                    
                    prompt.Controls.Add(textLabel);
                    prompt.Controls.Add(inputBox);
                    prompt.Controls.Add(confirmation);
                    prompt.Controls.Add(cancel);
                    prompt.AcceptButton = confirmation;

                    if (prompt.ShowDialog() == DialogResult.OK)
                    {
                        if (inputBox.Value == item.Cantidad)
                        {
                            _carrito.Remove(item);
                        }
                        else
                        {
                            item.Cantidad -= inputBox.Value;
                            _carrito.ResetBindings();
                        }
                        CalcularTotales();
                    }
                }
                else
                {
                    var result = MessageBox.Show($"¿Estás seguro de que deseas eliminar el producto '{item.Nombre}' de la venta actual?", 
                                                 "Confirmar Eliminación", 
                                                 MessageBoxButtons.YesNo, 
                                                 MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        _carrito.Remove(item);
                        CalcularTotales();
                    }
                }
            }
        }

        private void CalcularTotales()
        {
            decimal subtotal = _carrito.Sum(c => c.Subtotal);
            decimal itbis = _carrito.Sum(c => c.Itbis);

            decimal descuento = 0;
            decimal.TryParse(txtDescuento.Text, out descuento);

            decimal totalVenta = subtotal + itbis;
            decimal totalPagar = totalVenta - descuento;

            if (totalPagar < 0) totalPagar = 0;

            lblSubtotal.Text = totalVenta.ToString("N2");
            lblItbisTotal.Text = itbis.ToString("N2");
            lblMontoDesc.Text = descuento.ToString("N2");
            lblTotalPagar.Text = totalPagar.ToString("N2");

            CalcularCambio(totalPagar);
        }

        private void CalcularCambio()
        {
            decimal.TryParse(lblTotalPagar.Text, out decimal totalPagar);
            CalcularCambio(totalPagar);
        }

        private void CalcularCambio(decimal totalPagar)
        {
            decimal.TryParse(txtDineroRecibido.Text, out decimal recibido);
            decimal cambio = recibido - totalPagar;

            if (cambio < 0 && recibido > 0)
            {
                // aqui se deside si el color es rojo o verde en base del monto

                lblCambio.ForeColor = Tema.Rojo;
                lblCambio.Text = $"Faltan: RD$ {Math.Abs(cambio):N2}";
            }
            else
            {
                lblCambio.ForeColor = Tema.Verde;
                lblCambio.Text = $"RD$ {Math.Max(0, cambio):N2}";
            }
        }

        private void LimpiarVenta()
        {
            _carrito.Clear();
            txtDescuento.Text = "0";
            txtDineroRecibido.Clear();
            cmbCliente.SelectedIndex = 0;
            cmbProducto.SelectedIndex = -1;
            cmbProducto.Text = "";
            CalcularTotales();
        }

        private async void BtnConfirmarVenta_Click(object sender, EventArgs e)
        {
            if (!_carrito.Any())
            {
                MessageBox.Show("La venta no tiene productos.");
                return;
            }

            decimal.TryParse(lblTotalPagar.Text, out decimal totalPagar);
            decimal.TryParse(txtDineroRecibido.Text, out decimal recibido);

            int? clienteId = null;
            if (cmbCliente.SelectedValue is int cId && cId > 0)
            {
                clienteId = cId;
            }

            string tipoPago = cmbTipoPago.Visible && cmbTipoPago.SelectedItem != null 
                ? cmbTipoPago.SelectedItem.ToString() ?? TiposPago.Efectivo
                : TiposPago.Efectivo;

            // Validar pago completo si es en efectivo (el servicio vuelve a validar al guardar)
            if (tipoPago == TiposPago.Efectivo && recibido < totalPagar)
            {
                MessageBox.Show("Pago insuficiente. El dinero recibido no cubre el total de la venta en efectivo.");
                return;
            }

            decimal itbisTotal = _carrito.Sum(c => c.Itbis);
            decimal cambio = 0;
            string mensajeConfirmacion;

            if (tipoPago == TiposPago.Credito)
            {
                mensajeConfirmacion = $"Total a Pagar (Crédito): RD$ {totalPagar:N2}\n" +
                                      $"ITBIS Incluido: RD$ {itbisTotal:N2}\n\n" +
                                      "¿Confirmar y guardar la venta a crédito?";
            }
            else
            {
                cambio = recibido - totalPagar;
                mensajeConfirmacion = $"Total a Pagar: RD$ {totalPagar:N2}\n" +
                                      $"ITBIS Incluido: RD$ {itbisTotal:N2}\n" +
                                      $"Dinero Recibido: RD$ {recibido:N2}\n" +
                                      $"Cambio a Devolver: RD$ {(cambio > 0 ? cambio : 0):N2}\n\n" +
                                      "¿Confirmar y guardar la venta?";
            }

            var confirmacion = MessageBox.Show(mensajeConfirmacion, "Confirmar Venta Final", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
            {
                return;
            }

            try
            {
                btnConfirmarVenta.Enabled = false;

                decimal.TryParse(txtDescuento.Text, out decimal descuento);

                var solicitud = new SolicitudVenta
                {
                    UsuarioId = SessionManager.CurrentUser?.UsuarioId,
                    ClienteId = clienteId,
                    TipoPago = tipoPago,
                    Descuento = descuento,
                    MontoRecibido = tipoPago == TiposPago.Credito ? 0 : recibido,
                    Lineas = _carrito
                        .Select(c => new LineaVenta(c.ProductoId, c.Cantidad, c.PrecioUnitario, c.TasaItbis))
                        .ToList()
                };

                var resultado = await _ventasService.ProcesarVentaAsync(solicitud);

                if (resultado.Exito && resultado.Venta != null)
                {
                    MessageBox.Show("Venta guardada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarVenta();
                    await ImprimirFactura(resultado.Venta.VentaId);
                }
                else
                {
                    MessageBox.Show(resultado.Error ?? "Error al guardar la venta.", "No se pudo guardar la venta",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                var realMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Error al procesar la venta: {realMsg}");
            }
            finally
            {
                btnConfirmarVenta.Enabled = true;
            }
        }

        private async Task ImprimirFactura(int ventaId)
        {
            try
            {
                QuestPDF.Settings.License = LicenseType.Community;

                var config = await _configuracionService.ObtenerConfiguracionAsync();
                var ventas = await _ventasService.GetListWithDetails(v => v.VentaId == ventaId);
                var venta = ventas.FirstOrDefault();

                if (venta == null) return;

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.ContinuousSize(75, Unit.Millimetre);
                        page.Margin(4, Unit.Millimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Arial));

                        page.Content().Column(col =>
                        {
                            // Encabezado
                            col.Item().AlignCenter().Text(config?.NombreComercial ?? "Mi Negocio").Bold().FontSize(12);
                            if (!string.IsNullOrEmpty(config?.Direccion))
                                col.Item().AlignCenter().Text(config.Direccion);
                            if (!string.IsNullOrEmpty(config?.Telefono))
                                col.Item().AlignCenter().Text($"Tel: {config.Telefono}");
                            if (!string.IsNullOrEmpty(config?.Rnc))
                                col.Item().AlignCenter().Text($"RNC: {config.Rnc}");
                            
                            col.Item().PaddingVertical(2).LineHorizontal(1).LineColor(Colors.Grey.Medium);

                            // Info Factura
                            col.Item().Text($"Factura #: {venta.VentaId}");
                            col.Item().Text($"Fecha: {venta.Fecha:yyyy-MM-dd HH:mm:ss}");
                            col.Item().Text($"Cliente: {(venta.Cliente != null ? venta.Cliente.Nombre : "Consumidor Final")}");

                            col.Item().PaddingVertical(2).LineHorizontal(1).LineColor(Colors.Grey.Medium);

                            // Productos Header
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(3); // Producto
                                    columns.RelativeColumn(1); // Cant
                                    columns.RelativeColumn(2); //itbis
                                    columns.RelativeColumn(2); // Total
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Text("Producto").Bold();
                                    header.Cell().AlignCenter().Text("Cant.").Bold();
                                    header.Cell().AlignCenter().Text("ITBIS").Bold();
                                    header.Cell().AlignRight().Text("Total").Bold();
                                });

                                foreach (var item in venta.VentasDetalles)
                                {
                                    decimal itbisItem = (item.Cantidad * item.PrecioUnitario) * (item.TasaItbis / 100);
                                    table.Cell().Text(item.Producto?.Nombre ?? "Desc");
                                    table.Cell().AlignCenter().Text(item.Cantidad.ToString("0.###"));
                                    table.Cell().AlignCenter().Text(itbisItem.ToString("N2"));
                                    table.Cell().AlignRight().Text((item.Cantidad * item.PrecioUnitario).ToString("N2"));
                                }
                            });

                            col.Item().PaddingVertical(2).LineHorizontal(1).LineColor(Colors.Grey.Medium);

                            // Totales
                            decimal subtotal = venta.TotalNeto;
                            col.Item().Text($"Subtotal: RD$ {subtotal:N2}");
                            
                            decimal totalPagado = venta.TotalNeto + venta.TotalItbis;
                            col.Item().Text($"Total: RD$ {totalPagado:N2}").Bold();
                            col.Item().Text($"ITBIS: RD$ {venta.TotalItbis:N2}");

                            col.Item().PaddingVertical(2).LineHorizontal(1).LineColor(Colors.Grey.Medium);

                            col.Item().AlignCenter().Text(config?.MensajeTicket ?? "¡Gracias por su compra!");
                        });
                    });
                });

                string tempPath = Path.Combine(Path.GetTempPath(), $"Factura_{ventaId}_{DateTime.Now:yyyyMMddHHmmss}.pdf");
                document.GeneratePdf(tempPath);

                Process.Start(new ProcessStartInfo
                {
                    FileName = tempPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar factura: {ex.Message}");
            }
        }

        #region Venta por peso

        // Fila debajo del producto: importe de la cantidad elegida y, si se vende por peso,
        // botones rápidos (¼ lb, ½ lb...) y "por monto" para dar lo que alcanza con lo que pide el cliente.
        private FlowLayoutPanel _filaPeso = null!;
        private Label _lblImporte = null!;
        private Label _lblRapido = null!;
        private FlowLayoutPanel _botonesPeso = null!;
        private TextBox _txtMonto = null!;
        private bool _ajustandoPeso;

        private void CrearFilaPeso()
        {
            PanelTop.Height += 40;
            _filaPeso = new FlowLayoutPanel
            {
                Location = new Point(12, PanelTop.Height - 44),
                Size = new System.Drawing.Size(PanelTop.Width - 24, 38),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                WrapContents = false,
                BackColor = System.Drawing.Color.Transparent,
            };
            _lblRapido = new Label { Text = "Rápido:", AutoSize = true, Margin = new Padding(4, 9, 6, 0), ForeColor = Tema.TextoTenue };
            _botonesPeso = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0), BackColor = System.Drawing.Color.Transparent };
            _txtMonto = new TextBox { Name = "txtMontoPeso", Width = 120, Margin = new Padding(8, 4, 0, 0), TextAlign = System.Windows.Forms.HorizontalAlignment.Right, PlaceholderText = "Por monto RD$" };
            _txtMonto.TextChanged += (_, _) => AplicarMonto();
            _txtMonto.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                BtnAgregarVenta_Click(btnAgregarVenta, EventArgs.Empty);
            };
            new ToolTip().SetToolTip(_txtMonto, "Escriba cuánto quiere gastar el cliente y se calcula el peso (con ITBIS).");
            _lblImporte = new Label { AutoSize = true, Margin = new Padding(14, 9, 0, 0), Font = new Font(Font, FontStyle.Bold), ForeColor = Tema.Marca };
            _filaPeso.Controls.AddRange([_lblRapido, _botonesPeso, _txtMonto, _lblImporte]);
            PanelTop.Controls.Add(_filaPeso);
            numCantidad.ValueChanged += (_, _) =>
            {
                if (!_ajustandoPeso && _txtMonto.Text.Length > 0) { _ajustandoPeso = true; _txtMonto.Clear(); _ajustandoPeso = false; }
                MostrarImporte();
            };
            MostrarFilaPeso();
        }

        private void MostrarFilaPeso()
        {
            if (_filaPeso == null) return;
            var prod = cmbProducto.SelectedItem as Producto;
            bool peso = prod != null && UnidadVenta.EsPorPeso(prod.UnidadVenta);

            _botonesPeso.Controls.Clear();
            if (peso)
                foreach (decimal c in VentaPorPeso.Rapidas(prod!.UnidadVenta))
                {
                    var b = new Button
                    {
                        Text = $"{VentaPorPeso.Fraccion(c)} {prod.UnidadAbreviada}",
                        AutoSize = true,
                        MinimumSize = new System.Drawing.Size(52, 30),
                        Height = 30,
                        Margin = new Padding(0, 2, 6, 0),
                        FlatStyle = FlatStyle.Flat,
                        BackColor = System.Drawing.Color.White,
                        Cursor = Cursors.Hand,
                        TabStop = false,
                    };
                    b.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 222, 230);
                    decimal cantidad = c;
                    b.Click += (_, _) =>
                    {
                        numCantidad.Value = Math.Clamp(cantidad, numCantidad.Minimum, numCantidad.Maximum);
                        numCantidad.Focus();
                    };
                    _botonesPeso.Controls.Add(b);
                }
            _lblRapido.Visible = peso;
            _botonesPeso.Visible = peso;
            _txtMonto.Visible = peso;
            _ajustandoPeso = true;
            _txtMonto.Clear();
            _ajustandoPeso = false;
            MostrarImporte();
        }

        private void AplicarMonto()
        {
            if (_ajustandoPeso || cmbProducto.SelectedItem is not Producto prod) return;
            if (!InventarioArchivoService.TryNumero(_txtMonto.Text, out decimal monto) || monto <= 0) { MostrarImporte(); return; }
            decimal cantidad = VentaPorPeso.CantidadPorMonto(monto, prod.PrecioVenta, prod.TasaItbis ?? 0);
            if (cantidad <= 0) return;
            _ajustandoPeso = true;
            numCantidad.Value = Math.Clamp(cantidad, numCantidad.Minimum, numCantidad.Maximum);
            _ajustandoPeso = false;
            MostrarImporte();
        }

        private void MostrarImporte()
        {
            if (_lblImporte == null) return;
            if (cmbProducto.SelectedItem is not Producto prod)
            {
                _lblImporte.Text = "";
                return;
            }
            decimal importe = VentaPorPeso.Importe(numCantidad.Value, prod.PrecioVenta, prod.TasaItbis ?? 0);
            _lblImporte.Text = $"{numCantidad.Value:0.###} {prod.UnidadAbreviada} = RD$ {importe:N2} con ITBIS";
        }

        #endregion
    }
}

