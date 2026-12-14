namespace GBPColmadoNet.UI.Forms.Clientes.CuentasPorCobrar
{
    partial class CuentasPorCobrarForm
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
            lblCliente = new Label();
            cmbCliente = new ComboBox();
            lblMonto = new Label();
            numericMonto = new NumericUpDown();
            lblDiasCredito = new Label();
            numericDiasCredito = new NumericUpDown();
            lblFechaVencimiento = new Label();
            dtpFechaVencimiento = new DateTimePicker();
            lblEstado = new Label();
            txtEstado = new TextBox();
            lblAbonos = new Label();
            dgvAbonos = new DataGridView();
            lblInfoBalance = new Label();
            lblMontoAbono = new Label();
            numericAbono = new NumericUpDown();
            btnRegistrarAbono = new Button();
            panelAbono = new Panel();
            barraAcciones = new GBPColmadoNet.UI.Forms.Controles.BarraAcciones();
            btnGuardar = new Button();
            btnCancelar = new Button();
            encabezado = new GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario();
            errorProviderCuenta = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)numericMonto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericDiasCredito).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAbonos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericAbono).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderCuenta).BeginInit();
            barraAcciones.SuspendLayout();
            panelAbono.SuspendLayout();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCliente.ForeColor = Color.FromArgb(15, 23, 42);
            lblCliente.Location = new Point(22, 94);
            lblCliente.Name = "lblCliente";
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente";
            // 
            // cmbCliente
            // 
            cmbCliente.Font = new Font("Segoe UI", 10F);
            cmbCliente.Location = new Point(24, 116);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(376, 27);
            cmbCliente.TabIndex = 1;
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMonto.ForeColor = Color.FromArgb(15, 23, 42);
            lblMonto.Location = new Point(414, 94);
            lblMonto.Name = "lblMonto";
            lblMonto.TabIndex = 2;
            lblMonto.Text = "Monto (RD$)";
            // 
            // numericMonto
            // 
            numericMonto.Font = new Font("Segoe UI", 10F);
            numericMonto.Location = new Point(416, 116);
            numericMonto.Name = "numericMonto";
            numericMonto.Size = new Size(180, 27);
            numericMonto.TabIndex = 3;
            numericMonto.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            numericMonto.DecimalPlaces = 2;
            numericMonto.ThousandsSeparator = true;
            numericMonto.TextAlign = HorizontalAlignment.Right;
            // 
            // lblDiasCredito
            // 
            lblDiasCredito.AutoSize = true;
            lblDiasCredito.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDiasCredito.ForeColor = Color.FromArgb(15, 23, 42);
            lblDiasCredito.Location = new Point(22, 157);
            lblDiasCredito.Name = "lblDiasCredito";
            lblDiasCredito.TabIndex = 4;
            lblDiasCredito.Text = "Días de crédito";
            // 
            // numericDiasCredito
            // 
            numericDiasCredito.Font = new Font("Segoe UI", 10F);
            numericDiasCredito.Location = new Point(24, 179);
            numericDiasCredito.Name = "numericDiasCredito";
            numericDiasCredito.Size = new Size(180, 27);
            numericDiasCredito.TabIndex = 5;
            numericDiasCredito.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            numericDiasCredito.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericDiasCredito.Value = new decimal(new int[] { 15, 0, 0, 0 });
            numericDiasCredito.ValueChanged += numericDiasCredito_ValueChanged;
            // 
            // lblFechaVencimiento
            // 
            lblFechaVencimiento.AutoSize = true;
            lblFechaVencimiento.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFechaVencimiento.ForeColor = Color.FromArgb(15, 23, 42);
            lblFechaVencimiento.Location = new Point(218, 157);
            lblFechaVencimiento.Name = "lblFechaVencimiento";
            lblFechaVencimiento.TabIndex = 6;
            lblFechaVencimiento.Text = "Vence";
            // 
            // dtpFechaVencimiento
            // 
            dtpFechaVencimiento.Font = new Font("Segoe UI", 10F);
            dtpFechaVencimiento.Location = new Point(220, 179);
            dtpFechaVencimiento.Name = "dtpFechaVencimiento";
            dtpFechaVencimiento.Size = new Size(180, 27);
            dtpFechaVencimiento.TabIndex = 7;
            dtpFechaVencimiento.Format = DateTimePickerFormat.Short;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEstado.ForeColor = Color.FromArgb(15, 23, 42);
            lblEstado.Location = new Point(414, 157);
            lblEstado.Name = "lblEstado";
            lblEstado.TabIndex = 8;
            lblEstado.Text = "Estado";
            // 
            // txtEstado
            // 
            txtEstado.Font = new Font("Segoe UI", 10F);
            txtEstado.Location = new Point(416, 179);
            txtEstado.Name = "txtEstado";
            txtEstado.Size = new Size(180, 27);
            txtEstado.TabIndex = 9;
            txtEstado.ReadOnly = true;
            // 
            // lblAbonos
            // 
            lblAbonos.AutoSize = true;
            lblAbonos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAbonos.ForeColor = Color.FromArgb(15, 23, 42);
            lblAbonos.Location = new Point(22, 220);
            lblAbonos.Name = "lblAbonos";
            lblAbonos.TabIndex = 10;
            lblAbonos.Text = "Abonos";
            // 
            // dgvAbonos
            // 
            dgvAbonos.Location = new Point(24, 242);
            dgvAbonos.Name = "dgvAbonos";
            dgvAbonos.Size = new Size(572, 150);
            dgvAbonos.TabIndex = 11;
            dgvAbonos.AllowUserToAddRows = false;
            dgvAbonos.AllowUserToDeleteRows = false;
            dgvAbonos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAbonos.ReadOnly = true;
            dgvAbonos.RowHeadersVisible = false;
            dgvAbonos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // 
            // lblInfoBalance
            // 
            lblInfoBalance.ForeColor = Color.DimGray;
            lblInfoBalance.TextAlign = ContentAlignment.MiddleLeft;
            lblInfoBalance.Location = new Point(24, 406);
            lblInfoBalance.Name = "lblInfoBalance";
            lblInfoBalance.Size = new Size(572, 24);
            lblInfoBalance.TabIndex = 12;
            lblInfoBalance.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            // 
            // lblMontoAbono
            // 
            lblMontoAbono.AutoSize = true;
            lblMontoAbono.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMontoAbono.ForeColor = Color.FromArgb(15, 23, 42);
            lblMontoAbono.Location = new Point(22, 0);
            lblMontoAbono.Name = "lblMontoAbono";
            lblMontoAbono.TabIndex = 13;
            lblMontoAbono.Text = "Monto del abono (RD$)";
            // 
            // numericAbono
            // 
            numericAbono.Font = new Font("Segoe UI", 10F);
            numericAbono.Location = new Point(24, 22);
            numericAbono.Name = "numericAbono";
            numericAbono.Size = new Size(278, 27);
            numericAbono.TabIndex = 14;
            numericAbono.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            numericAbono.DecimalPlaces = 2;
            numericAbono.ThousandsSeparator = true;
            numericAbono.TextAlign = HorizontalAlignment.Right;
            // 
            // btnRegistrarAbono
            // 
            btnRegistrarAbono.Font = new Font("Segoe UI", 10F);
            btnRegistrarAbono.Location = new Point(318, 22);
            btnRegistrarAbono.Name = "btnRegistrarAbono";
            btnRegistrarAbono.Size = new Size(170, 29);
            btnRegistrarAbono.TabIndex = 15;
            btnRegistrarAbono.Text = "Registrar abono";
            btnRegistrarAbono.BackColor = Color.Teal;
            btnRegistrarAbono.ForeColor = Color.White;
            btnRegistrarAbono.UseVisualStyleBackColor = false;
            btnRegistrarAbono.Click += btnRegistrarAbono_Click;
            // 
            // panelAbono
            // 
            panelAbono.Controls.Add(lblMontoAbono);
            panelAbono.Controls.Add(numericAbono);
            panelAbono.Controls.Add(btnRegistrarAbono);
            panelAbono.Location = new Point(0, 444);
            panelAbono.Name = "panelAbono";
            panelAbono.Size = new Size(620, 55);
            panelAbono.TabIndex = 16;
            // 
            // barraAcciones
            // 
            barraAcciones.Controls.Add(btnGuardar);
            barraAcciones.Controls.Add(btnCancelar);
            barraAcciones.Dock = DockStyle.Bottom;
            barraAcciones.FlowDirection = FlowDirection.RightToLeft;
            barraAcciones.Location = new Point(0, 513);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Padding = new Padding(16, 14, 16, 14);
            barraAcciones.Size = new Size(620, 68);
            barraAcciones.TabIndex = 17;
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
            encabezado.Size = new Size(620, 76);
            encabezado.Subtitulo = "Deuda del cliente, vencimiento y abonos.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Cuenta por cobrar";
            // 
            // errorProviderCuenta
            // 
            errorProviderCuenta.ContainerControl = this;
            // 
            // CuentasPorCobrarForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(620, 581);
            Controls.Add(panelAbono);
            Controls.Add(lblInfoBalance);
            Controls.Add(dgvAbonos);
            Controls.Add(lblAbonos);
            Controls.Add(txtEstado);
            Controls.Add(lblEstado);
            Controls.Add(dtpFechaVencimiento);
            Controls.Add(lblFechaVencimiento);
            Controls.Add(numericDiasCredito);
            Controls.Add(lblDiasCredito);
            Controls.Add(numericMonto);
            Controls.Add(lblMonto);
            Controls.Add(cmbCliente);
            Controls.Add(lblCliente);
            Controls.Add(barraAcciones);
            Controls.Add(encabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CuentasPorCobrarForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cuenta por cobrar";
            Load += CuentasPorCobrarForm_Load;
            ((System.ComponentModel.ISupportInitialize)numericMonto).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericDiasCredito).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAbonos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericAbono).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderCuenta).EndInit();
            barraAcciones.ResumeLayout(false);
            panelAbono.ResumeLayout(false);
            panelAbono.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.ComboBox cmbCliente;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.NumericUpDown numericMonto;
        private System.Windows.Forms.Label lblDiasCredito;
        private System.Windows.Forms.NumericUpDown numericDiasCredito;
        private System.Windows.Forms.Label lblFechaVencimiento;
        private System.Windows.Forms.DateTimePicker dtpFechaVencimiento;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.TextBox txtEstado;
        private System.Windows.Forms.Label lblAbonos;
        private System.Windows.Forms.DataGridView dgvAbonos;
        private System.Windows.Forms.Label lblInfoBalance;
        private System.Windows.Forms.Label lblMontoAbono;
        private System.Windows.Forms.NumericUpDown numericAbono;
        private System.Windows.Forms.Button btnRegistrarAbono;
        private System.Windows.Forms.Panel panelAbono;
        private GBPColmadoNet.UI.Forms.Controles.BarraAcciones barraAcciones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.ErrorProvider errorProviderCuenta;
    }
}
