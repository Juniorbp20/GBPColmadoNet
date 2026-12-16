using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;

namespace GBPColmadoNet.UI.Forms.Historial.HVentasForm
{
    public partial class HVentasList : FormularioBase
    {
        private readonly VentasService _ventasService;
        private readonly ConfiguracionService _configuracionService;

        public HVentasList(VentasService ventasService, ConfiguracionService configuracionService)
        {
            InitializeComponent();
            _ventasService = ventasService;
            _configuracionService = configuracionService;

            encabezado.Icono = Tema.Iconos.Historial;
            // Enter en la búsqueda busca (sin AcceptButton, así Enter en la tabla no dispara Buscar).
            txtCliente.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                btnBuscar.PerformClick();
            };
            dgvVentas.DataBindingComplete += (_, _) => ColumnasTabla.Configurar(dgvVentas,
                new ColumnaTabla("NoVenta", "N.º", 60),
                new ColumnaTabla("Fecha", "Fecha", 150, "dd/MM/yyyy hh:mm tt"),
                new ColumnaTabla("Cliente", "Cliente", 220),
                new ColumnaTabla("TotalNeto", "Neto", 100, "N2"),
                new ColumnaTabla("ITBIS", "ITBIS", 90, "N2"),
                new ColumnaTabla("TotalGeneral", "Total", 100, "N2"));
            ColumnasTabla.AlActivarFila(dgvVentas, () => btnReimprimir.PerformClick());
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            await BuscarHistorial();
        }

        private async System.Threading.Tasks.Task BuscarHistorial()
        {
            string clienteBusqueda = txtCliente.Text.Trim();
            DateTime fechaDesde = dtpDesde.Value.Date;
            DateTime fechaHasta = dtpHasta.Value.Date.AddDays(1).AddTicks(-1);

            Expression<Func<Data.Models.Venta, bool>> criterio;

            if (string.IsNullOrEmpty(clienteBusqueda))
            {
                criterio = v => v.Fecha >= fechaDesde && v.Fecha <= fechaHasta;
            }
            else
            {
                criterio = v => v.Fecha >= fechaDesde && v.Fecha <= fechaHasta &&
                                (v.Cliente != null && v.Cliente.Nombre.Contains(clienteBusqueda));
            }

            var ventas = await _ventasService.GetListWithDetails(criterio);

            var ventasHistorial = ventas.Select(v => new
            {
                NoVenta = v.VentaId,
                // Valores numéricos y de fecha: el formato lo pone la columna y así ordenan bien.
                v.Fecha,
                Cliente = v.Cliente?.Nombre ?? "Consumidor Final",
                v.TotalNeto,
                ITBIS = v.TotalItbis,
                TotalGeneral = v.TotalNeto + v.TotalItbis
            }).OrderByDescending(v => v.NoVenta).ToList();

            dgvVentas.DataSource = ventasHistorial;
            lblConteo.Text = $"{ventasHistorial.Count:N0} {(ventasHistorial.Count == 1 ? "venta" : "ventas")} · Total RD$ {ventasHistorial.Sum(v => v.TotalGeneral):N2}";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCliente.Text = string.Empty;
            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today;
            dgvVentas.DataSource = null;
            lblConteo.Text = "";
            txtCliente.Focus();
        }

        private async void HVentasList_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today;
            await BuscarHistorial();
        }

        private async void btnReimprimir_Click(object sender, EventArgs e)
        {
            if (dgvVentas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una venta para reimprimir.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ventaId = Convert.ToInt32(dgvVentas.SelectedRows[0].Cells["NoVenta"].Value);
            await ImprimirFactura(ventaId);
        }
        private async Task ImprimirFactura(int ventaId)
        {
            try
            {
                var config = await _configuracionService.ObtenerConfiguracionAsync();
                var venta = (await _ventasService.GetListWithDetails(v => v.VentaId == ventaId)).FirstOrDefault();
                if (venta == null) return;

                string ruta = Factura.GuardarPdf(config, venta, null, LogoNegocio.LeerBytes());
                Process.Start(new ProcessStartInfo { FileName = ruta, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar factura: {ex.Message}");
            }
        }
    }
}
