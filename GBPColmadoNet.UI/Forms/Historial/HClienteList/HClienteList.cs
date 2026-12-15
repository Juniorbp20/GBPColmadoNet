using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;

namespace GBPColmadoNet.UI.Forms.Historial.HProveedorList
{
    public partial class HClienteList : FormularioBase
    {
        private readonly VentasService _ventasService;

        public HClienteList(VentasService ventasService)
        {
            InitializeComponent();
            _ventasService = ventasService;

            encabezado.Icono = Tema.Iconos.Contacto;
            // Enter en la búsqueda busca (sin AcceptButton, así Enter en la tabla no dispara Buscar).
            txtBusquedaCliente.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                btnBuscar.PerformClick();
            };
            dgvHistorialCliente.DataBindingComplete += (_, _) => ColumnasTabla.Configurar(dgvHistorialCliente,
                new ColumnaTabla("Fecha", "Fecha", 140, "dd/MM/yyyy hh:mm tt"),
                new ColumnaTabla("Cliente", "Cliente", 170),
                new ColumnaTabla("Producto", "Producto", 210),
                new ColumnaTabla("Cantidad", "Cant.", 70, "0.###"),
                new ColumnaTabla("PrecioUnitario", "Precio", 90, "N2"),
                new ColumnaTabla("SubTotal", "Subtotal", 100, "N2"));
            ColumnasTabla.MostrarConteo(dgvHistorialCliente, lblConteo, "artículo vendido", "artículos vendidos");
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            await BuscarHistorial();
        }

        private async System.Threading.Tasks.Task BuscarHistorial()
        {
            string busqueda = txtBusquedaCliente.Text.Trim();
            
            Expression<Func<Data.Models.Venta, bool>> criterio;
            if (string.IsNullOrEmpty(busqueda))
            {
                criterio = v => true;
            }
            else
            {
                criterio = v => v.Cliente != null && (v.Cliente.Nombre.Contains(busqueda) || v.Cliente.ClienteId.ToString() == busqueda);
            }

            var ventas = await _ventasService.GetListWithDetails(criterio);
            
            var detalleHistorial = ventas.SelectMany(v => v.VentasDetalles.Select(vd => new 
            {
                // Fecha como DateTime: ordenar el texto "dd/MM/yyyy" mezclaba los meses.
                v.Fecha,
                Cliente = v.Cliente?.Nombre ?? "Consumidor Final",
                Producto = vd.Producto?.Nombre ?? "N/A",
                Cantidad = vd.Cantidad,
                vd.PrecioUnitario,
                SubTotal = vd.Cantidad * vd.PrecioUnitario
            })).OrderByDescending(d => d.Fecha).ToList();

            dgvHistorialCliente.DataSource = detalleHistorial;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBusquedaCliente.Text = string.Empty;
            dgvHistorialCliente.DataSource = null;
            txtBusquedaCliente.Focus();
        }

        private async void HClienteList_Load(object sender, EventArgs e)
        {
            await BuscarHistorial();
        }
    }
}
