namespace GBPColmadoNet.UI.Forms.Inventario.ESForm
{
    partial class AbrirPaqueteForm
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
            lblPaquete = new Label();
            txtPaquete = new TextBox();
            lblStockPaquete = new Label();
            numStockPaquete = new NumericUpDown();
            lblPaquetes = new Label();
            numPaquetes = new NumericUpDown();
            lblResultado = new Label();
            barraAcciones = new GBPColmadoNet.UI.Forms.Controles.BarraAcciones();
            btnAbrir = new Button();
            btnCancelar = new Button();
            encabezado = new GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)numStockPaquete).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPaquetes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // lblPaquete
            // 
            lblPaquete.AutoSize = true;
            lblPaquete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPaquete.ForeColor = Color.FromArgb(15, 23, 42);
            lblPaquete.Location = new Point(22, 94);
            lblPaquete.Name = "lblPaquete";
            lblPaquete.TabIndex = 0;
            lblPaquete.Text = "Paquete";
            // 
            // txtPaquete
            // 
            txtPaquete.Font = new Font("Segoe UI", 10F);
            txtPaquete.Location = new Point(24, 116);
            txtPaquete.Name = "txtPaquete";
            txtPaquete.Size = new Size(472, 27);
            txtPaquete.TabIndex = 1;
            txtPaquete.ReadOnly = true;
            // 
            // lblStockPaquete
            // 
            lblStockPaquete.AutoSize = true;
            lblStockPaquete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStockPaquete.ForeColor = Color.FromArgb(15, 23, 42);
            lblStockPaquete.Location = new Point(22, 157);
            lblStockPaquete.Name = "lblStockPaquete";
            lblStockPaquete.TabIndex = 2;
            lblStockPaquete.Text = "Paquetes en stock";
            // 
            // numStockPaquete
            // 
            numStockPaquete.Font = new Font("Segoe UI", 10F);
            numStockPaquete.Location = new Point(24, 179);
            numStockPaquete.Name = "numStockPaquete";
            numStockPaquete.Size = new Size(228, 27);
            numStockPaquete.TabIndex = 3;
            numStockPaquete.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numStockPaquete.TextAlign = HorizontalAlignment.Right;
            numStockPaquete.Enabled = false;
            // 
            // lblPaquetes
            // 
            lblPaquetes.AutoSize = true;
            lblPaquetes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPaquetes.ForeColor = Color.FromArgb(15, 23, 42);
            lblPaquetes.Location = new Point(266, 157);
            lblPaquetes.Name = "lblPaquetes";
            lblPaquetes.TabIndex = 4;
            lblPaquetes.Text = "Paquetes a abrir";
            // 
            // numPaquetes
            // 
            numPaquetes.Font = new Font("Segoe UI", 10F);
            numPaquetes.Location = new Point(268, 179);
            numPaquetes.Name = "numPaquetes";
            numPaquetes.Size = new Size(228, 27);
            numPaquetes.TabIndex = 5;
            numPaquetes.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numPaquetes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPaquetes.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numPaquetes.TextAlign = HorizontalAlignment.Right;
            numPaquetes.ValueChanged += numPaquetes_ValueChanged;
            // 
            // lblResultado
            // 
            lblResultado.ForeColor = Color.DimGray;
            lblResultado.Location = new Point(24, 220);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(472, 44);
            lblResultado.TabIndex = 6;
            lblResultado.Text = "";
            lblResultado.BackColor = Color.FromArgb(240, 253, 250);
            lblResultado.TextAlign = ContentAlignment.MiddleLeft;
            lblResultado.Padding = new Padding(10, 0, 10, 0);
            // 
            // barraAcciones
            // 
            barraAcciones.Controls.Add(btnAbrir);
            barraAcciones.Controls.Add(btnCancelar);
            barraAcciones.Dock = DockStyle.Bottom;
            barraAcciones.FlowDirection = FlowDirection.RightToLeft;
            barraAcciones.Location = new Point(0, 282);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Padding = new Padding(16, 14, 16, 14);
            barraAcciones.Size = new Size(520, 68);
            barraAcciones.TabIndex = 7;
            barraAcciones.WrapContents = false;
            // 
            // btnAbrir
            // 
            btnAbrir.BackColor = Color.Teal;
            btnAbrir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAbrir.ForeColor = Color.White;
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(110, 40);
            btnAbrir.TabIndex = 0;
            btnAbrir.Text = "Abrir";
            btnAbrir.UseVisualStyleBackColor = false;
            btnAbrir.Click += btnAbrir_Click;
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
            encabezado.Subtitulo = "Pasa paquetes al producto suelto para venderlos por unidad.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Abrir paquete";
            // 
            // errorProvider
            // 
            errorProvider.ContainerControl = this;
            // 
            // AbrirPaqueteForm
            // 
            AcceptButton = btnAbrir;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(520, 350);
            Controls.Add(lblResultado);
            Controls.Add(numPaquetes);
            Controls.Add(lblPaquetes);
            Controls.Add(numStockPaquete);
            Controls.Add(lblStockPaquete);
            Controls.Add(txtPaquete);
            Controls.Add(lblPaquete);
            Controls.Add(barraAcciones);
            Controls.Add(encabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AbrirPaqueteForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Abrir paquete";
            ((System.ComponentModel.ISupportInitialize)numStockPaquete).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPaquetes).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            barraAcciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblPaquete;
        private System.Windows.Forms.TextBox txtPaquete;
        private System.Windows.Forms.Label lblStockPaquete;
        private System.Windows.Forms.NumericUpDown numStockPaquete;
        private System.Windows.Forms.Label lblPaquetes;
        private System.Windows.Forms.NumericUpDown numPaquetes;
        private System.Windows.Forms.Label lblResultado;
        private GBPColmadoNet.UI.Forms.Controles.BarraAcciones barraAcciones;
        private System.Windows.Forms.Button btnAbrir;
        private System.Windows.Forms.Button btnCancelar;
        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.ErrorProvider errorProvider;
    }
}
