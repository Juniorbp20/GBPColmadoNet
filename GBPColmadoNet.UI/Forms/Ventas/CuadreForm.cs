using System;
using System.Linq;
using System.Windows.Forms;
using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GBPColmadoNet.UI.Forms.Ventas
{
    public partial class CuadreForm : FormularioBase
    {
        private readonly CierreCajaService _cierreCajaService;
        private readonly ColmadoContext _context;
        private CierresCaja? _cajaAbierta;

        public CuadreForm()
        {
            InitializeComponent();
            _cierreCajaService = Program.ServiceProvider.GetRequiredService<CierreCajaService>();
            _context = Program.ServiceProvider.GetRequiredService<ColmadoContext>();
            encabezado.Icono = Tema.Iconos.Calculadora;
        }

        private async void CuadreForm_Load(object sender, EventArgs e)
        {
            var currentUser = SessionManager.CurrentUser;
            if (currentUser == null)
            {
                MessageBox.Show("Sesión no válida.", "Error");
                this.Close();
                return;
            }

            _cajaAbierta = await _cierreCajaService.ObtenerCajaAbiertaAsync(currentUser.UsuarioId);
            
            if (_cajaAbierta == null)
            {
                MessageBox.Show("No hay una caja abierta para cuadrar.", "Información");
                this.Close();
                return;
            }

            // Calcular ventas en efectivo (sin CuentasPorCobrar vinculada)
            var ventasEfectivo = await _context.Ventas
                .Where(v => v.UsuarioId == currentUser.UsuarioId && v.Fecha >= _cajaAbierta.FechaApertura && !v.CuentasPorCobrars.Any())
                .SumAsync(v => v.TotalNeto + v.TotalItbis);

            // Calcular ventas a crédito (con CuentasPorCobrar)
            var ventasCredito = await _context.Ventas
                .Where(v => v.UsuarioId == currentUser.UsuarioId && v.Fecha >= _cajaAbierta.FechaApertura && v.CuentasPorCobrars.Any())
                .SumAsync(v => v.TotalNeto + v.TotalItbis);

            // Calcular abonos recibidos
            var abonos = await _context.Abonos
                .Where(a => a.UsuarioId == currentUser.UsuarioId && a.Fecha >= _cajaAbierta.FechaApertura)
                .SumAsync(a => a.Monto);

            encabezado.Subtitulo = $"Caja abierta el {_cajaAbierta.FechaApertura:dd/MM/yyyy} a las {_cajaAbierta.FechaApertura:hh:mm tt}.";
            lblMontoInicial.Text = _cajaAbierta.MontoInicial.ToString("N2");
            lblVentasEfectivo.Text = ventasEfectivo.ToString("N2");
            lblVentasCredito.Text = ventasCredito.ToString("N2");
            lblAbonosRecibidos.Text = abonos.ToString("N2");

            decimal esperado = _cajaAbierta.MontoInicial + ventasEfectivo + abonos;
            lblMontoEsperado.Text = esperado.ToString("N2");

            _cajaAbierta.VentasEfectivo = ventasEfectivo;
            _cajaAbierta.VentasCredito = ventasCredito;
            _cajaAbierta.AbonosRecibidos = abonos;
            _cajaAbierta.MontoFinalEsperado = esperado;
        }

        private void txtMontoReal_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtMontoReal.Text, out decimal real) && _cajaAbierta != null)
            {
                decimal diferencia = real - _cajaAbierta.MontoFinalEsperado;
                
                // Se muestra el valor absoluto; el título dice si sobra o falta.
                lblDiferencia.Text = Math.Abs(diferencia).ToString("N2");

                if (diferencia < 0)
                    MostrarDiferencia("Faltante", Tema.Rojo);
                else if (diferencia > 0)
                    MostrarDiferencia("Sobrante", Tema.Verde);
                else
                    MostrarDiferencia("Caja cuadrada", Tema.Marca);
            }
            else
            {
                lblDiferencia.Text = "0.00";
                MostrarDiferencia("Diferencia", Tema.Texto);
            }
        }

        private void MostrarDiferencia(string titulo, System.Drawing.Color color)
        {
            lblDiferenciaTitle.Text = titulo;
            lblDiferenciaTitle.ForeColor = color;
            lblDiferencia.ForeColor = color;
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_cajaAbierta == null) return;

            if (!decimal.TryParse(txtMontoReal.Text, out decimal real) || real < 0)
            {
                MessageBox.Show("Ingrese un monto real válido.", "Error");
                return;
            }

            _cajaAbierta.MontoRealEntregado = real;
            btnGuardar.Enabled = false;

            bool exito = await _cierreCajaService.CerrarCajaAsync(_cajaAbierta);
            
            btnGuardar.Enabled = true;

            if (exito)
            {
                // Respaldo automático al cerrar caja: si falla, se avisa pero el cierre ya quedó guardado.
                string avisoRespaldo;
                try
                {
                    UseWaitCursor = true;
                    var respaldo = await Program.ServiceProvider.GetRequiredService<RespaldoService>().RespaldarAsync();
                    avisoRespaldo = respaldo.Exito
                        ? "\n\nSe hizo un respaldo de la base de datos."
                        : $"\n\nATENCIÓN: no se pudo hacer el respaldo automático.\n{respaldo.Error}\nHágalo desde Configuración > Respaldar ahora.";
                }
                catch (Exception ex)
                {
                    avisoRespaldo = $"\n\nATENCIÓN: no se pudo hacer el respaldo automático ({ex.GetBaseException().Message}).";
                }
                finally
                {
                    UseWaitCursor = false;
                }

                MessageBox.Show("Cuadre de caja guardado con éxito. Sesión terminada." + avisoRespaldo, "Caja Cerrada", MessageBoxButtons.OK,
                    avisoRespaldo.Contains("ATENCIÓN") ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
                
                // Si el cuadre se guardó con éxito, forzamos el cierre de la app ya que la caja se cerró
                Application.Exit();
            }
            else
            {
                MessageBox.Show("Hubo un error al guardar el cuadre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
