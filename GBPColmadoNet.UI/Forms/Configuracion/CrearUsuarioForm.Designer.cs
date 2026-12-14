namespace GBPColmadoNet.UI.Forms.Configuracion
{
    partial class CrearUsuarioForm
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
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            lblRol = new Label();
            cmbRol = new ComboBox();
            barraAcciones = new GBPColmadoNet.UI.Forms.Controles.BarraAcciones();
            btnGuardar = new Button();
            btnCancelar = new Button();
            encabezado = new GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(15, 23, 42);
            lblUsername.Location = new Point(22, 94);
            lblUsername.Name = "lblUsername";
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Nombre de usuario";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(24, 116);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(392, 27);
            txtUsername.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(15, 23, 42);
            lblPassword.Location = new Point(22, 157);
            lblPassword.Name = "lblPassword";
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Contraseña";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(24, 179);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(392, 27);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblConfirmPassword.ForeColor = Color.FromArgb(15, 23, 42);
            lblConfirmPassword.Location = new Point(22, 220);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.TabIndex = 4;
            lblConfirmPassword.Text = "Confirmar contraseña";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 10F);
            txtConfirmPassword.Location = new Point(24, 242);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(392, 27);
            txtConfirmPassword.TabIndex = 5;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRol.ForeColor = Color.FromArgb(15, 23, 42);
            lblRol.Location = new Point(22, 283);
            lblRol.Name = "lblRol";
            lblRol.TabIndex = 6;
            lblRol.Text = "Rol";
            // 
            // cmbRol
            // 
            cmbRol.Font = new Font("Segoe UI", 10F);
            cmbRol.Location = new Point(24, 305);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(392, 27);
            cmbRol.TabIndex = 7;
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.Items.AddRange(new object[] { "Admin", "Cajero" });
            // 
            // barraAcciones
            // 
            barraAcciones.Controls.Add(btnGuardar);
            barraAcciones.Controls.Add(btnCancelar);
            barraAcciones.Dock = DockStyle.Bottom;
            barraAcciones.FlowDirection = FlowDirection.RightToLeft;
            barraAcciones.Location = new Point(0, 350);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Padding = new Padding(16, 14, 16, 14);
            barraAcciones.Size = new Size(440, 68);
            barraAcciones.TabIndex = 8;
            barraAcciones.WrapContents = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.Teal;
            btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 40);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 10F);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 40);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(440, 76);
            encabezado.Subtitulo = "Acceso al sistema y su rol.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Nuevo usuario";
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // CrearUsuarioForm
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(440, 418);
            Controls.Add(cmbRol);
            Controls.Add(lblRol);
            Controls.Add(txtConfirmPassword);
            Controls.Add(lblConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(barraAcciones);
            Controls.Add(encabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CrearUsuarioForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Usuario";
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            barraAcciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cmbRol;
        private GBPColmadoNet.UI.Forms.Controles.BarraAcciones barraAcciones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
