using System.Collections;
using System.Globalization;
using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.UI.Forms.Reportes
{
    /// <summary>
    /// Reportes del administrador: resumen del período en tarjetas y una tabla a elegir
    /// (por día, productos, categorías, cajeros, inventario valorizado y mercancía sin ventas),
    /// exportable a Excel.
    /// </summary>
    public partial class ReportesForm : FormularioBase
    {
        private readonly ReportesService _service;
        private static readonly CultureInfo Cultura = new("es-DO");

        private sealed record Reporte(string Nombre, bool UsaPeriodo, ColumnaTabla[] Columnas,
            Func<ReportesService, DateTime, DateTime, Task<IList>> Cargar, Func<IList, string> Pie);

        private static readonly Reporte[] Reportes =
        [
            new("Ventas por día", true,
            [
                new("Dia", "Día", 160, "dddd dd/MM/yyyy"), new("Ventas", "Ventas", 70, "N0"),
                new("Vendido", "Vendido (RD$)", 110, "N2"), new("Itbis", "ITBIS (RD$)", 100, "N2"), new("Ganancia", "Ganancia est. (RD$)", 120, "N2"),
            ],
            async (s, d, h) => await s.VentasPorDiaAsync(d, h),
            l => $"{l.Count} días · {l.Cast<FilaDia>().Count(x => x.Ventas > 0)} con ventas · mejor día: " +
                 (l.Cast<FilaDia>().MaxBy(x => x.Vendido) is { Vendido: > 0 } m ? $"{m.Dia.ToString("dddd dd/MM", Cultura)} (RD$ {m.Vendido:N2})" : "—")),

            new("Productos más vendidos", true,
            [
                new("Codigo", "Código", 100), new("Producto", "Producto", 220), new("SeVendePor", "Se vende por", 110),
                new("Cantidad", "Cantidad", 80, "0.###"), new("Vendido", "Vendido sin ITBIS", 110, "N2"), new("Costo", "Costo", 90, "N2"),
                new("Ganancia", "Ganancia est.", 100, "N2"), new("Porcentaje", "% de la venta", 90, "0.0"),
            ],
            async (s, d, h) => await s.ProductosVendidosAsync(d, h),
            l => $"{l.Count} productos vendidos"),

            new("Ventas por categoría", true,
            [
                new("Categoria", "Categoría", 200), new("Productos", "Productos", 80, "N0"), new("Vendido", "Vendido sin ITBIS", 120, "N2"),
                new("Ganancia", "Ganancia est.", 110, "N2"), new("Porcentaje", "% de la venta", 100, "0.0"),
            ],
            async (s, d, h) => await s.VentasPorCategoriaAsync(d, h),
            l => $"{l.Count} categorías"),

            new("Ventas por cajero", true,
            [
                new("Usuario", "Usuario", 180), new("Ventas", "Ventas", 80, "N0"), new("Vendido", "Vendido (RD$)", 120, "N2"),
                new("TicketPromedio", "Ticket promedio", 120, "N2"), new("Porcentaje", "% de la venta", 100, "0.0"),
            ],
            async (s, d, h) => await s.VentasPorCajeroAsync(d, h),
            l => $"{l.Count} usuarios con ventas"),

            new("Inventario valorizado (hoy)", false,
            [
                new("Codigo", "Código", 100), new("Producto", "Producto", 210), new("Categoria", "Categoría", 120), new("SeVendePor", "Se vende por", 110),
                new("Stock", "Stock", 70, "0.###"), new("Costo", "Costo", 80, "N2"), new("ValorCosto", "Valor a costo", 110, "N2"),
                new("Precio", "Precio", 80, "N2"), new("ValorVenta", "Valor a precio", 110, "N2"),
            ],
            async (s, _, _) => await s.InventarioValorizadoAsync(),
            l => $"{l.Count} productos · valor a costo: RD$ {l.Cast<FilaInventarioValor>().Sum(x => x.ValorCosto):N2} · " +
                 $"a precio de venta (sin ITBIS): RD$ {l.Cast<FilaInventarioValor>().Sum(x => x.ValorVenta):N2}"),

            new("Productos sin ventas en el período", true,
            [
                new("Codigo", "Código", 100), new("Producto", "Producto", 240), new("SeVendePor", "Se vende por", 110),
                new("Stock", "Stock", 80, "0.###"), new("ValorCosto", "Dinero parado (costo)", 140, "N2"), new("UltimaVenta", "Última venta", 110, "dd/MM/yyyy"),
            ],
            async (s, d, h) => await s.SinVentasAsync(d, h),
            l => $"{l.Count} productos con stock que no se vendieron · dinero parado: RD$ {l.Cast<FilaSinVentas>().Sum(x => x.ValorCosto):N2}"),
        ];

        private readonly ComboBox _cmbReporte = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 250, Margin = new Padding(0, 6, 12, 0) };
        private readonly DateTimePicker _desde = new() { Format = DateTimePickerFormat.Short, Width = 115, Margin = new Padding(0, 6, 8, 0) };
        private readonly DateTimePicker _hasta = new() { Format = DateTimePickerFormat.Short, Width = 115, Margin = new Padding(0, 6, 14, 0) };
        private readonly TarjetaKpi _kpiVendido = new(Tema.Iconos.Carrito, "Vendido", Tema.Verde);
        private readonly TarjetaKpi _kpiGanancia = new(Tema.Iconos.Tendencia, "Ganancia estimada", Tema.Azul);
        private readonly TarjetaKpi _kpiVentas = new(Tema.Iconos.Calculadora, "Ventas", Tema.Marca);
        private readonly TarjetaKpi _kpiDevoluciones = new(Tema.Iconos.Devolver, "Devoluciones", Tema.Rojo);
        private readonly TarjetaKpi _kpiFiado = new(Tema.Iconos.Tarjeta, "Fiado", Tema.Ambar);
        private bool _cargando;
        private int _version;

        public ReportesForm(ReportesService service)
        {
            InitializeComponent();
            _service = service;
            encabezado.Icono = Tema.Iconos.Tendencia;
            WindowState = FormWindowState.Maximized;

            _cmbReporte.Items.AddRange(Reportes.Select(r => (object)r.Nombre).ToArray());
            var lblDesde = new Label { Text = "Desde", AutoSize = true, Margin = new Padding(0, 10, 6, 0), ForeColor = Tema.TextoTenue };
            var lblHasta = new Label { Text = "Hasta", AutoSize = true, Margin = new Padding(0, 10, 6, 0), ForeColor = Tema.TextoTenue };
            var filtros = new Control[] { _cmbReporte, lblDesde, _desde, lblHasta, _hasta };
            for (int i = filtros.Length - 1; i >= 0; i--)
            {
                flpAcciones.Controls.Add(filtros[i]);
                flpAcciones.Controls.SetChildIndex(filtros[i], 0);
            }

            var kpis = new TableLayoutPanel { Dock = DockStyle.Top, Height = _kpiVendido.Height + 16, ColumnCount = 5, RowCount = 1, BackColor = Color.Transparent };
            for (int i = 0; i < 5; i++) kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            foreach (var (k, i) in new[] { _kpiVendido, _kpiGanancia, _kpiVentas, _kpiDevoluciones, _kpiFiado }.Select((k, i) => (k, i)))
            {
                k.Dock = DockStyle.Fill;
                k.Margin = new Padding(i == 0 ? 0 : 8, 0, i == 4 ? 0 : 8, 16);
                kpis.Controls.Add(k, i, 0);
            }
            pnlContenido.Controls.Add(kpis);
            kpis.SendToBack(); // se acomoda arriba, antes de la tabla

            reporteDataGridView.DataBindingComplete += (_, _) =>
            {
                if (_cmbReporte.SelectedIndex < 0) return;
                ColumnasTabla.Configurar(reporteDataGridView, Reportes[_cmbReporte.SelectedIndex].Columnas);
                // Días y números en español aunque Windows esté en otro idioma.
                foreach (DataGridViewColumn col in reporteDataGridView.Columns) col.DefaultCellStyle.FormatProvider = Cultura;
            };
            _cmbReporte.SelectedIndexChanged += async (_, _) => await CargarAsync();
            _desde.ValueChanged += async (_, _) => await CargarAsync();
            _hasta.ValueChanged += async (_, _) => await CargarAsync();
        }

        private async void ReportesForm_Load(object sender, EventArgs e)
        {
            if (!SessionManager.EsAdmin)
            {
                MessageBox.Show("Solo el administrador puede ver los reportes.", "Permiso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            Periodo(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today, cargar: false);
            _cargando = true;
            _cmbReporte.SelectedIndex = 0;
            _cargando = false;
            await CargarAsync();
        }

        private void Periodo(DateTime desde, DateTime hasta, bool cargar = true)
        {
            _cargando = true;
            _desde.Value = desde;
            _hasta.Value = hasta;
            _cargando = false;
            if (cargar) _ = CargarAsync();
        }

        private void btnHoy_Click(object sender, EventArgs e) => Periodo(DateTime.Today, DateTime.Today);

        private void btnSemana_Click(object sender, EventArgs e)
        {
            // La semana empieza el lunes.
            int dias = ((int)DateTime.Today.DayOfWeek + 6) % 7;
            Periodo(DateTime.Today.AddDays(-dias), DateTime.Today);
        }

        private void btnMes_Click(object sender, EventArgs e) =>
            Periodo(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today);

        private void btnMesPasado_Click(object sender, EventArgs e)
        {
            var inicio = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-1);
            Periodo(inicio, inicio.AddMonths(1).AddDays(-1));
        }

        private async Task CargarAsync()
        {
            if (_cargando || _cmbReporte.SelectedIndex < 0) return;
            int version = ++_version;
            var reporte = Reportes[_cmbReporte.SelectedIndex];
            DateTime desde = _desde.Value.Date, hasta = _hasta.Value.Date;
            _desde.Enabled = _hasta.Enabled = reporte.UsaPeriodo;
            try
            {
                var resumen = await _service.ResumenAsync(desde, hasta);
                var filas = await reporte.Cargar(_service, desde, hasta);
                if (version != _version || IsDisposed) return; // llegó otra consulta más nueva

                MostrarResumen(resumen);
                reporteDataGridView.DataSource = filas;
                lblConteo.Text = reporte.Pie(filas);
                string periodo = desde == hasta ? desde.ToString("dddd dd/MM/yyyy", Cultura) : $"del {desde.ToString("dd/MM/yyyy", Cultura)} al {hasta.ToString("dd/MM/yyyy", Cultura)}";
                encabezado.Subtitulo = reporte.UsaPeriodo ? $"{reporte.Nombre}, {periodo}." : $"{reporte.Nombre}. Las tarjetas son del período {periodo}.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo cargar el reporte: {ex.GetBaseException().Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarResumen(ResumenReporte r)
        {
            _kpiVendido.Mostrar($"RD$ {r.Vendido:N2}", r.Descuentos > 0 ? $"ITBIS RD$ {r.Itbis:N2} · descuentos RD$ {r.Descuentos:N2}" : $"ITBIS incluido: RD$ {r.Itbis:N2}");
            _kpiGanancia.Mostrar($"RD$ {r.Ganancia:N2}", $"Margen {r.Margen:0.0}% sobre la venta sin ITBIS", r.Ganancia < 0 ? Tema.Rojo : null);
            _kpiVentas.Mostrar(r.Ventas.ToString("N0"), $"Ticket promedio RD$ {r.TicketPromedio:N2}");
            _kpiDevoluciones.Mostrar($"RD$ {r.Devuelto:N2}", r.Devoluciones == 1 ? "1 devolución" : $"{r.Devoluciones} devoluciones");
            _kpiFiado.Mostrar($"RD$ {r.FiadoNuevo:N2}", $"Nuevo · abonos RD$ {r.Abonos:N2}");
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (_cmbReporte.SelectedIndex < 0 || reporteDataGridView.DataSource is not IList filas || filas.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar en este reporte.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var reporte = Reportes[_cmbReporte.SelectedIndex];
            var propiedades = reporte.Columnas.Select(c => filas[0]!.GetType().GetProperty(c.Propiedad)).ToArray();
            string nombre = reporte.UsaPeriodo
                ? $"{reporte.Nombre} {_desde.Value:yyyy-MM-dd} a {_hasta.Value:yyyy-MM-dd}"
                : reporte.Nombre.Replace(" (hoy)", "");
            ArchivoUI.Exportar(this, nombre.Replace("/", "-"), reporte.Nombre.Length > 31 ? reporte.Nombre[..31] : reporte.Nombre,
                reporte.Columnas.Select(c => c.Titulo).ToList(),
                filas.Cast<object>().Select(f => propiedades.Select(p => p?.GetValue(f)).ToArray()));
        }
    }
}
