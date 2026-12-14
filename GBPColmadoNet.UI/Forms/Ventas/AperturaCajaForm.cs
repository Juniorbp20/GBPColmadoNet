using System;
using System.Windows.Forms;
using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.UI.Forms.Ventas
{
    public partial class AperturaCajaForm : FormularioBase
    {
        private const string TextoAyuda = "Cuenta el efectivo de la gaveta antes de empezar a vender.";

        private readonly CierreCajaService _cierreCajaService;

        public AperturaCajaForm(CierreCajaService cierreCajaService)
        {
            InitializeComponent();
            _cierreCajaService = cierreCajaService;

            encabezado.Icono = Tema.Iconos.Dinero;
            var usuario = SessionManager.CurrentUser?.Username;
            if (!string.IsNullOrWhiteSpace(usuario))
                encabezado.Subtitulo = $"Hola, {usuario}. Indica el efectivo con que empieza el turno.";
        }

        private async void btnAbrirCaja_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtMontoInicial.Text, out decimal montoInicial) || montoInicial < 0)
            {
                MostrarMensaje("Ingrese un monto válido (0 o mayor).", error: true);
                txtMontoInicial.Focus();
                txtMontoInicial.SelectAll();
                return;
            }

            var nuevaCaja = new CierresCaja
            {
                UsuarioId = SessionManager.CurrentUser!.UsuarioId,
                FechaApertura = DateTime.Now,
                MontoInicial = montoInicial,
                Estado = EstadosCaja.Abierta
            };

            btnAbrirCaja.Enabled = false;
            bool exito = await _cierreCajaService.Guardar(nuevaCaja);
            btnAbrirCaja.Enabled = true;

            if (exito)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Error al abrir la caja.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtMontoInicial_TextChanged(object? sender, EventArgs e)
        {
            MostrarMensaje(TextoAyuda, error: false);
        }

        private void MostrarMensaje(string texto, bool error)
        {
            lblMensaje.Text = texto;
            lblMensaje.ForeColor = error ? Tema.Rojo : Tema.TextoTenue;
        }
    }
}
