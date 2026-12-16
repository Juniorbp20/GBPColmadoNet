using GBPColmadoNet.Core.Services;
using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Forms.Controles;
using Microsoft.Extensions.DependencyInjection;

namespace GBPColmadoNet.UI.Forms.Configuracion
{
    /// <summary>
    /// Rangos de comprobantes fiscales (NCF) autorizados por la DGII: registrar uno nuevo,
    /// ver cuántos quedan y dejar de usar uno.
    /// </summary>
    public sealed class SecuenciasNcfForm : Form
    {
        private readonly DataGridView _tabla = new();
        private readonly ComboBox _tipo = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
        private readonly NumericUpDown _desde = new() { Minimum = 1, Maximum = 99_999_999, Value = 1, Width = 120 };
        private readonly NumericUpDown _hasta = new() { Minimum = 1, Maximum = 99_999_999, Value = 500, Width = 120 };
        private readonly DateTimePicker _vence = new() { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Width = 140 };
        private readonly Label _avisos = new() { AutoSize = true, ForeColor = Tema.Ambar, MaximumSize = new Size(Tema.S(700), 0) };

        public SecuenciasNcfForm()
        {
            Text = "Comprobantes fiscales (NCF)";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(Tema.S(780), Tema.S(560));
            MinimumSize = Size;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.75F);
            ShowInTaskbar = false;
            MinimizeBox = false;

            foreach (var t in TiposNcf.Todos) _tipo.Items.Add($"{t} - {TiposNcf.Nombre(t)}");
            _tipo.SelectedIndex = 1; // B02, el más usado en un colmado
            _vence.Value = new DateTime(DateTime.Today.Year, 12, 31);

            var explicacion = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(Tema.S(720), 0),
                ForeColor = Tema.TextoTenue,
                Text = "Registre aquí los rangos que le autorizó la DGII. Al cobrar se elige el tipo de comprobante y el " +
                       "sistema pone el próximo número. B02 (consumo) es para el consumidor final; B01 (crédito fiscal) pide " +
                       "el RNC o la cédula y la razón social del cliente.",
            };

            var agregar = new Button { Text = "Registrar rango", AutoSize = true };
            Estilos.Boton(agregar, EstiloBoton.Primario);
            agregar.Click += async (_, _) => await AgregarAsync();

            var cambiar = new Button { Text = "Activar / desactivar", AutoSize = true };
            Estilos.Boton(cambiar, EstiloBoton.Secundario);
            cambiar.Click += async (_, _) => await CambiarActivaAsync();

            var cerrar = new Button { Text = "Cerrar", AutoSize = true, DialogResult = DialogResult.Cancel };
            Estilos.Boton(cerrar, EstiloBoton.Secundario);
            CancelButton = cerrar;

            var formulario = new FlowLayoutPanel { AutoSize = true, WrapContents = true, Dock = DockStyle.Top, Padding = new Padding(0, 6, 0, 6) };
            formulario.Controls.AddRange([
                Campo("Tipo", _tipo), Campo("Desde (número)", _desde), Campo("Hasta (número)", _hasta),
                Campo("Vence (desmarque si no vence)", _vence), Campo(" ", agregar),
            ]);

            _tabla.Dock = DockStyle.Fill;
            _tabla.ReadOnly = true;
            _tabla.AllowUserToAddRows = false;
            _tabla.AllowUserToDeleteRows = false;
            _tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _tabla.MultiSelect = false;
            _tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _tabla.RowHeadersVisible = false;
            Estilos.Tabla(_tabla);

            var abajo = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0) };
            abajo.Controls.AddRange([cerrar, cambiar]);

            var raiz = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(Tema.S(16)), ColumnCount = 1 };
            raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            raiz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            raiz.Controls.Add(explicacion, 0, 0);
            raiz.Controls.Add(formulario, 0, 1);
            raiz.Controls.Add(_avisos, 0, 2);
            raiz.Controls.Add(_tabla, 0, 3);
            raiz.Controls.Add(abajo, 0, 4);
            Controls.Add(raiz);

            Load += async (_, _) => await CargarAsync();
        }

        private static Control Campo(string titulo, Control control)
        {
            var p = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false, Margin = new Padding(0, 0, 12, 0) };
            p.Controls.Add(new Label { Text = titulo, AutoSize = true, ForeColor = Tema.TextoTenue });
            p.Controls.Add(control);
            return p;
        }

        private static NcfService Servicio() => Program.ServiceProvider.GetRequiredService<NcfService>();

        private async Task CargarAsync()
        {
            try
            {
                var ncf = Servicio();
                var lista = await ncf.ListarAsync();
                _tabla.DataSource = lista.Select(s => new
                {
                    s.SecuenciaNcfId,
                    s.Tipo,
                    Rango = $"{TiposNcf.Formatear(s.Tipo, s.Desde)} a {TiposNcf.Formatear(s.Tipo, s.Hasta)}",
                    Proximo = s.Restantes > 0 ? TiposNcf.Formatear(s.Tipo, s.Siguiente) : "—",
                    Quedan = s.Restantes,
                    Vence = s.Vence?.ToString("dd/MM/yyyy") ?? "No vence",
                    Estado = !s.Activa ? "Desactivada" : s.Usable ? "En uso" : "No se puede usar",
                    Aviso = s.Aviso ?? "",
                }).ToList();
                if (_tabla.Columns["SecuenciaNcfId"] is { } id) id.Visible = false;
                if (_tabla.Columns["Proximo"] is { } prox) prox.HeaderText = "Próximo";
                var avisos = await ncf.AvisosAsync();
                _avisos.Text = avisos.Count == 0 ? "" : "⚠ " + string.Join("   ⚠ ", avisos);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"No se pudieron cargar los comprobantes: {ex.GetBaseException().Message}", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task AgregarAsync()
        {
            string tipo = TiposNcf.Todos[_tipo.SelectedIndex];
            DateTime? vence = _vence.Checked ? _vence.Value.Date : null;
            var error = await Servicio().AgregarAsync(tipo, (long)_desde.Value, (long)_hasta.Value, vence);
            if (error != null)
            {
                MessageBox.Show(this, error, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await CargarAsync();
        }

        private async Task CambiarActivaAsync()
        {
            if (_tabla.CurrentRow?.Cells["SecuenciaNcfId"].Value is not int id) return;
            bool activa = _tabla.CurrentRow.Cells["Estado"].Value as string == "Desactivada";
            await Servicio().CambiarActivaAsync(id, activa);
            await CargarAsync();
        }
    }
}
