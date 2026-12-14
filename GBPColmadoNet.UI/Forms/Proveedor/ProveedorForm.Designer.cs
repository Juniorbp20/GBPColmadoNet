namespace GBPColmadoNet.UI.Forms.Proveedor
{
    partial class ProveedorForm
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
            lblRnc = new Label();
            txtRnc = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            barraAcciones = new GBPColmadoNet.UI.Forms.Controles.BarraAcciones();
            btnGuardar = new Button();
            btnCancelar = new Button();
            encabezado = new GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario();
            errorProviderProveedor = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProviderProveedor).BeginInit();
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
            // lblRnc
            // 
            lblRnc.AutoSize = true;
            lblRnc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRnc.ForeColor = Color.FromArgb(15, 23, 42);
            lblRnc.Location = new Point(22, 157);
            lblRnc.Name = "lblRnc";
            lblRnc.TabIndex = 2;
            lblRnc.Text = "RNC";
            // 
            // txtRnc
            // 
            txtRnc.Font = new Font("Segoe UI", 10F);
            txtRnc.Location = new Point(24, 179);
            txtRnc.Name = "txtRnc";
            txtRnc.Size = new Size(228, 27);
            txtRnc.TabIndex = 3;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTelefono.ForeColor = Color.FromArgb(15, 23, 42);
            lblTelefono.Location = new Point(266, 157);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Teléfono";
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Segoe UI", 10F);
            txtTelefono.Location = new Point(268, 179);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(228, 27);
            txtTelefono.TabIndex = 5;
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
            encabezado.Subtitulo = "Datos del proveedor de mercancía.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Nuevo proveedor";
            // 
            // errorProviderProveedor
            // 
            errorProviderProveedor.ContainerControl = this;
            // 
            // ProveedorForm
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(520, 292);
            Controls.Add(txtTelefono);
            Controls.Add(lblTelefono);
            Controls.Add(txtRnc);
            Controls.Add(lblRnc);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(barraAcciones);
            Controls.Add(encabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProveedorForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Proveedor";
            ((System.ComponentModel.ISupportInitialize)errorProviderProveedor).EndInit();
            barraAcciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblRnc;
        private System.Windows.Forms.TextBox txtRnc;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private GBPColmadoNet.UI.Forms.Controles.BarraAcciones barraAcciones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.ErrorProvider errorProviderProveedor;
    }
}
