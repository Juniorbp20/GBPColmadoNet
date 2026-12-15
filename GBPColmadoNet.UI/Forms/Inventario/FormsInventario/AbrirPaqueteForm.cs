using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.UI.Forms.Inventario.ESForm
{
    /// <summary>Abre paquetes de un producto: resta paquetes y suma sus unidades al producto suelto vinculado.</summary>
    public partial class AbrirPaqueteForm : FormularioBase
    {
        private readonly ProductoService _service;
        private Producto? _paquete;
        private Producto? _suelto;

        [System.ComponentModel.Browsable(false), System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int PaqueteId { get; set; }

        /// <summary>Paquetes a abrir propuestos al abrir el diálogo (por ejemplo, los que faltan en una venta).</summary>
        [System.ComponentModel.Browsable(false), System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int PaquetesSugeridos { get; set; } = 1;

        public AbrirPaqueteForm(ProductoService service)
        {
            InitializeComponent();
            _service = service;
            encabezado.Icono = Tema.Iconos.Paquete;
            Load += async (_, _) => await CargarAsync();
        }

        private async Task CargarAsync()
        {
            _paquete = await _service.Buscar(PaqueteId);
            _suelto = _paquete?.ProductoSueltoId is int id ? await _service.Buscar(id) : null;
            if (_paquete == null || _paquete.UnidadVenta != UnidadVenta.Paquete || _suelto == null)
            {
                MessageBox.Show(_paquete?.UnidadVenta == UnidadVenta.Paquete
                        ? $"\"{_paquete.Nombre}\" no tiene producto suelto.\n\nEn Modificar producto, elija en \"Producto suelto\" el producto en que se abre el paquete."
                        : "Este producto no se vende por paquete.",
                    "Abrir paquete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
                return;
            }

            txtPaquete.Text = $"{_paquete.Nombre} ({_paquete.UnidadTexto.ToLower()})";
            numStockPaquete.Value = Math.Min(numStockPaquete.Maximum, Math.Max(0, _paquete.Stock ?? 0));
            numPaquetes.Maximum = Math.Max(1, Math.Floor(_paquete.Stock ?? 0));
            numPaquetes.Value = Math.Clamp(PaquetesSugeridos, 1, numPaquetes.Maximum);
            btnAbrir.Enabled = (_paquete.Stock ?? 0) >= 1;
            MostrarResultado();
            numPaquetes.Focus();
        }

        private void numPaquetes_ValueChanged(object? sender, EventArgs e) => MostrarResultado();

        private void MostrarResultado()
        {
            if (_paquete == null || _suelto == null) return;
            if ((_paquete.Stock ?? 0) < 1)
            {
                lblResultado.Text = "No hay paquetes en stock para abrir.";
                return;
            }
            decimal unidades = numPaquetes.Value * (_paquete.UnidadesPorPaquete ?? 0);
            lblResultado.Text = $"Se suman {unidades:0.##} a \"{_suelto.Nombre}\" (quedará en {(_suelto.Stock ?? 0) + unidades:0.##}) " +
                                $"y quedan {(_paquete.Stock ?? 0) - numPaquetes.Value:0.##} paquetes.";
        }

        private async void btnAbrir_Click(object sender, EventArgs e)
        {
            try
            {
                btnAbrir.Enabled = false;
                var resultado = await _service.AbrirPaqueteAsync(PaqueteId, numPaquetes.Value);
                if (resultado == ResultadoAbrirPaquete.Abierto)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }
                MessageBox.Show(resultado switch
                {
                    ResultadoAbrirPaquete.StockInsuficiente => "No hay tantos paquetes en stock (pudieron venderse mientras tanto).",
                    ResultadoAbrirPaquete.SinProductoSuelto => "El paquete ya no tiene producto suelto vinculado.",
                    _ => "No se pudo abrir el paquete.",
                }, "Abrir paquete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await CargarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir el paquete: {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) btnAbrir.Enabled = true;
            }
        }
    }
}
