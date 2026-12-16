using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Forms.Controles;

namespace GBPColmadoNet.UI.Forms.Ventas
{
    /// <summary>
    /// Confirmación del cobro cuando el negocio emite comprobantes fiscales: el resumen de la venta
    /// y qué comprobante lleva (consumo, crédito fiscal con RNC, o ninguno).
    /// </summary>
    public sealed class ConfirmarVentaForm : Form
    {
        private readonly RadioButton _sinComprobante = new() { Text = "Sin comprobante", AutoSize = true };
        private readonly Dictionary<string, RadioButton> _tipos = new();
        private readonly TextBox _rnc = new() { Width = 200, PlaceholderText = "9 u 11 dígitos" };
        private readonly TextBox _razonSocial = new() { Width = 360 };
        private readonly Panel _datosCliente = new() { AutoSize = true };

        public string? TipoNcf { get; private set; }
        public string? RncCliente { get; private set; }
        public string? RazonSocial { get; private set; }

        public ConfirmarVentaForm(string resumen, IReadOnlyList<string> tiposDisponibles, string? razonSocialSugerida)
        {
            Text = "Confirmar venta";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);

            var raiz = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false, Padding = new Padding(Tema.S(18)) };
            raiz.Controls.Add(new Label { Text = resumen, AutoSize = true, Margin = new Padding(0, 0, 0, 12) });
            raiz.Controls.Add(new Label { Text = "Comprobante fiscal", AutoSize = true, Font = new Font(Font, FontStyle.Bold), ForeColor = Tema.Marca });

            // Siempre se pregunta. Un tipo sin números disponibles se ve, pero no se puede elegir.
            foreach (var t in TiposNcf.Todos.OrderByDescending(t => t)) // B02 primero
            {
                bool hay = tiposDisponibles.Contains(t);
                var opcion = new RadioButton
                {
                    Text = $"{TiposNcf.Nombre(t)} ({t})" + (hay ? "" : " - sin números disponibles"),
                    AutoSize = true, Tag = t, Enabled = hay,
                };
                opcion.CheckedChanged += (_, _) => ActualizarCampos();
                _tipos[t] = opcion;
                raiz.Controls.Add(opcion);
            }
            _sinComprobante.CheckedChanged += (_, _) => ActualizarCampos();
            raiz.Controls.Add(_sinComprobante);
            if (tiposDisponibles.Count == 0)
                raiz.Controls.Add(new Label
                {
                    AutoSize = true, MaximumSize = new Size(Tema.S(420), 0), ForeColor = Tema.Ambar, Margin = new Padding(0, 6, 0, 0),
                    Text = "⚠ No hay comprobantes disponibles (sin registrar, agotados o vencidos). Esta venta saldrá sin comprobante. " +
                           "Regístrelos en Configuración → Comprobantes fiscales.",
                });

            var campos = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Margin = new Padding(Tema.S(20), 4, 0, 0) };
            campos.Controls.Add(new Label { Text = "RNC o cédula:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            campos.Controls.Add(_rnc, 1, 0);
            campos.Controls.Add(new Label { Text = "Razón social:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            campos.Controls.Add(_razonSocial, 1, 1);
            _datosCliente.Controls.Add(campos);
            raiz.Controls.Add(_datosCliente);
            _razonSocial.Text = razonSocialSugerida ?? "";

            var aceptar = new Button { Text = "Cobrar", AutoSize = true };
            Estilos.Boton(aceptar, EstiloBoton.Primario);
            aceptar.Click += (_, _) => Aceptar();
            var cancelar = new Button { Text = "Cancelar", AutoSize = true, DialogResult = DialogResult.Cancel };
            Estilos.Boton(cancelar, EstiloBoton.Secundario);
            var botones = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, Margin = new Padding(0, 14, 0, 0) };
            botones.Controls.AddRange([aceptar, cancelar]);
            raiz.Controls.Add(botones);

            Controls.Add(raiz);
            AcceptButton = aceptar;
            CancelButton = cancelar;

            // Lo normal en un colmado: factura de consumo si hay números de B02.
            (_tipos.Values.Where(r => r.Enabled).OrderBy(r => (string)r.Tag! == TiposNcf.Consumo ? 0 : 1).FirstOrDefault() ?? _sinComprobante).Checked = true;
            ActualizarCampos();
        }

        private string? Elegido => _tipos.Values.FirstOrDefault(r => r.Checked)?.Tag as string;

        private void ActualizarCampos() => _datosCliente.Visible = Elegido == TiposNcf.CreditoFiscal;

        private void Aceptar()
        {
            var tipo = Elegido;
            if (tipo == TiposNcf.CreditoFiscal)
            {
                if (TiposNcf.RncValido(_rnc.Text) == null)
                {
                    MessageBox.Show(this, "Escriba el RNC (9 dígitos) o la cédula (11 dígitos) del cliente.", Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _rnc.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(_razonSocial.Text))
                {
                    MessageBox.Show(this, "Escriba la razón social (nombre del negocio o persona) del cliente.", Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _razonSocial.Focus();
                    return;
                }
                RncCliente = _rnc.Text;
                RazonSocial = _razonSocial.Text.Trim();
            }
            TipoNcf = tipo;
            DialogResult = DialogResult.OK;
        }
    }
}
