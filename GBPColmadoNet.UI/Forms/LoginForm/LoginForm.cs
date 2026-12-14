using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.UI.Forms.LoginForm
{
    public partial class LoginForm : FormularioBase
    {
        private readonly UsuarioServices _usuarioServices;
        private readonly ConfiguracionService _configuracionService;
        private int _intentosFallidos = 0;
        private int _tiempoRestante = 60;

        public LoginForm(UsuarioServices usuarioServices, ConfiguracionService configuracionService)
        {
            InitializeComponent();
            _usuarioServices = usuarioServices;
            _configuracionService = configuracionService;

            string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SystemLogo.png");
            if (File.Exists(logoPath))
            {
                try
                {
                    using (var fs = new FileStream(logoPath, FileMode.Open, FileAccess.Read))
                    {
                        picLogo.Image = Image.FromStream(fs);
                    }
                }
                catch { /* Ignorar si no se puede cargar */ }
            }

            // Sin logo propio se dibuja el icono de tienda, para que el panel no quede vacío.
            picLogo.Paint += PintarLogoPorDefecto;
        }

        private void PintarLogoPorDefecto(object? sender, PaintEventArgs e)
        {
            if (picLogo.Image != null) return;

            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var circulo = new Rectangle(0, 0, picLogo.Width - 1, picLogo.Height - 1);
            using (var fondo = new SolidBrush(Color.FromArgb(40, Color.White)))
                g.FillEllipse(fondo, circulo);
            using var fuente = new Font(Tema.FuenteIconos, picLogo.Height * 0.3f, GraphicsUnit.Pixel);
            TextRenderer.DrawText(g, Tema.Iconos.Tienda, fuente, circulo, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            txtUsuario.Focus();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            var config = await _configuracionService.ObtenerConfiguracionAsync();
            if (config != null && !string.IsNullOrWhiteSpace(config.NombreComercial))
            {
                lblMarca.Text = config.NombreComercial;
                this.Text = $"Iniciar sesión · {config.NombreComercial}";
            }
        }

        private async void btnIngresar_Click(object sender, EventArgs e)
        {
            string username = txtUsuario.Text.Trim();
            // Sin Trim(): CrearUsuarioForm guarda la contraseña tal cual, espacios incluidos.
            string password = txtContrasena.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMensaje.Text = "Por favor ingrese usuario y contraseña.";
                return;
            }

            btnIngresar.Enabled = false;
            var usuario = await _usuarioServices.AutenticarAsync(username, password);
            btnIngresar.Enabled = true;

            if (usuario != null)
            {
                SessionManager.Login(usuario);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }

            //Bloquea al login por 60 segundos si pierde 3 intentos
            else
            {
                _intentosFallidos++;
                lblMensaje.Text = $"Credenciales incorrectas. Intento {_intentosFallidos} de 3.";

                if (_intentosFallidos >= 3)
                {
                    BloquearLogin();
                }
            }
        }

        //Bloquea al login por 60 segundos
        private void BloquearLogin()
        {
            btnIngresar.Enabled = false;
            txtUsuario.Enabled = false;
            txtContrasena.Enabled = false;
            _tiempoRestante = 60;
            timerBloqueo.Start();
            ActualizarMensajeBloqueo();
        }

        private void timerBloqueo_Tick(object sender, EventArgs e)
        {
            _tiempoRestante--;

            if (_tiempoRestante <= 0)
            {
                timerBloqueo.Stop();
                _intentosFallidos = 0;
                btnIngresar.Enabled = true;
                txtUsuario.Enabled = true;
                txtContrasena.Enabled = true;
                lblMensaje.Text = "";
            }
            else
            {
                ActualizarMensajeBloqueo();
            }
        }

        private void ActualizarMensajeBloqueo()
        {
            lblMensaje.Text = $"Demasiados intentos. Espere {_tiempoRestante} segundos.";
        }

        private void chkMostrar_CheckedChanged(object? sender, EventArgs e)
        {
            txtContrasena.UseSystemPasswordChar = !chkMostrar.Checked;
        }

        private void txtContrasena_KeyUp(object? sender, KeyEventArgs e) => ActualizarAvisoMayusculas();

        private void txtContrasena_Enter(object? sender, EventArgs e) => ActualizarAvisoMayusculas();

        private void txtContrasena_Leave(object? sender, EventArgs e) => lblBloqMayus.Visible = false;

        private void ActualizarAvisoMayusculas()
        {
            lblBloqMayus.Visible = Control.IsKeyLocked(Keys.CapsLock);
        }
    }
}
