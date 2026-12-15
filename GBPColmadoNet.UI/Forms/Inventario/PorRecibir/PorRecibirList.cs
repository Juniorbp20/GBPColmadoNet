using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Forms.Inventario.ESForm;
using GBPColmadoNet.UI.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GBPColmadoNet.UI.Forms.Inventario.PorRecibir
{
    /// <summary>
    /// Mercancía que el administrador espera recibir. El administrador agrega, cambia y quita;
    /// almacén solo ve qué productos vienen (sin la cantidad: la cuenta a ciegas) y registra la entrada.
    /// </summary>
    public partial class PorRecibirList : FormularioBase
    {
        private readonly ProductoService _service;
        private readonly bool _esAdmin = SessionManager.EsAdmin;

        private sealed record Fila(int ProductoId, string? Codigo, string Producto, string Proveedor,
            string SeVendePor, decimal CantidadEsperada, DateTime? Desde, decimal StockActual,
            string Estado, string Conteos, bool Bloqueado);

        public PorRecibirList(ProductoService service)
        {
            InitializeComponent();
            _service = service;
            encabezado.Icono = Tema.Iconos.Recibir;

            var columnas = new List<ColumnaTabla>
            {
                new("Codigo", "Código", 110),
                new("Producto", "Producto", 230),
                new("Proveedor", "Proveedor", 170),
                new("SeVendePor", "Se vende por", 115),
                new("Desde", "Pedido el", 120, "dd/MM/yyyy"),
                new("StockActual", "Stock actual", 95, "N2"),
                new("Estado", "Estado", _esAdmin ? 110 : 230),
            };
            if (_esAdmin)
            {
                columnas.Insert(4, new("CantidadEsperada", "Por recibir", 95, "N2"));
                // Solo el administrador ve lo que se contó mal (almacén cuenta a ciegas).
                columnas.Add(new("Conteos", "Conteos fallidos", 170));
            }
            porRecibirDataGridView.DataBindingComplete += (_, _) =>
            {
                ColumnasTabla.Configurar(porRecibirDataGridView, columnas.ToArray());
                foreach (DataGridViewRow fila in porRecibirDataGridView.Rows)
                    if (fila.DataBoundItem is Fila { Bloqueado: true } && porRecibirDataGridView.Columns["Estado"] is { } col)
                    {
                        fila.Cells[col.Index].Style.ForeColor = Tema.Rojo;
                        fila.Cells[col.Index].Style.Font = new Font(porRecibirDataGridView.Font, FontStyle.Bold);
                    }
            };
            ColumnasTabla.MostrarConteo(porRecibirDataGridView, lblConteo, "producto por recibir", "productos por recibir");
            ColumnasTabla.AlActivarFila(porRecibirDataGridView,
                () => (_esAdmin ? btnModificar : btnEntrada).PerformClick());

            if (!_esAdmin)
            {
                btnAgregar.Visible = false;
                btnModificar.Visible = false;
                btnEliminar.Visible = false;
                btnDesbloquear.Visible = false;
                encabezado.Subtitulo = "Productos que el administrador espera recibir. Cuenta la mercancía y registra la entrada.";
            }
        }

        private async void PorRecibirList_Load(object sender, EventArgs e) => await CargarAsync();

        private async Task CargarAsync()
        {
            try
            {
                string criterio = txBuscar.Text.Trim();
                var productos = await _service.GetListWithDetails(p => p.CantidadPorRecibir > 0 && p.Activo != false &&
                    (criterio == "" || p.Nombre.Contains(criterio) || (p.CodigoBarras != null && p.CodigoBarras.Contains(criterio))));
                porRecibirDataGridView.DataSource = productos
                    .OrderBy(p => p.FechaPorRecibir)
                    .Select(p => new Fila(p.ProductoId, p.CodigoBarras, p.Nombre, p.Proveedor?.Nombre ?? "—", p.UnidadTexto,
                        p.CantidadPorRecibir, p.FechaPorRecibir, p.Stock ?? 0,
                        p.ConteosFallidos >= ProductoService.MaxConteosFallidos ? (_esAdmin ? "Bloqueado" : "Bloqueado: avise al administrador") : "Listo para contar",
                        p.ConteosFallidos == 0 ? "" : $"{p.ConteosFallidos} de {ProductoService.MaxConteosFallidos} · último: {p.UltimoConteoFallido:0.##}",
                        p.ConteosFallidos >= ProductoService.MaxConteosFallidos))
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Fila? Seleccionada()
        {
            if (porRecibirDataGridView.CurrentRow?.DataBoundItem is Fila f) return f;
            MessageBox.Show("Seleccione un producto de la lista.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }

        private async void btnAgregar_Click(object sender, EventArgs e) => await Editar(null);

        private async void btnModificar_Click(object sender, EventArgs e)
        {
            if (Seleccionada() is { } f) await Editar(f.ProductoId);
        }

        private async Task Editar(int? productoId)
        {
            if (!_esAdmin) return;
            var form = Program.ServiceProvider.GetRequiredService<PorRecibirForm>();
            form.ProductoId = productoId;
            if (form.ShowDialog(this) == DialogResult.OK) await CargarAsync();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!_esAdmin || Seleccionada() is not { } f) return;
            if (MessageBox.Show($"¿Quitar \"{f.Producto}\" de la mercancía por recibir?\n\nAlmacén ya no podrá registrar su entrada.",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                await _service.DefinirPorRecibirAsync(f.ProductoId, 0);
                await CargarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al quitar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDesbloquear_Click(object sender, EventArgs e)
        {
            if (!_esAdmin || Seleccionada() is not { } f) return;
            if (f.Conteos == "")
            {
                MessageBox.Show($"\"{f.Producto}\" no tiene conteos fallidos.", "Desbloquear", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show($"\"{f.Producto}\": {f.Conteos}.\n\nRevise la mercancía con almacén. ¿Permitir contar de nuevo ({ProductoService.MaxConteosFallidos} intentos)?\n\n" +
                                "Si la cantidad esperada estaba mal, use \"Cambiar cantidad\" (también desbloquea).",
                    "Desbloquear conteo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            await _service.DesbloquearConteoAsync(f.ProductoId);
            await CargarAsync();
        }

        private async void btnEntrada_Click(object sender, EventArgs e)
        {
            if (Seleccionada() is not { } f) return;
            var form = Program.ServiceProvider.GetRequiredService<EForm>();
            form.CodigoInicial = f.Codigo ?? f.ProductoId.ToString();
            if (form.ShowDialog(this) == DialogResult.OK) await CargarAsync();
        }

        private async void txBuscar_TextChanged(object sender, EventArgs e)
        {
            string antes = txBuscar.Text;
            await Task.Delay(350);
            if (antes == txBuscar.Text) await CargarAsync();
        }
    }
}
