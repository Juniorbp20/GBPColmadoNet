namespace GBPColmadoNet.UI.Forms.Inventario.Devoluciones
{
    partial class DevolucionesForm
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
            lblVenta = new Label();
            cmbVenta = new ComboBox();
            lblProducto = new Label();
            dgvProductosVenta = new DataGridView();
            lblCantidad = new Label();
            numericCantidad = new NumericUpDown();
            lblAccion = new Label();
            cmbAccion = new ComboBox();
            lblMotivo = new Label();
            txtMotivo = new TextBox();
            lblInfoMonto = new Label();
            barraAcciones = new GBPColmadoNet.UI.Forms.Controles.BarraAcciones();
            btnGuardar = new Button();
            btnCancelar = new Button();
            encabezado = new GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario();
            errorProviderDevolucion = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)dgvProductosVenta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderDevolucion).BeginInit();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // lblVenta
            // 
            lblVenta.AutoSize = true;
            lblVenta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVenta.ForeColor = Color.FromArgb(15, 23, 42);
            lblVenta.Location = new Point(22, 94);
            lblVenta.Name = "lblVenta";
            lblVenta.TabIndex = 0;
            lblVenta.Text = "Venta";
            // 
            // cmbVenta
            // 
            cmbVenta.Font = new Font("Segoe UI", 10F);
            cmbVenta.Location = new Point(24, 116);
            cmbVenta.Name = "cmbVenta";
            cmbVenta.Size = new Size(592, 27);
            cmbVenta.TabIndex = 1;
            cmbVenta.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVenta.SelectedIndexChanged += cmbVenta_SelectedIndexChanged;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProducto.ForeColor = Color.FromArgb(15, 23, 42);
            lblProducto.Location = new Point(22, 157);
            lblProducto.Name = "lblProducto";
            lblProducto.TabIndex = 2;
            lblProducto.Text = "Productos de la venta";
            // 
            // dgvProductosVenta
            // 
            dgvProductosVenta.Location = new Point(24, 179);
            dgvProductosVenta.Name = "dgvProductosVenta";
            dgvProductosVenta.Size = new Size(592, 150);
            dgvProductosVenta.TabIndex = 3;
            dgvProductosVenta.AllowUserToAddRows = false;
            dgvProductosVenta.AllowUserToDeleteRows = false;
            dgvProductosVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductosVenta.ReadOnly = true;
            dgvProductosVenta.RowHeadersVisible = false;
            dgvProductosVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductosVenta.MultiSelect = false;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCantidad.ForeColor = Color.FromArgb(15, 23, 42);
            lblCantidad.Location = new Point(22, 343);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.TabIndex = 4;
            lblCantidad.Text = "Cantidad";
            // 
            // numericCantidad
            // 
            numericCantidad.Font = new Font("Segoe UI", 10F);
            numericCantidad.Location = new Point(24, 365);
            numericCantidad.Name = "numericCantidad";
            numericCantidad.Size = new Size(187, 27);
            numericCantidad.TabIndex = 5;
            numericCantidad.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericCantidad.TextAlign = HorizontalAlignment.Right;
            // 
            // lblAccion
            // 
            lblAccion.AutoSize = true;
            lblAccion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAccion.ForeColor = Color.FromArgb(15, 23, 42);
            lblAccion.Location = new Point(225, 343);
            lblAccion.Name = "lblAccion";
            lblAccion.TabIndex = 6;
            lblAccion.Text = "Destino del inventario";
            // 
            // cmbAccion
            // 
            cmbAccion.Font = new Font("Segoe UI", 10F);
            cmbAccion.Location = new Point(227, 365);
            cmbAccion.Name = "cmbAccion";
            cmbAccion.Size = new Size(389, 27);
            cmbAccion.TabIndex = 7;
            cmbAccion.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // lblMotivo
            // 
            lblMotivo.AutoSize = true;
            lblMotivo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMotivo.ForeColor = Color.FromArgb(15, 23, 42);
            lblMotivo.Location = new Point(22, 406);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.TabIndex = 8;
            lblMotivo.Text = "Motivo";
            // 
            // txtMotivo
            // 
            txtMotivo.Font = new Font("Segoe UI", 10F);
            txtMotivo.Location = new Point(24, 428);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(592, 56);
            txtMotivo.TabIndex = 9;
            txtMotivo.Multiline = true;
            // 
            // lblInfoMonto
            // 
            lblInfoMonto.ForeColor = Color.DimGray;
            lblInfoMonto.TextAlign = ContentAlignment.MiddleLeft;
            lblInfoMonto.Location = new Point(24, 498);
            lblInfoMonto.Name = "lblInfoMonto";
            lblInfoMonto.Size = new Size(592, 24);
            lblInfoMonto.TabIndex = 10;
            lblInfoMonto.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            // 
            // barraAcciones
            // 
            barraAcciones.Controls.Add(btnGuardar);
            barraAcciones.Controls.Add(btnCancelar);
            barraAcciones.Dock = DockStyle.Bottom;
            barraAcciones.FlowDirection = FlowDirection.RightToLeft;
            barraAcciones.Location = new Point(0, 540);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Padding = new Padding(16, 14, 16, 14);
            barraAcciones.Size = new Size(640, 68);
            barraAcciones.TabIndex = 11;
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
            encabezado.Size = new Size(640, 76);
            encabezado.Subtitulo = "Elige la venta, el producto y qué hacer con la mercancía.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Registrar devolución";
            // 
            // errorProviderDevolucion
            // 
            errorProviderDevolucion.ContainerControl = this;
            // 
            // DevolucionesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(640, 608);
            Controls.Add(lblInfoMonto);
            Controls.Add(txtMotivo);
            Controls.Add(lblMotivo);
            Controls.Add(cmbAccion);
            Controls.Add(lblAccion);
            Controls.Add(numericCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(dgvProductosVenta);
            Controls.Add(lblProducto);
            Controls.Add(cmbVenta);
            Controls.Add(lblVenta);
            Controls.Add(barraAcciones);
            Controls.Add(encabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DevolucionesForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registrar devolución";
            Load += DevolucionesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProductosVenta).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderDevolucion).EndInit();
            barraAcciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblVenta;
        private System.Windows.Forms.ComboBox cmbVenta;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.DataGridView dgvProductosVenta;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown numericCantidad;
        private System.Windows.Forms.Label lblAccion;
        private System.Windows.Forms.ComboBox cmbAccion;
        private System.Windows.Forms.Label lblMotivo;
        private System.Windows.Forms.TextBox txtMotivo;
        private System.Windows.Forms.Label lblInfoMonto;
        private GBPColmadoNet.UI.Forms.Controles.BarraAcciones barraAcciones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.ErrorProvider errorProviderDevolucion;
    }
}
