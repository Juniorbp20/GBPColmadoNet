using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Services;
using Microsoft.Extensions.DependencyInjection;
using static GBPColmadoNet.UI.Forms.Controles.Tema;

namespace GBPColmadoNet.UI.Forms
{
    /// <summary>
    /// Cubre la pantalla cuando el sistema lleva un rato sin usarse. Lo desbloquea el mismo usuario
    /// o un administrador con su contraseña. Las ventanas de detrás (una venta a medias, por ejemplo)
    /// quedan como estaban.
    /// </summary>
    public class BloqueoForm : Form
    {
        private readonly Usuario _usuario;
        private readonly TextBox _txtUsuario;
        private readonly TextBox _txtClave;
        private readonly Label _lblError;
        private readonly Button _btnDesbloquear;
        private bool _desbloqueado;

        public BloqueoForm(Usuario usuario, int minutos, Rectangle pantalla)
        {
            _usuario = usuario;

            Text = "Sistema bloqueado";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = pantalla;
            BackColor = MenuFondo;
            ShowInTaskbar = false;
            TopMost = true;
            KeyPreview = true;
            if (IconoApp != null) Icon = IconoApp;

            var tarjeta = new Panel { BackColor = Tarjeta, Size = new Size(S(400), S(350)) };
            var titulo = new Label
            {
                Text = "Sistema bloqueado",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Texto,
                AutoSize = false,
                Bounds = new Rectangle(S(28), S(24), S(344), S(36))
            };
            var detalle = new Label
            {
                Text = $"Pasaron {minutos} minuto(s) sin usar el sistema. Para seguir, escriba la " +
                       "contraseña de este usuario o la de un administrador.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = TextoTenue,
                AutoSize = false,
                Bounds = new Rectangle(S(28), S(62), S(344), S(64))
            };
            var lblUsuario = new Label
            {
                Text = "Usuario",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Texto,
                AutoSize = true,
                Location = new Point(S(26), S(134))
            };
            _txtUsuario = new TextBox
            {
                Text = usuario.Username,
                Font = new Font("Segoe UI", 11F),
                Bounds = new Rectangle(S(28), S(156), S(344), S(27))
            };
            var lblClave = new Label
            {
                Text = "Contraseña",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Texto,
                AutoSize = true,
                Location = new Point(S(26), S(194))
            };
            _txtClave = new TextBox
            {
                UseSystemPasswordChar = true,
                Font = new Font("Segoe UI", 11F),
                Bounds = new Rectangle(S(28), S(216), S(344), S(27))
            };
            _lblError = new Label
            {
                ForeColor = Rojo,
                Font = new Font("Segoe UI", 9F),
                AutoSize = false,
                Bounds = new Rectangle(S(28), S(248), S(344), S(22))
            };
            _btnDesbloquear = new Button
            {
                Text = "Desbloquear",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Marca,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Bounds = new Rectangle(S(28), S(278), S(344), S(42))
            };
            _btnDesbloquear.FlatAppearance.BorderSize = 0;
            _btnDesbloquear.Click += async (_, _) => await DesbloquearAsync();

            tarjeta.Controls.AddRange([titulo, detalle, lblUsuario, _txtUsuario, lblClave, _txtClave, _lblError, _btnDesbloquear]);
            Controls.Add(tarjeta);
            AcceptButton = _btnDesbloquear;

            Layout += (_, _) => tarjeta.Location = new Point(
                (ClientSize.Width - tarjeta.Width) / 2, (ClientSize.Height - tarjeta.Height) / 2);
            Shown += (_, _) => { Activate(); _txtClave.Focus(); };
        }

        private async Task DesbloquearAsync()
        {
            _btnDesbloquear.Enabled = false;
            _lblError.Text = "";
            try
            {
                var usuarios = Program.ServiceProvider.GetRequiredService<UsuarioServices>();
                var autenticado = await usuarios.AutenticarAsync(_txtUsuario.Text.Trim(), _txtClave.Text);
                if (PuedeDesbloquear(_usuario, autenticado))
                {
                    _desbloqueado = true;
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }
                _lblError.Text = autenticado == null
                    ? "Usuario o contraseña incorrectos."
                    : "Solo este usuario o un administrador pueden desbloquear.";
            }
            catch (Exception ex)
            {
                _lblError.Text = "No se pudo verificar: " + ex.GetBaseException().Message;
            }
            finally
            {
                if (!_desbloqueado)
                {
                    _btnDesbloquear.Enabled = true;
                    _txtClave.Clear();
                    _txtClave.Focus();
                }
            }
        }

        /// <summary>El que dejó la sesión abierta, o un administrador, puede seguir.</summary>
        public static bool PuedeDesbloquear(Usuario bloqueado, Usuario? autenticado) =>
            autenticado != null && (autenticado.UsuarioId == bloqueado.UsuarioId || autenticado.Rol == "Admin");

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Alt+F4 no lo quita; apagar Windows o cerrar el programa sí.
            if (!_desbloqueado && e.CloseReason == CloseReason.UserClosing) e.Cancel = true;
            base.OnFormClosing(e);
        }
    }
}
