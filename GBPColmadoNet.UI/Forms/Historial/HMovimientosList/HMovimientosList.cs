using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.UI.Forms.Historial.HMovimientosList
{
    /// <summary>
    /// Historial de stock (kardex). Abierto desde Productos muestra la vida completa de un producto,
    /// desde su saldo inicial; abierto desde el menú, los movimientos de los últimos 30 días.
    /// </summary>
    public partial class HMovimientosList : FormularioBase
    {
        private readonly ProductoService _service;
        private static readonly DateTime Inicio = new(2000, 1, 1);

        /// <summary>Producto fijo (al abrir desde Productos); null para buscar por texto.</summary>
        [System.ComponentModel.Browsable(false), System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public Producto? Producto { get; set; }

        private sealed record Fila(DateTime Fecha, string Producto, string Tipo, string Movimiento,
            decimal StockAnterior, decimal StockResultante, string Usuario, string Detalle);

        public HMovimientosList(ProductoService service)
        {
            InitializeComponent();
            _service = service;
            encabezado.Icono = Tema.Iconos.Historial;

            txtProducto.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                btnBuscar.PerformClick();
            };
            dgvMovimientos.DataBindingComplete += (_, _) =>
            {
                ColumnasTabla.Configurar(dgvMovimientos,
                    new ColumnaTabla("Fecha", "Fecha", 150, "dd/MM/yyyy hh:mm tt"),
                    new ColumnaTabla("Producto", "Producto", 200),
                    new ColumnaTabla("Tipo", "Tipo", 100),
                    new ColumnaTabla("Movimiento", "Entra / sale", 95),
                    new ColumnaTabla("StockAnterior", "Antes", 80, "0.##"),
                    new ColumnaTabla("StockResultante", "Después", 80, "0.##"),
                    new ColumnaTabla("Usuario", "Usuario", 100),
                    new ColumnaTabla("Detalle", "Detalle", 220));
                // Lo que entra en verde, lo que sale en rojo.
                foreach (DataGridViewRow fila in dgvMovimientos.Rows)
                    if (fila.DataBoundItem is Fila f && dgvMovimientos.Columns["Movimiento"] is { } col)
                        fila.Cells[col.Index].Style.ForeColor = f.Movimiento.StartsWith('+') ? Tema.Verde : Tema.Rojo;
            };
            ColumnasTabla.MostrarConteo(dgvMovimientos, lblConteo, "movimiento", "movimientos");
        }

        private async void HMovimientosList_Load(object sender, EventArgs e)
        {
            if (Producto != null)
            {
                encabezado.Titulo = $"Movimientos de {Producto.Nombre}";
                txtProducto.Text = Producto.Nombre;
                txtProducto.ReadOnly = true;
                btnLimpiar.Visible = false;
                dtpDesde.Value = Inicio;
            }
            else
            {
                dtpDesde.Value = DateTime.Today.AddDays(-30);
            }
            dtpHasta.Value = DateTime.Today;
            await BuscarAsync();
        }

        private async void btnBuscar_Click(object sender, EventArgs e) => await BuscarAsync();

        private async void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtProducto.Clear();
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
            await BuscarAsync();
        }

        private async Task BuscarAsync()
        {
            try
            {
                btnBuscar.Enabled = false;
                var movimientos = await _service.GetMovimientosAsync(Producto?.ProductoId,
                    Producto == null ? txtProducto.Text.Trim() : null,
                    dtpDesde.Value.Date, dtpHasta.Value.Date.AddDays(1));

                dgvMovimientos.DataSource = movimientos.Select(m => new Fila(
                    m.Fecha,
                    m.Producto.Nombre,
                    m.Tipo,
                    $"{(m.Cantidad >= 0 ? "+" : "−")}{Math.Abs(m.Cantidad):0.##} {m.Producto.UnidadAbreviada}",
                    m.StockAnterior,
                    m.StockResultante,
                    m.Usuario?.Username ?? "—",
                    string.Join(" · ", new[] { m.VentaId is int v ? $"Venta #{v}" : null, m.Nota }.Where(t => !string.IsNullOrWhiteSpace(t)))
                )).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los movimientos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnBuscar.Enabled = true;
            }
        }
    }
}
