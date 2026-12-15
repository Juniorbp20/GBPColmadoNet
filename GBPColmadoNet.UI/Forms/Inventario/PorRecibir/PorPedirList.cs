using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Forms.Inventario.ESForm;
using GBPColmadoNet.UI.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GBPColmadoNet.UI.Forms.Inventario.PorRecibir
{
    /// <summary>
    /// Lo que hay que pedir: productos activos en su stock mínimo o por debajo, por proveedor, con una
    /// cantidad sugerida. El administrador los pasa a Por recibir para que almacén cuente la entrada.
    /// </summary>
    public partial class PorPedirList : FormularioBase
    {
        private readonly ProductoService _service;
        private readonly bool _esAdmin = SessionManager.EsAdmin;

        private sealed record Fila(int ProductoId, string Proveedor, string? Codigo, string Producto, string SeVendePor,
            decimal Stock, decimal Minimo, decimal Sugerido, string YaPedido, bool Agotado, bool EsPaqueteSuelto);

        public PorPedirList(ProductoService service)
        {
            InitializeComponent();
            _service = service;
            encabezado.Icono = Tema.Iconos.Alerta;

            var columnas = new[]
            {
                new ColumnaTabla("Proveedor", "Proveedor", 170),
                new ColumnaTabla("Codigo", "Código", 105),
                new ColumnaTabla("Producto", "Producto", 220),
                new ColumnaTabla("SeVendePor", "Se vende por", 130),
                new ColumnaTabla("Stock", "Stock", 80, "0.##"),
                new ColumnaTabla("Minimo", "Mínimo", 80, "0.##"),
                new ColumnaTabla("Sugerido", "Pedir", 80, "0.##"),
                new ColumnaTabla("YaPedido", "Ya por recibir", 120),
            };
            porPedirDataGridView.DataBindingComplete += (_, _) =>
            {
                ColumnasTabla.Configurar(porPedirDataGridView, columnas);
                foreach (DataGridViewRow fila in porPedirDataGridView.Rows)
                    if (fila.DataBoundItem is Fila { Agotado: true } && porPedirDataGridView.Columns["Stock"] is { } col)
                    {
                        fila.Cells[col.Index].Style.ForeColor = Tema.Rojo;
                        fila.Cells[col.Index].Style.Font = new Font(porPedirDataGridView.Font, FontStyle.Bold);
                    }
            };
            ColumnasTabla.MostrarConteo(porPedirDataGridView, lblConteo, "producto por pedir", "productos por pedir");
            ColumnasTabla.AlActivarFila(porPedirDataGridView, () => (_esAdmin ? btnPedir : btnModificar).PerformClick());

            if (!_esAdmin)
            {
                btnPedir.Visible = false;
                encabezado.Subtitulo = "Productos en su stock mínimo o por debajo. Avise al administrador para pedirlos.";
            }
        }

        private async void PorPedirList_Load(object sender, EventArgs e) => await CargarAsync();

        private async Task CargarAsync()
        {
            try
            {
                string criterio = txBuscar.Text.Trim();
                var productos = await _service.GetPorPedirAsync();
                // Productos sueltos que se pueden reponer abriendo un paquete en stock.
                var conPaquete = new HashSet<int>();
                foreach (var p in productos)
                    if (await _service.PaqueteParaAsync(p.ProductoId) != null) conPaquete.Add(p.ProductoId);

                porPedirDataGridView.DataSource = productos
                    .Where(p => criterio == "" ||
                                p.Nombre.Contains(criterio, StringComparison.CurrentCultureIgnoreCase) ||
                                (p.CodigoBarras?.Contains(criterio) ?? false) ||
                                (p.Proveedor?.Nombre?.Contains(criterio, StringComparison.CurrentCultureIgnoreCase) ?? false))
                    .Select(p => new Fila(p.ProductoId, p.Proveedor?.Nombre ?? "Sin proveedor", p.CodigoBarras, p.Nombre, p.UnidadTexto,
                        p.Stock ?? 0, p.StockMinimoEfectivo, ProductoService.CantidadSugerida(p),
                        p.CantidadPorRecibir > 0 ? $"Sí ({p.CantidadPorRecibir:0.##})"
                            : conPaquete.Contains(p.ProductoId) ? "Abra un paquete" : "",
                        (p.Stock ?? 0) <= 0, conPaquete.Contains(p.ProductoId)))
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Fila? Seleccionada()
        {
            if (porPedirDataGridView.CurrentRow?.DataBoundItem is Fila f) return f;
            MessageBox.Show("Seleccione un producto de la lista.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }

        private async void btnPedir_Click(object sender, EventArgs e)
        {
            if (!_esAdmin || Seleccionada() is not { } f) return;
            var form = Program.ServiceProvider.GetRequiredService<PorRecibirForm>();
            form.ProductoId = f.ProductoId;
            form.CantidadSugerida = f.Sugerido;
            if (form.ShowDialog(this) == DialogResult.OK) await CargarAsync();
        }

        private async void btnModificar_Click(object sender, EventArgs e)
        {
            if (Seleccionada() is not { } f) return;
            var producto = await _service.Buscar(f.ProductoId);
            if (producto == null) return;
            var form = ActivatorUtilities.CreateInstance<ModificarInventarioForm>(Program.ServiceProvider, producto);
            if (form.ShowDialog(this) == DialogResult.OK) await CargarAsync();
        }

        private async void btnAbrirPaquete_Click(object sender, EventArgs e)
        {
            if (Seleccionada() is not { } f) return;
            var paquete = await _service.PaqueteParaAsync(f.ProductoId);
            if (paquete == null)
            {
                MessageBox.Show($"No hay un paquete en stock que se abra en \"{f.Producto}\".\n\n" +
                                "En Modificar producto del paquete, elija este producto en \"Producto suelto\".",
                    "Abrir paquete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var form = Program.ServiceProvider.GetRequiredService<AbrirPaqueteForm>();
            form.PaqueteId = paquete.ProductoId;
            form.PaquetesSugeridos = (int)Math.Max(1, Math.Ceiling(f.Sugerido / (paquete.UnidadesPorPaquete ?? 1)));
            if (form.ShowDialog(this) == DialogResult.OK) await CargarAsync();
        }

        private async void btnRefrescar_Click(object sender, EventArgs e) => await CargarAsync();

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (porPedirDataGridView.DataSource is not List<Fila> filas || filas.Count == 0)
            {
                MessageBox.Show("No hay productos por pedir para exportar.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // La lista visible (con el filtro aplicado), lista para enviar al proveedor.
            ArchivoUI.Exportar(this, "Por pedir", "Por pedir",
                ["Proveedor", "Código", "Producto", "Se vende por", "Stock", "Mínimo", "Pedir"],
                filas.Select(f => new object?[] { f.Proveedor, f.Codigo, f.Producto, f.SeVendePor, f.Stock, f.Minimo, f.Sugerido }));
        }

        private async void txBuscar_TextChanged(object sender, EventArgs e) => await CargarAsync();
    }
}
