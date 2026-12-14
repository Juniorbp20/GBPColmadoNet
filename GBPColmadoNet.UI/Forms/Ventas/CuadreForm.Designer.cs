namespace GBPColmadoNet.UI.Forms.Ventas
{
    partial class CuadreForm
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
            encabezado = new GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario();
            lblMontoInicialTitle = new Label();
            lblMontoInicial = new Label();
            lblVentasEfectivoTitle = new Label();
            lblVentasEfectivo = new Label();
            lblVentasCreditoTitle = new Label();
            lblVentasCredito = new Label();
            lblAbonosRecibidosTitle = new Label();
            lblAbonosRecibidos = new Label();
            pnlSeparador = new Panel();
            lblMontoEsperadoTitle = new Label();
            lblMontoEsperado = new Label();
            lblMontoRealTitle = new Label();
            txtMontoReal = new TextBox();
            lblDiferenciaTitle = new Label();
            lblDiferencia = new Label();
            lblAviso = new Label();
            barraAcciones = new GBPColmadoNet.UI.Forms.Controles.BarraAcciones();
            btnGuardar = new Button();
            btnCancelar = new Button();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            //
            // encabezado
            //
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(460, 76);
            encabezado.Subtitulo = "Cuenta el efectivo y compáralo con lo esperado.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Cuadre de caja";
            //
            // lblMontoInicialTitle
            //
            lblMontoInicialTitle.AutoSize = true;
            lblMontoInicialTitle.Font = new Font("Segoe UI", 10F);
            lblMontoInicialTitle.ForeColor = Color.DimGray;
            lblMontoInicialTitle.Location = new Point(24, 98);
            lblMontoInicialTitle.Name = "lblMontoInicialTitle";
            lblMontoInicialTitle.TabIndex = 1;
            lblMontoInicialTitle.Text = "Monto inicial";
            //
            // lblMontoInicial
            //
            lblMontoInicial.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMontoInicial.Location = new Point(236, 96);
            lblMontoInicial.Name = "lblMontoInicial";
            lblMontoInicial.Size = new Size(200, 23);
            lblMontoInicial.TabIndex = 2;
            lblMontoInicial.Text = "0.00";
            lblMontoInicial.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblVentasEfectivoTitle
            //
            lblVentasEfectivoTitle.AutoSize = true;
            lblVentasEfectivoTitle.Font = new Font("Segoe UI", 10F);
            lblVentasEfectivoTitle.ForeColor = Color.DimGray;
            lblVentasEfectivoTitle.Location = new Point(24, 130);
            lblVentasEfectivoTitle.Name = "lblVentasEfectivoTitle";
            lblVentasEfectivoTitle.TabIndex = 3;
            lblVentasEfectivoTitle.Text = "+ Ventas en efectivo";
            //
            // lblVentasEfectivo
            //
            lblVentasEfectivo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVentasEfectivo.Location = new Point(236, 128);
            lblVentasEfectivo.Name = "lblVentasEfectivo";
            lblVentasEfectivo.Size = new Size(200, 23);
            lblVentasEfectivo.TabIndex = 4;
            lblVentasEfectivo.Text = "0.00";
            lblVentasEfectivo.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblAbonosRecibidosTitle
            //
            lblAbonosRecibidosTitle.AutoSize = true;
            lblAbonosRecibidosTitle.Font = new Font("Segoe UI", 10F);
            lblAbonosRecibidosTitle.ForeColor = Color.DimGray;
            lblAbonosRecibidosTitle.Location = new Point(24, 162);
            lblAbonosRecibidosTitle.Name = "lblAbonosRecibidosTitle";
            lblAbonosRecibidosTitle.TabIndex = 5;
            lblAbonosRecibidosTitle.Text = "+ Abonos recibidos";
            //
            // lblAbonosRecibidos
            //
            lblAbonosRecibidos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAbonosRecibidos.Location = new Point(236, 160);
            lblAbonosRecibidos.Name = "lblAbonosRecibidos";
            lblAbonosRecibidos.Size = new Size(200, 23);
            lblAbonosRecibidos.TabIndex = 6;
            lblAbonosRecibidos.Text = "0.00";
            lblAbonosRecibidos.TextAlign = ContentAlignment.MiddleRight;
            //
            // pnlSeparador
            //
            pnlSeparador.BackColor = Color.FromArgb(226, 232, 240);
            pnlSeparador.Location = new Point(24, 196);
            pnlSeparador.Name = "pnlSeparador";
            pnlSeparador.Size = new Size(412, 1);
            pnlSeparador.TabIndex = 7;
            //
            // lblMontoEsperadoTitle
            //
            lblMontoEsperadoTitle.AutoSize = true;
            lblMontoEsperadoTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMontoEsperadoTitle.Location = new Point(24, 210);
            lblMontoEsperadoTitle.Name = "lblMontoEsperadoTitle";
            lblMontoEsperadoTitle.TabIndex = 8;
            lblMontoEsperadoTitle.Text = "Esperado en caja";
            //
            // lblMontoEsperado
            //
            lblMontoEsperado.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblMontoEsperado.ForeColor = Color.FromArgb(13, 148, 136);
            lblMontoEsperado.Location = new Point(236, 205);
            lblMontoEsperado.Name = "lblMontoEsperado";
            lblMontoEsperado.Size = new Size(200, 30);
            lblMontoEsperado.TabIndex = 9;
            lblMontoEsperado.Text = "0.00";
            lblMontoEsperado.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblVentasCreditoTitle
            //
            lblVentasCreditoTitle.AutoSize = true;
            lblVentasCreditoTitle.Font = new Font("Segoe UI", 9F);
            lblVentasCreditoTitle.ForeColor = Color.DimGray;
            lblVentasCreditoTitle.Location = new Point(24, 244);
            lblVentasCreditoTitle.Name = "lblVentasCreditoTitle";
            lblVentasCreditoTitle.TabIndex = 10;
            lblVentasCreditoTitle.Text = "Ventas a crédito (no entran en caja)";
            //
            // lblVentasCredito
            //
            lblVentasCredito.Font = new Font("Segoe UI", 9F);
            lblVentasCredito.ForeColor = Color.DimGray;
            lblVentasCredito.Location = new Point(236, 242);
            lblVentasCredito.Name = "lblVentasCredito";
            lblVentasCredito.Size = new Size(200, 20);
            lblVentasCredito.TabIndex = 11;
            lblVentasCredito.Text = "0.00";
            lblVentasCredito.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblMontoRealTitle
            //
            lblMontoRealTitle.AutoSize = true;
            lblMontoRealTitle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblMontoRealTitle.Location = new Point(24, 282);
            lblMontoRealTitle.Name = "lblMontoRealTitle";
            lblMontoRealTitle.TabIndex = 12;
            lblMontoRealTitle.Text = "Efectivo contado en caja (RD$)";
            //
            // txtMontoReal
            //
            txtMontoReal.Font = new Font("Segoe UI", 16F);
            txtMontoReal.Location = new Point(26, 306);
            txtMontoReal.Name = "txtMontoReal";
            txtMontoReal.PlaceholderText = "0.00";
            txtMontoReal.Size = new Size(410, 36);
            txtMontoReal.TabIndex = 13;
            txtMontoReal.TextAlign = HorizontalAlignment.Right;
            txtMontoReal.TextChanged += txtMontoReal_TextChanged;
            //
            // lblDiferenciaTitle
            //
            lblDiferenciaTitle.AutoSize = true;
            lblDiferenciaTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDiferenciaTitle.Location = new Point(24, 360);
            lblDiferenciaTitle.Name = "lblDiferenciaTitle";
            lblDiferenciaTitle.TabIndex = 14;
            lblDiferenciaTitle.Text = "Diferencia";
            //
            // lblDiferencia
            //
            lblDiferencia.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDiferencia.Location = new Point(236, 355);
            lblDiferencia.Name = "lblDiferencia";
            lblDiferencia.Size = new Size(200, 30);
            lblDiferencia.TabIndex = 15;
            lblDiferencia.Text = "0.00";
            lblDiferencia.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblAviso
            //
            lblAviso.Font = new Font("Segoe UI", 9F);
            lblAviso.ForeColor = Color.DimGray;
            lblAviso.Location = new Point(24, 400);
            lblAviso.Name = "lblAviso";
            lblAviso.Size = new Size(412, 36);
            lblAviso.TabIndex = 16;
            lblAviso.Text = "Al confirmar se cierra la caja y la aplicación termina la sesión.";
            //
            // barraAcciones
            //
            barraAcciones.Controls.Add(btnGuardar);
            barraAcciones.Controls.Add(btnCancelar);
            barraAcciones.Dock = DockStyle.Bottom;
            barraAcciones.FlowDirection = FlowDirection.RightToLeft;
            barraAcciones.Location = new Point(0, 452);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Padding = new Padding(16, 14, 16, 14);
            barraAcciones.Size = new Size(460, 68);
            barraAcciones.TabIndex = 17;
            barraAcciones.WrapContents = false;
            //
            // btnGuardar
            //
            btnGuardar.BackColor = Color.Teal;
            btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(170, 40);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Confirmar cuadre";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            //
            // btnCancelar
            //
            btnCancelar.DialogResult = DialogResult.Cancel;
            btnCancelar.Font = new Font("Segoe UI", 10F);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 40);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            //
            // CuadreForm
            //
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(460, 520);
            Controls.Add(lblAviso);
            Controls.Add(lblDiferencia);
            Controls.Add(lblDiferenciaTitle);
            Controls.Add(txtMontoReal);
            Controls.Add(lblMontoRealTitle);
            Controls.Add(lblVentasCredito);
            Controls.Add(lblVentasCreditoTitle);
            Controls.Add(lblMontoEsperado);
            Controls.Add(lblMontoEsperadoTitle);
            Controls.Add(pnlSeparador);
            Controls.Add(lblAbonosRecibidos);
            Controls.Add(lblAbonosRecibidosTitle);
            Controls.Add(lblVentasEfectivo);
            Controls.Add(lblVentasEfectivoTitle);
            Controls.Add(lblMontoInicial);
            Controls.Add(lblMontoInicialTitle);
            Controls.Add(barraAcciones);
            Controls.Add(encabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CuadreForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cuadre de caja";
            Load += CuadreForm_Load;
            barraAcciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Label lblMontoInicialTitle;
        private System.Windows.Forms.Label lblMontoInicial;
        private System.Windows.Forms.Label lblVentasEfectivoTitle;
        private System.Windows.Forms.Label lblVentasEfectivo;
        private System.Windows.Forms.Label lblVentasCreditoTitle;
        private System.Windows.Forms.Label lblVentasCredito;
        private System.Windows.Forms.Label lblAbonosRecibidosTitle;
        private System.Windows.Forms.Label lblAbonosRecibidos;
        private System.Windows.Forms.Panel pnlSeparador;
        private System.Windows.Forms.Label lblMontoEsperadoTitle;
        private System.Windows.Forms.Label lblMontoEsperado;
        private System.Windows.Forms.Label lblMontoRealTitle;
        private System.Windows.Forms.TextBox txtMontoReal;
        private System.Windows.Forms.Label lblDiferenciaTitle;
        private System.Windows.Forms.Label lblDiferencia;
        private System.Windows.Forms.Label lblAviso;
        private GBPColmadoNet.UI.Forms.Controles.BarraAcciones barraAcciones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
