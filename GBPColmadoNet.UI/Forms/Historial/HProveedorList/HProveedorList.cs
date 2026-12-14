using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Windows.Forms;

namespace GBPColmadoNet.UI.Forms.Historial.HProveedorList
{
    public partial class HProveedorList : FormularioBase
    {
        private readonly ProductoService _productoService;

        public HProveedorList(ProductoService productoService)
        {
            InitializeComponent();
            _productoService = productoService;

            encabezado.Icono = Tema.Iconos.Camion;
            // Enter en la búsqueda busca (sin AcceptButton, así Enter en la tabla no dispara Buscar).
            txtBusquedaProveedor.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                btnBuscar.PerformClick();
            };
            dgvHistorialProveedor.DataBindingComplete += (_, _) => ColumnasTabla.Configurar(dgvHistorialProveedor,
                new ColumnaTabla("ID", "ID", 50),
                new ColumnaTabla("Codigo", "Código", 110),
                new ColumnaTabla("Producto", "Producto", 200),
                new ColumnaTabla("Proveedor", "Proveedor", 160),
                new ColumnaTabla("Categoria", "Categoría", 120),
                new ColumnaTabla("PrecioCompra", "Costo", 85, "N2"),
                new ColumnaTabla("PrecioVenta", "Precio", 85, "N2"),
                new ColumnaTabla("Stock", "Stock", 75, "N2"));
            ColumnasTabla.MostrarConteo(dgvHistorialProveedor, lblConteo, "producto", "productos");
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            await BuscarHistorial();
        }

        private async System.Threading.Tasks.Task BuscarHistorial()
        {
            string busqueda = txtBusquedaProveedor.Text.Trim();
            
            Expression<Func<Data.Models.Producto, bool>> criterio;
            if (string.IsNullOrEmpty(busqueda))
            {
                criterio = p => true;
            }
            else
            {
                criterio = p => p.Proveedor != null && (p.Proveedor.Nombre.Contains(busqueda) || p.Proveedor.ProveedorId.ToString() == busqueda);
            }

            var productos = await _productoService.GetListWithDetails(criterio);
            
            var detalleHistorial = productos.Select(p => new 
            {
                ID = p.ProductoId,
                Codigo = p.CodigoBarras,
                Producto = p.Nombre,
                Proveedor = p.Proveedor?.Nombre ?? "N/A",
                Categoria = p.Categoria?.Nombre ?? "N/A",
                p.PrecioCompra,
                p.PrecioVenta,
                Stock = p.Stock ?? 0m
            }).OrderBy(p => p.Producto).ToList();

            dgvHistorialProveedor.DataSource = detalleHistorial;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBusquedaProveedor.Text = string.Empty;
            dgvHistorialProveedor.DataSource = null;
            txtBusquedaProveedor.Focus();
        }

        private async void HProveedorList_Load(object sender, EventArgs e)
        {
            await BuscarHistorial();
        }
    }
}
