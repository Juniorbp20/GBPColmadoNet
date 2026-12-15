using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.UI.Forms.Inventario.PorRecibir
{
    /// <summary>El administrador define cuánta mercancía de un producto se espera recibir.</summary>
    public partial class PorRecibirForm : FormularioBase
    {
        private readonly ProductoService _service;
        private List<Producto> _productos = new();

        /// <summary>Producto a editar; null para elegir uno nuevo.</summary>
        [System.ComponentModel.Browsable(false), System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int? ProductoId { get; set; }

        /// <summary>Cantidad propuesta (desde Por pedir) si el producto todavía no tiene cantidad por recibir.</summary>
        [System.ComponentModel.Browsable(false), System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public decimal? CantidadSugerida { get; set; }

        public PorRecibirForm(ProductoService service)
        {
            InitializeComponent();
            _service = service;
            encabezado.Icono = Tema.Iconos.Recibir;
            Load += async (_, _) => await CargarAsync();
        }

        private async Task CargarAsync()
        {
            if (!SessionManager.EsAdmin)
            {
                MessageBox.Show("Solo el administrador define la mercancía por recibir.", "Permiso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            _productos = (await _service.GetList(p => p.Activo != false)).OrderBy(p => p.Nombre).ToList();
            cmbProducto.DisplayMember = nameof(Producto.Nombre);
            cmbProducto.ValueMember = nameof(Producto.ProductoId);
            cmbProducto.DataSource = _productos;

            if (ProductoId is int id && _productos.Any(p => p.ProductoId == id))
            {
                cmbProducto.SelectedValue = id;
                cmbProducto.Enabled = false;
                encabezado.Titulo = "Cambiar cantidad por recibir";
                numCantidad.Focus();
            }
            else
            {
                cmbProducto.SelectedIndex = -1;
                cmbProducto.Text = "";
                cmbProducto.Focus();
            }
        }

        private void cmbProducto_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbProducto.SelectedItem is not Producto p) return;
            string abrev = UnidadVenta.Abreviatura(p.UnidadVenta);
            lblStock.Text = $"Stock actual ({abrev})";
            lblCantidad.Text = $"Cantidad esperada ({abrev})";
            UnidadUI.AjustarCantidad(numStock, p.UnidadVenta);
            UnidadUI.AjustarCantidad(numCantidad, p.UnidadVenta);
            numStock.Value = Math.Min(numStock.Maximum, Math.Max(0, p.Stock ?? 0));
            decimal cantidad = p.CantidadPorRecibir > 0 || p.ProductoId != ProductoId ? p.CantidadPorRecibir : CantidadSugerida ?? 0;
            numCantidad.Value = Math.Min(numCantidad.Maximum, cantidad);
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            if (cmbProducto.SelectedItem is not Producto p)
            {
                errorProvider.SetError(cmbProducto, "Elija un producto de la lista.");
                return;
            }
            if (numCantidad.Value <= 0)
            {
                errorProvider.SetError(numCantidad, "La cantidad esperada debe ser mayor que 0.");
                return;
            }
            if (!UnidadVenta.CantidadValida(p.UnidadVenta, numCantidad.Value))
            {
                errorProvider.SetError(numCantidad, $"Se vende {UnidadUI.Por(p.UnidadVenta, p.UnidadesPorPaquete)}: la cantidad debe ser entera.");
                return;
            }
            if (ProductoId == null && p.CantidadPorRecibir > 0 &&
                MessageBox.Show($"\"{p.Nombre}\" ya tiene {p.CantidadPorRecibir:N2} por recibir. ¿Reemplazar por {numCantidad.Value:N2}?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                btnGuardar.Enabled = false;
                await _service.DefinirPorRecibirAsync(p.ProductoId, numCantidad.Value);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGuardar.Enabled = true;
            }
        }
    }
}
