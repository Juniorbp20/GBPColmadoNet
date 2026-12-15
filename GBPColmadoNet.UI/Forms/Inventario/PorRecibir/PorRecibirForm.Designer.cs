namespace GBPColmadoNet.UI.Forms.Inventario.PorRecibir
{
    partial class PorRecibirForm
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
            lblProducto = new Label();
            cmbProducto = new ComboBox();
            lblStock = new Label();
            numStock = new NumericUpDown();
            lblCantidad = new Label();
            numCantidad = new NumericUpDown();
            barraAcciones = new GBPColmadoNet.UI.Forms.Controles.BarraAcciones();
            btnGuardar = new Button();
            btnCancelar = new Button();
            encabezado = new GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProducto.ForeColor = Color.FromArgb(15, 23, 42);
            lblProducto.Location = new Point(22, 94);
            lblProducto.Name = "lblProducto";
            lblProducto.TabIndex = 0;
            lblProducto.Text = "Producto";
            // 
            // cmbProducto
            // 
            cmbProducto.Font = new Font("Segoe UI", 10F);
            cmbProducto.Location = new Point(24, 116);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(472, 27);
            cmbProducto.TabIndex = 1;
            cmbProducto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbProducto.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbProducto.SelectedIndexChanged += cmbProducto_SelectedIndexChanged;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStock.ForeColor = Color.FromArgb(15, 23, 42);
            lblStock.Location = new Point(22, 157);
            lblStock.Name = "lblStock";
            lblStock.TabIndex = 2;
            lblStock.Text = "Stock actual";
            // 
            // numStock
            // 
            numStock.Font = new Font("Segoe UI", 10F);
            numStock.Location = new Point(24, 179);
            numStock.Name = "numStock";
            numStock.Size = new Size(228, 27);
            numStock.TabIndex = 3;
            numStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numStock.TextAlign = HorizontalAlignment.Right;
            numStock.Enabled = false;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCantidad.ForeColor = Color.FromArgb(15, 23, 42);
            lblCantidad.Location = new Point(266, 157);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.TabIndex = 4;
            lblCantidad.Text = "Cantidad esperada";
            // 
            // numCantidad
            // 
            numCantidad.Font = new Font("Segoe UI", 10F);
            numCantidad.Location = new Point(268, 179);
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(228, 27);
            numCantidad.TabIndex = 5;
            numCantidad.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numCantidad.TextAlign = HorizontalAlignment.Right;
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
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 40);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(520, 76);
            encabezado.Subtitulo = "Cantidad exacta que almacén debe contar al recibir.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Mercancía por recibir";
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // PorRecibirForm
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(520, 292);
            Controls.Add(numCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(numStock);
            Controls.Add(lblStock);
            Controls.Add(cmbProducto);
            Controls.Add(lblProducto);
            Controls.Add(barraAcciones);
            Controls.Add(encabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PorRecibirForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Mercancía por recibir";
            ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            barraAcciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.ComboBox cmbProducto;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown numStock;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private GBPColmadoNet.UI.Forms.Controles.BarraAcciones barraAcciones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
