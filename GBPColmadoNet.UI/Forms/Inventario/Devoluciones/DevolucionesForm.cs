using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GBPColmadoNet.UI.Forms.Inventario.Devoluciones
{
    public partial class DevolucionesForm : GBPColmadoNet.UI.Forms.Controles.FormularioBase
    {
        private readonly DevolucionService _devolucionService;
        private readonly VentasService _ventasService;
        private readonly ProductoService _productoService;
        private List<Venta> _ventas;
        private Venta? _ventaSeleccionada;
        private VentasDetalle? _productoSeleccionado;

        public DevolucionesForm()
        {
            InitializeComponent();
            encabezado.Icono = GBPColmadoNet.UI.Forms.Controles.Tema.Iconos.Devolver;
            dgvProductosVenta.DataBindingComplete += (_, _) => GBPColmadoNet.UI.Forms.Controles.ColumnasTabla.Configurar(dgvProductosVenta,
                new GBPColmadoNet.UI.Forms.Controles.ColumnaTabla("ProductoId", "ID", 50),
                new GBPColmadoNet.UI.Forms.Controles.ColumnaTabla("Nombre", "Producto", 220),
                new GBPColmadoNet.UI.Forms.Controles.ColumnaTabla("Unidad", "Unidad", 70),
                new GBPColmadoNet.UI.Forms.Controles.ColumnaTabla("Cantidad", "Cant.", 70, "N2"),
                new GBPColmadoNet.UI.Forms.Controles.ColumnaTabla("PrecioUnitario", "Precio", 90, "N2"),
                new GBPColmadoNet.UI.Forms.Controles.ColumnaTabla("Total", "Total", 90, "N2"));
            _devolucionService = Program.ServiceProvider.GetRequiredService<DevolucionService>();
            _ventasService = Program.ServiceProvider.GetRequiredService<VentasService>();
            _productoService = Program.ServiceProvider.GetRequiredService<ProductoService>();
            _ventas = new List<Venta>();
        }

        private async void DevolucionesForm_Load(object sender, EventArgs e)
        {
            cmbAccion.Items.Add("Devolver al inventario (+ Stock)");
            cmbAccion.Items.Add("Artículo dañado (Desechar) [Reportar a Proveedor]");
            cmbAccion.Items.Add("Cambio por artículo nuevo (- Stock)");
            cmbAccion.SelectedIndex = 0;

            await CargarVentas();
        }

        private async Task CargarVentas()
        {
            try
            {
                _ventas = await _devolucionService.GetVentasDisponiblesAsync();

                cmbVenta.DisplayMember = "DisplayVenta";
                cmbVenta.ValueMember = "VentaId";
                cmbVenta.DataSource = _ventas;

                cmbVenta.AutoCompleteMode = AutoCompleteMode.None;

                if (_ventas.Count == 0)
                {
                    MessageBox.Show("No hay ventas disponibles para procesar devoluciones.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ventas: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbVenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbVenta.SelectedValue is int ventaId)
            {
                _ventaSeleccionada = _ventas.FirstOrDefault(v => v.VentaId == ventaId);
                MostrarProductosVenta();
            }
        }

        private void MostrarProductosVenta()
        {
            if (_ventaSeleccionada?.VentasDetalles == null)
            {
                dgvProductosVenta.DataSource = null;
                return;
            }

            var productosParaMostrar = _ventaSeleccionada.VentasDetalles.Select(vd => new
            {
                vd.ProductoId,
                vd.Producto?.Nombre,
                Unidad = vd.Producto?.UnidadAbreviada ?? "und",
                vd.Cantidad,
                vd.PrecioUnitario,
                Total = vd.Cantidad * vd.PrecioUnitario
            }).ToList();

            dgvProductosVenta.DataSource = productosParaMostrar;
        }

        private bool ValidateForm()
        {
            errorProviderDevolucion.Clear();
            bool valid = true;

            if (_ventaSeleccionada == null)
            {
                errorProviderDevolucion.SetError(cmbVenta, "Debe seleccionar una venta.");
                valid = false;
            }

            if (dgvProductosVenta.SelectedRows.Count == 0)
            {
                errorProviderDevolucion.SetError(dgvProductosVenta, "Debe seleccionar un producto.");
                valid = false;
            }

            if (numericCantidad.Value <= 0)
            {
                errorProviderDevolucion.SetError(numericCantidad, "La cantidad debe ser mayor a 0.");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                errorProviderDevolucion.SetError(txtMotivo, "El motivo de la devolución es obligatorio.");
                valid = false;
            }

            if (cmbAccion.SelectedIndex == -1)
            {
                errorProviderDevolucion.SetError(cmbAccion, "Debe seleccionar un destino para el inventario.");
                valid = false;
            }

            return valid;
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            if (dgvProductosVenta.SelectedRows.Count == 0) return;

            var filaSeleccionada = dgvProductosVenta.SelectedRows[0];
            int productoId = Convert.ToInt32(filaSeleccionada.Cells["ProductoId"].Value);
            string nombreProducto = filaSeleccionada.Cells["Nombre"].Value?.ToString() ?? "";
            decimal precioUnitario = Convert.ToDecimal(filaSeleccionada.Cells["PrecioUnitario"].Value);
            decimal cantidadVendida = Convert.ToDecimal(filaSeleccionada.Cells["Cantidad"].Value);
            string unidad = filaSeleccionada.Cells["Unidad"].Value?.ToString() ?? "und";
            if (unidad is not ("lb" or "oz") && numericCantidad.Value != decimal.Truncate(numericCantidad.Value))
            {
                MessageBox.Show("Este producto no se vende por peso: la cantidad a devolver debe ser entera.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numericCantidad.Value > cantidadVendida)
            {
                MessageBox.Show($"La cantidad a devolver no puede exceder la cantidad comprada ({cantidadVendida:0.##} {unidad}).", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnGuardar.Enabled = false;

                decimal montoReembolsado = precioUnitario * numericCantidad.Value;
                string accionSeleccionada = cmbAccion.SelectedItem?.ToString() ?? "";
                
                var producto = await _productoService.Buscar(productoId);
                if (producto != null)
                {
                    if (accionSeleccionada.Contains("Devolver al inventario"))
                    {
                        producto.Stock += numericCantidad.Value;
                    }
                    else if (accionSeleccionada.Contains("Cambio por artículo nuevo"))
                    {
                        producto.Stock -= numericCantidad.Value;
                    }
                    // Si es "Desechar", no hacemos nada con el stock (se pierde).
                    
                    await _productoService.Guardar(producto);
                }

                string motivoFinal = $"[{accionSeleccionada}] " + txtMotivo.Text.Trim();

                var devolucion = new Devolucion
                {
                    VentaId = _ventaSeleccionada!.VentaId,
                    ProductoNombre = nombreProducto,
                    Cantidad = numericCantidad.Value,
                    MontoReembolsado = montoReembolsado,
                    Motivo = motivoFinal,
                    Estado = "Pendiente",
                    FechaRegistro = DateTime.Now,
                    UsuarioId = SessionManager.CurrentUser?.UsuarioId
                };

                bool exito = await _devolucionService.Guardar(devolucion);

                if (exito)
                {
                    MessageBox.Show("Devolución registrada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al registrar la devolución.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                var realMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Error de Base de Datos: {realMsg}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGuardar.Enabled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}