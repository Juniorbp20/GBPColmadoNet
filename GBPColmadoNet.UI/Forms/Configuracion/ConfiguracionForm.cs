using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace GBPColmadoNet.UI.Forms.Configuracion
{
    public partial class ConfiguracionForm : GBPColmadoNet.UI.Forms.Controles.FormularioBase
    {
        private readonly ConfiguracionService _configService;
        private readonly RespaldoService _respaldoService;
        private ConfiguracionesNegocio? _configuracionActual;
        private string? _nuevaRutaLogo;

        private readonly ServidorApp _servidorApp;
        private bool _cargandoServidor;

        public ConfiguracionForm()
        {
            InitializeComponent();
            encabezado.Icono = GBPColmadoNet.UI.Forms.Controles.Tema.Iconos.Ajustes;
            _configService = Program.ServiceProvider.GetRequiredService<ConfiguracionService>();
            _respaldoService = Program.ServiceProvider.GetRequiredService<RespaldoService>();
            _servidorApp = new ServidorApp(Program.ConnectionString);
        }

        #region Servidor para la app Android

        private void CargarInicioAutomatico()
        {
            _cargandoServidor = true;
            try
            {
                var activo = _servidorApp.InicioAutomatico;
                chkInicioAutomatico.Checked = activo;
                // Si el programa cambió de carpeta o de base, el inicio de Windows apunta a lo nuevo.
                if (activo && _servidorApp.Instalado) _servidorApp.CambiarInicioAutomatico(true);
            }
            finally { _cargandoServidor = false; }

            if (!_servidorApp.Instalado)
            {
                chkInicioAutomatico.Enabled = false;
                btnEncenderServidor.Enabled = false;
                lblAyudaServidor.Text = "El servidor no está junto al programa (carpeta \"Api\"). Viene incluido en el instalador; " +
                    "si usa el código fuente, arránquelo con: dotnet run --project GBPColmadoNet.Api";
            }
        }

        private async Task MostrarEstadoServidorAsync()
        {
            lblEstadoServidor.Text = "Comprobando...";
            lblEstadoServidor.ForeColor = GBPColmadoNet.UI.Forms.Controles.Tema.TextoTenue;
            var encendido = await ServidorApp.EstaEncendidoAsync();
            if (IsDisposed) return;
            if (encendido)
            {
                var ips = ServidorApp.DireccionesLocales();
                var donde = ips.Count > 0 ? string.Join(", ", ips.Select(ip => $"{ip}:{ServidorApp.Puerto}")) : $"puerto {ServidorApp.Puerto}";
                lblEstadoServidor.Text = $"● Encendido en {donde}";
                lblEstadoServidor.ForeColor = GBPColmadoNet.UI.Forms.Controles.Tema.Verde;
                btnEncenderServidor.Enabled = false;
                btnEncenderServidor.Text = "Encendido";
            }
            else
            {
                lblEstadoServidor.Text = "● Apagado: la app del teléfono no puede conectarse.";
                lblEstadoServidor.ForeColor = GBPColmadoNet.UI.Forms.Controles.Tema.Rojo;
                btnEncenderServidor.Enabled = _servidorApp.Instalado;
                btnEncenderServidor.Text = "Encender ahora";
            }
        }

        private async void chkInicioAutomatico_CheckedChanged(object? sender, EventArgs e)
        {
            if (_cargandoServidor) return;
            try
            {
                _servidorApp.CambiarInicioAutomatico(chkInicioAutomatico.Checked);
                // Al activarlo también se enciende ya, sin esperar a reiniciar la PC.
                if (chkInicioAutomatico.Checked) await EncenderServidorAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo cambiar el inicio automático: {ex.GetBaseException().Message}", "Servidor para la app",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CargarInicioAutomatico();
            }
        }

        private async void btnEncenderServidor_Click(object? sender, EventArgs e) => await EncenderServidorAsync();

        private async Task EncenderServidorAsync()
        {
            btnEncenderServidor.Enabled = false;
            btnEncenderServidor.Text = "Encendiendo...";
            Cursor = Cursors.WaitCursor;
            try
            {
                if (!await _servidorApp.EncenderAsync())
                    MessageBox.Show("El servidor no respondió. Revise que SQL Server esté encendido y que el puerto 5080 " +
                        "no lo use otro programa.", "Servidor para la app", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo encender el servidor: {ex.GetBaseException().Message}", "Servidor para la app",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = Cursors.Default;
                if (!IsDisposed) await MostrarEstadoServidorAsync();
            }
        }

        private void btnFirewall_Click(object? sender, EventArgs e)
        {
            if (ServidorApp.PermitirEnFirewall())
                MessageBox.Show($"Listo: el puerto {ServidorApp.Puerto} quedó permitido en el Firewall para redes privadas.\n\n" +
                    "Si el teléfono aún no encuentra la PC, revise que la red Wi-Fi de la PC esté como \"Privada\" " +
                    "(Configuración → Red e Internet → Wi-Fi → su red → Tipo de perfil de red).",
                    "Servidor para la app", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("No se cambió el Firewall: hace falta aceptar el permiso de administrador de Windows.",
                    "Servidor para la app", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        #endregion

        #region Respaldo

        private async Task MostrarEstadoRespaldoAsync()
        {
            string carpeta = await _respaldoService.ObtenerCarpetaAsync();
            lblCarpetaRespaldos.Text = $"Carpeta: {carpeta}";
            new ToolTip().SetToolTip(lblCarpetaRespaldos, carpeta);

            var ultimo = await _respaldoService.UltimoRespaldoAsync();
            if (ultimo == null)
            {
                lblUltimoRespaldo.Text = "Todavía no hay respaldos en esta carpeta.";
                lblUltimoRespaldo.ForeColor = GBPColmadoNet.UI.Forms.Controles.Tema.Rojo;
                return;
            }
            int dias = (DateTime.Today - ultimo.LastWriteTime.Date).Days;
            lblUltimoRespaldo.Text = $"Último respaldo: {ultimo.LastWriteTime:dd/MM/yyyy hh:mm tt}" +
                                     (dias > 0 ? $" (hace {dias} día{(dias == 1 ? "" : "s")})" : " (hoy)");
            lblUltimoRespaldo.ForeColor = dias > 7 ? GBPColmadoNet.UI.Forms.Controles.Tema.Rojo : GBPColmadoNet.UI.Forms.Controles.Tema.TextoTenue;
        }

        private async void btnRespaldarAhora_Click(object? sender, EventArgs e)
        {
            btnRespaldarAhora.Enabled = false;
            btnRespaldarAhora.Text = "Respaldando…";
            UseWaitCursor = true;
            try
            {
                var resultado = await _respaldoService.RespaldarAsync();
                UseWaitCursor = false;
                if (resultado.Exito)
                    MessageBox.Show($"Respaldo guardado:\n{resultado.Archivo}\n\nCópielo de vez en cuando a una memoria USB o a la nube: " +
                                    "si se daña este equipo, el respaldo se pierde con él.",
                        "Respaldo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show($"No se pudo respaldar.\n\n{resultado.Error}", "Respaldo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                UseWaitCursor = false;
                MessageBox.Show($"No se pudo respaldar: {ex.GetBaseException().Message}", "Respaldo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
                btnRespaldarAhora.Text = "Respaldar ahora";
                btnRespaldarAhora.Enabled = true;
                await MostrarEstadoRespaldoAsync();
            }
        }

        private async void btnAbrirRespaldos_Click(object? sender, EventArgs e)
        {
            string carpeta = await _respaldoService.ObtenerCarpetaAsync();
            if (!Directory.Exists(carpeta))
            {
                MessageBox.Show("La carpeta todavía no existe: se crea con el primer respaldo.", "Respaldo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe", $"\"{carpeta}\"") { UseShellExecute = true });
        }

        private async void btnCarpetaRespaldos_Click(object? sender, EventArgs e)
        {
            using var dialogo = new FolderBrowserDialog
            {
                Description = "Carpeta para los respaldos (puede ser una memoria USB)",
                UseDescriptionForTitle = true,
                SelectedPath = await _respaldoService.ObtenerCarpetaAsync(),
            };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                await _respaldoService.CambiarCarpetaAsync(dialogo.SelectedPath);
                if (_configuracionActual != null)
                    _configuracionActual.CarpetaRespaldos = dialogo.SelectedPath == RespaldoService.CarpetaPredeterminada ? null : dialogo.SelectedPath;
                await MostrarEstadoRespaldoAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Respaldo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        private async void ConfiguracionForm_Load(object sender, EventArgs e)
        {
            CargarImpresoras();

            // Cargar logo si existe
            picLogoPreview.Image = LogoNegocio.Cargar();

            _configuracionActual = await _configService.ObtenerConfiguracionAsync();
            try { await MostrarEstadoRespaldoAsync(); }
            catch (Exception ex) { lblUltimoRespaldo.Text = $"No se pudo leer la carpeta de respaldos: {ex.GetBaseException().Message}"; }

            try { CargarInicioAutomatico(); }
            catch (Exception ex) { lblAyudaServidor.Text = $"No se pudo leer el inicio automático: {ex.GetBaseException().Message}"; }
            _ = MostrarEstadoServidorAsync();

            if (_configuracionActual != null)
            {
                txtNombreComercial.Text = _configuracionActual.NombreComercial;
                txtRnc.Text = _configuracionActual.Rnc;
                txtDireccion.Text = _configuracionActual.Direccion;
                txtCiudadProvincia.Text = _configuracionActual.CiudadProvincia;
                txtTelefono.Text = _configuracionActual.Telefono;
                txtCorreo.Text = _configuracionActual.Correo;
                txtDescripcion.Text = _configuracionActual.Descripcion;
                txtMensajeTicket.Text = _configuracionActual.MensajeTicket;
                numMargenGanancia.Value = _configuracionActual.MargenGananciaDefecto;
                numMinutosBloqueo.Value = Math.Clamp(_configuracionActual.MinutosBloqueo, (int)numMinutosBloqueo.Minimum, (int)numMinutosBloqueo.Maximum);

                if (!string.IsNullOrEmpty(_configuracionActual.ImpresoraPredeterminada) &&
                    cmbImpresora.Items.Contains(_configuracionActual.ImpresoraPredeterminada))
                {
                    cmbImpresora.SelectedItem = _configuracionActual.ImpresoraPredeterminada;
                }
            }

            var currentUser = SessionManager.CurrentUser;
            if (currentUser != null && currentUser.Rol == "Admin")
            {
                grpUsuarios.Visible = true;
            }
            else
            {
                grpUsuarios.Visible = false;
            }
        }

        private void CargarImpresoras()
        {
            cmbImpresora.Items.Clear();
            foreach (string printer in PrinterSettings.InstalledPrinters)
            {
                cmbImpresora.Items.Add(printer);
            }

            if (cmbImpresora.Items.Count > 0)
            {
                cmbImpresora.SelectedIndex = 0;
            }
        }

        private void btnSeleccionarLogo_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "Seleccionar Logo del Sistema";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _nuevaRutaLogo = ofd.FileName;
                    try
                    {
                        using (var fs = new FileStream(_nuevaRutaLogo, FileMode.Open, FileAccess.Read))
                        {
                            var tempImage = Image.FromStream(fs);
                            picLogoPreview.Image?.Dispose(); // Liberar la imagen anterior si existe
                            picLogoPreview.Image = tempImage;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudo cargar la imagen: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreComercial.Text))
            {
                MessageBox.Show("El Nombre Comercial es requerido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_configuracionActual == null)
            {
                _configuracionActual = new ConfiguracionesNegocio { Id = 1 };
            }

            _configuracionActual.NombreComercial = txtNombreComercial.Text;
            _configuracionActual.Rnc = txtRnc.Text;
            _configuracionActual.Direccion = txtDireccion.Text;
            _configuracionActual.CiudadProvincia = txtCiudadProvincia.Text;
            _configuracionActual.Telefono = txtTelefono.Text;
            _configuracionActual.Correo = txtCorreo.Text;
            _configuracionActual.Descripcion = txtDescripcion.Text;
            _configuracionActual.MensajeTicket = txtMensajeTicket.Text;
            _configuracionActual.MargenGananciaDefecto = numMargenGanancia.Value;
            _configuracionActual.MinutosBloqueo = (int)numMinutosBloqueo.Value;

            if (cmbImpresora.SelectedItem != null)
            {
                _configuracionActual.ImpresoraPredeterminada = cmbImpresora.SelectedItem.ToString();
            }

            btnGuardar.Enabled = false;

            bool guardado = await _configService.GuardarConfiguracionAsync(_configuracionActual);

            btnGuardar.Enabled = true;

            if (guardado)
            {
                // Guardar logo si se seleccionó uno nuevo
                if (!string.IsNullOrEmpty(_nuevaRutaLogo) && File.Exists(_nuevaRutaLogo))
                {
                    try
                    {
                        LogoNegocio.Guardar(_nuevaRutaLogo);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Configuración guardada, pero ocurrió un error al guardar el logo: " + ex.Message, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                MessageBox.Show("Configuración guardada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Ocurrió un error al intentar guardar la configuración:\n\n" + _configService.UltimoError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCrearUsuario_Click_1(object sender, EventArgs e)
        {
            var crearUsuarioForm = Program.ServiceProvider.GetRequiredService<CrearUsuarioForm>();
            crearUsuarioForm.UsuarioIdAEditar = null;
            crearUsuarioForm.ShowDialog();
        }

        private void btnComprobantes_Click(object? sender, EventArgs e)
        {
            using var form = new GBPColmadoNet.UI.Forms.Configuracion.SecuenciasNcfForm();
            form.ShowDialog(this);
        }

        private void btnVerUsuarios_Click(object sender, EventArgs e)
        {
            var listForm = Program.ServiceProvider.GetRequiredService<UsuarioListForm>();
            listForm.ShowDialog();
        }
    }
}
