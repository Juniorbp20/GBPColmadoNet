using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GBPColmadoNet.UI.Forms.Inventario.Devoluciones
{
    public partial class DevolucionesList : FormularioBase
    {
        private readonly DevolucionService _service;
        private CancellationTokenSource? _cancellationTokenSource;
        private bool _isSearching = false;

        public DevolucionesList(DevolucionService service)
        {
            InitializeComponent();
            _service = service;
            encabezado.Icono = Tema.Iconos.Devolver;
            devolucionDataGridView.DataBindingComplete += (_, _) => ColumnasTabla.Configurar(devolucionDataGridView,
                new ColumnaTabla("DevolucionId", "N.º", 50),
                new ColumnaTabla("Venta", "Venta", 60),
                new ColumnaTabla("Producto", "Producto", 190),
                new ColumnaTabla("Cantidad", "Cant.", 60, "N0"),
                new ColumnaTabla("Reembolso", "Reembolso", 90, "N2"),
                new ColumnaTabla("Motivo", "Motivo", 180),
                new ColumnaTabla("Estado", "Estado", 90),
                new ColumnaTabla("Fecha", "Fecha", 120),
                new ColumnaTabla("Usuario", "Usuario", 90));
            ColumnasTabla.MostrarConteo(devolucionDataGridView, lblConteo, "devolución", "devoluciones");
        }

        private async void DevolucionesList_Load(object sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var devoluciones = await _service.GetList(d => true);
                
                var listaMostrada = devoluciones.Select(d => new
                {
                    DevolucionId = d.DevolucionId,
                    Venta = $"#{d.VentaId}",
                    Producto = d.ProductoNombre,
                    Cantidad = d.Cantidad,
                    Reembolso = d.MontoReembolsado,
                    Motivo = d.Motivo,
                    Estado = d.Estado,
                    Fecha = d.FechaRegistro.ToString("dd/MM/yyyy HH:mm"),
                    Usuario = d.Usuario?.Username ?? "Desconocido"
                }).ToList();

                devolucionDataGridView.DataSource = null;
                devolucionDataGridView.DataSource = listaMostrada;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los datos: {ex.Message}", "Error de Carga",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarDevolucion_Click(object sender, EventArgs e)
        {
            var form = Program.ServiceProvider.GetRequiredService<DevolucionesForm>();
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _ = LoadDataAsync();
            }
        }

        private async void txBuscarDevolucion_TextChanged(object sender, EventArgs e)
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource = new CancellationTokenSource();
            var token = _cancellationTokenSource.Token;

            try
            {
                await Task.Delay(400, token);
                if (token.IsCancellationRequested) return;

                while (_isSearching)
                {
                    await Task.Delay(50, token);
                    if (token.IsCancellationRequested) return;
                }

                _isSearching = true;

                string criterio = txBuscarDevolucion.Text.Trim();

                if (string.IsNullOrWhiteSpace(criterio))
                {
                    await LoadDataAsync();
                }
                else
                {
                    var resultados = await _service.GetList(d =>
                        (d.ProductoNombre != null && d.ProductoNombre.Contains(criterio)) ||
                        (d.Motivo != null && d.Motivo.Contains(criterio))
                    );

                    var listaMostrada = resultados.Select(d => new
                    {
                        DevolucionId = d.DevolucionId,
                        Venta = $"#{d.VentaId}",
                        Producto = d.ProductoNombre,
                        Cantidad = d.Cantidad,
                        Reembolso = d.MontoReembolsado,
                        Motivo = d.Motivo,
                        Estado = d.Estado,
                        Fecha = d.FechaRegistro.ToString("dd/MM/yyyy HH:mm"),
                        Usuario = d.Usuario?.Username ?? "Desconocido"
                    }).ToList();

                    if (!token.IsCancellationRequested)
                    {
                        devolucionDataGridView.DataSource = listaMostrada;
                    }
                }
            }
            catch (TaskCanceledException)
            {
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar: {ex.Message}", "Error de Búsqueda",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isSearching = false;
            }
        }
    }
}