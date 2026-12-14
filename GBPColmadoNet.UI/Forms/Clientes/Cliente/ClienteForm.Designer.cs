namespace GBPColmadoNet.UI.Forms.Clientes
{
    partial class ClienteForm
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
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblActivo = new Label();
            chkActivo = new CheckBox();
            barraAcciones = new GBPColmadoNet.UI.Forms.Controles.BarraAcciones();
            btnGuardar = new Button();
            btnCancelar = new Button();
            encabezado = new GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario();
            errorProviderCliente = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProviderCliente).BeginInit();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombre.ForeColor = Color.FromArgb(15, 23, 42);
            lblNombre.Location = new Point(22, 94);
            lblNombre.Name = "lblNombre";
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.Location = new Point(24, 116);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(472, 27);
            txtNombre.TabIndex = 1;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTelefono.ForeColor = Color.FromArgb(15, 23, 42);
            lblTelefono.Location = new Point(22, 157);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.TabIndex = 2;
            lblTelefono.Text = "Teléfono";
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Segoe UI", 10F);
            txtTelefono.Location = new Point(24, 179);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(228, 27);
            txtTelefono.TabIndex = 3;
            // 
            // lblActivo
            // 
            lblActivo.AutoSize = true;
            lblActivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblActivo.ForeColor = Color.FromArgb(15, 23, 42);
            lblActivo.Location = new Point(266, 157);
            lblActivo.Name = "lblActivo";
            lblActivo.TabIndex = 4;
            lblActivo.Text = "Estado";
            // 
            // chkActivo
            // 
            chkActivo.Font = new Font("Segoe UI", 9.75F);
            chkActivo.UseVisualStyleBackColor = true;
            chkActivo.Location = new Point(268, 180);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(228, 24);
            chkActivo.TabIndex = 5;
            chkActivo.Text = "Cliente activo";
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            // 
            // barraAcciones
            // 
            barraAcciones.Controls.Add(btnGuardar);
            barraAcciones.Controls.Add(btnCancelar);
            barraAcciones.Dock = DockStyle.Bottom;
            barraAcciones.FlowDirection = FlowDirection.RightToLeft;
            barraAcciones.Location = new Point(0, 224);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Padding = new Padding(16, 14, 16, 14);
            barraAcciones.Size = new Size(520, 68);
            barraAcciones.TabIndex = 6;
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
            encabezado.Size = new Size(520, 76);
            encabezado.Subtitulo = "Datos del cliente para ventas a crédito.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Nuevo cliente";
            // 
            // errorProviderCliente
            // 
            errorProviderCliente.ContainerControl = this;
            // 
            // ClienteForm
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(520, 292);
            Controls.Add(chkActivo);
            Controls.Add(lblActivo);
            Controls.Add(txtTelefono);
            Controls.Add(lblTelefono);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(barraAcciones);
            Controls.Add(encabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ClienteForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cliente";
            ((System.ComponentModel.ISupportInitialize)errorProviderCliente).EndInit();
            barraAcciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblActivo;
        private System.Windows.Forms.CheckBox chkActivo;
        private GBPColmadoNet.UI.Forms.Controles.BarraAcciones barraAcciones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.ErrorProvider errorProviderCliente;
    }
}
