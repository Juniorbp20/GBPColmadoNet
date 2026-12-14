namespace GBPColmadoNet.UI.Forms.LoginForm
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlLogo = new Panel();
            lblLema = new Label();
            lblMarca = new Label();
            picLogo = new PictureBox();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblContrasena = new Label();
            txtContrasena = new TextBox();
            chkMostrar = new CheckBox();
            lblBloqMayus = new Label();
            btnIngresar = new Button();
            lblMensaje = new Label();
            timerBloqueo = new System.Windows.Forms.Timer(components);
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            //
            // pnlLogo
            //
            pnlLogo.BackColor = Color.FromArgb(13, 148, 136);
            pnlLogo.Controls.Add(lblLema);
            pnlLogo.Controls.Add(lblMarca);
            pnlLogo.Controls.Add(picLogo);
            pnlLogo.Dock = DockStyle.Left;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(300, 460);
            pnlLogo.TabIndex = 0;
            //
            // lblLema
            //
            lblLema.BackColor = Color.Transparent;
            lblLema.Font = new Font("Segoe UI", 10F);
            lblLema.ForeColor = Color.FromArgb(204, 251, 241);
            lblLema.Location = new Point(24, 300);
            lblLema.Name = "lblLema";
            lblLema.Size = new Size(252, 48);
            lblLema.TabIndex = 2;
            lblLema.Text = "Ventas, inventario y caja en un solo lugar.";
            lblLema.TextAlign = ContentAlignment.TopCenter;
            //
            // lblMarca
            //
            lblMarca.AutoEllipsis = true;
            lblMarca.BackColor = Color.Transparent;
            lblMarca.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblMarca.ForeColor = Color.White;
            lblMarca.Location = new Point(24, 236);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(252, 60);
            lblMarca.TabIndex = 1;
            lblMarca.Text = "GBP Colmado";
            lblMarca.TextAlign = ContentAlignment.BottomCenter;
            //
            // picLogo
            //
            picLogo.BackColor = Color.Transparent;
            picLogo.Location = new Point(86, 90);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(128, 128);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            //
            // lblTitulo
            //
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitulo.Location = new Point(356, 60);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(348, 44);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Iniciar sesión";
            //
            // lblSubtitulo
            //
            lblSubtitulo.Font = new Font("Segoe UI", 10F);
            lblSubtitulo.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitulo.Location = new Point(358, 106);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(346, 22);
            lblSubtitulo.TabIndex = 2;
            lblSubtitulo.Text = "Ingresa tus credenciales para continuar.";
            //
            // lblUsuario
            //
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.FromArgb(15, 23, 42);
            lblUsuario.Location = new Point(356, 154);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.TabIndex = 3;
            lblUsuario.Text = "Usuario";
            //
            // txtUsuario
            //
            txtUsuario.Font = new Font("Segoe UI", 12F);
            txtUsuario.Location = new Point(358, 178);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(346, 29);
            txtUsuario.TabIndex = 4;
            //
            // lblContrasena
            //
            lblContrasena.AutoSize = true;
            lblContrasena.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblContrasena.ForeColor = Color.FromArgb(15, 23, 42);
            lblContrasena.Location = new Point(356, 224);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.TabIndex = 5;
            lblContrasena.Text = "Contraseña";
            //
            // txtContrasena
            //
            txtContrasena.Font = new Font("Segoe UI", 12F);
            txtContrasena.Location = new Point(358, 248);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(346, 29);
            txtContrasena.TabIndex = 6;
            txtContrasena.UseSystemPasswordChar = true;
            txtContrasena.KeyUp += txtContrasena_KeyUp;
            txtContrasena.Enter += txtContrasena_Enter;
            txtContrasena.Leave += txtContrasena_Leave;
            //
            // chkMostrar
            //
            chkMostrar.AutoSize = true;
            chkMostrar.Font = new Font("Segoe UI", 9F);
            chkMostrar.ForeColor = Color.FromArgb(100, 116, 139);
            chkMostrar.Location = new Point(358, 286);
            chkMostrar.Name = "chkMostrar";
            chkMostrar.TabIndex = 7;
            chkMostrar.Text = "Mostrar contraseña";
            chkMostrar.UseVisualStyleBackColor = true;
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;
            //
            // lblBloqMayus
            //
            lblBloqMayus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBloqMayus.ForeColor = Color.FromArgb(217, 119, 6);
            lblBloqMayus.Location = new Point(530, 287);
            lblBloqMayus.Name = "lblBloqMayus";
            lblBloqMayus.Size = new Size(174, 18);
            lblBloqMayus.TabIndex = 8;
            lblBloqMayus.Text = "Bloq Mayús activado";
            lblBloqMayus.TextAlign = ContentAlignment.MiddleRight;
            lblBloqMayus.Visible = false;
            //
            // btnIngresar
            //
            btnIngresar.BackColor = Color.Teal;
            btnIngresar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Location = new Point(358, 322);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(346, 44);
            btnIngresar.TabIndex = 9;
            btnIngresar.Text = "Iniciar sesión";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            //
            // lblMensaje
            //
            lblMensaje.Font = new Font("Segoe UI", 9.75F);
            lblMensaje.ForeColor = Color.FromArgb(220, 38, 38);
            lblMensaje.Location = new Point(358, 378);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(346, 44);
            lblMensaje.TabIndex = 10;
            //
            // timerBloqueo
            //
            timerBloqueo.Interval = 1000;
            timerBloqueo.Tick += timerBloqueo_Tick;
            //
            // LoginForm
            //
            AcceptButton = btnIngresar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(760, 460);
            Controls.Add(lblMensaje);
            Controls.Add(btnIngresar);
            Controls.Add(lblBloqMayus);
            Controls.Add(chkMostrar);
            Controls.Add(txtContrasena);
            Controls.Add(lblContrasena);
            Controls.Add(txtUsuario);
            Controls.Add(lblUsuario);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Controls.Add(pnlLogo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Iniciar sesión";
            pnlLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblLema;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblContrasena;
        private System.Windows.Forms.TextBox txtContrasena;
        private System.Windows.Forms.CheckBox chkMostrar;
        private System.Windows.Forms.Label lblBloqMayus;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.Timer timerBloqueo;
    }
}
