namespace GBPColmadoNet.UI.Forms.Ventas
{
    partial class AperturaCajaForm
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
            lblInstruccion = new Label();
            txtMontoInicial = new TextBox();
            lblMensaje = new Label();
            barraAcciones = new GBPColmadoNet.UI.Forms.Controles.BarraAcciones();
            btnAbrirCaja = new Button();
            btnSalir = new Button();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            //
            // encabezado
            //
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(460, 76);
            encabezado.Subtitulo = "Indica el efectivo con que empieza el turno.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Apertura de caja";
            //
            // lblInstruccion
            //
            lblInstruccion.AutoSize = true;
            lblInstruccion.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblInstruccion.Location = new Point(24, 100);
            lblInstruccion.Name = "lblInstruccion";
            lblInstruccion.TabIndex = 1;
            lblInstruccion.Text = "Monto inicial en caja (RD$)";
            //
            // txtMontoInicial
            //
            txtMontoInicial.Font = new Font("Segoe UI", 18F);
            txtMontoInicial.Location = new Point(26, 126);
            txtMontoInicial.Name = "txtMontoInicial";
            txtMontoInicial.PlaceholderText = "0.00";
            txtMontoInicial.Size = new Size(408, 39);
            txtMontoInicial.TabIndex = 2;
            txtMontoInicial.TextAlign = HorizontalAlignment.Right;
            txtMontoInicial.TextChanged += txtMontoInicial_TextChanged;
            //
            // lblMensaje
            //
            lblMensaje.Font = new Font("Segoe UI", 9F);
            lblMensaje.ForeColor = Color.DimGray;
            lblMensaje.Location = new Point(24, 174);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(410, 40);
            lblMensaje.TabIndex = 3;
            lblMensaje.Text = "Cuenta el efectivo de la gaveta antes de empezar a vender.";
            //
            // barraAcciones
            //
            barraAcciones.Controls.Add(btnAbrirCaja);
            barraAcciones.Controls.Add(btnSalir);
            barraAcciones.Dock = DockStyle.Bottom;
            barraAcciones.FlowDirection = FlowDirection.RightToLeft;
            barraAcciones.Location = new Point(0, 228);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Padding = new Padding(16, 14, 16, 14);
            barraAcciones.Size = new Size(460, 68);
            barraAcciones.TabIndex = 4;
            barraAcciones.WrapContents = false;
            //
            // btnAbrirCaja
            //
            btnAbrirCaja.BackColor = Color.Teal;
            btnAbrirCaja.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAbrirCaja.ForeColor = Color.White;
            btnAbrirCaja.Name = "btnAbrirCaja";
            btnAbrirCaja.Size = new Size(140, 40);
            btnAbrirCaja.TabIndex = 0;
            btnAbrirCaja.Text = "Abrir caja";
            btnAbrirCaja.UseVisualStyleBackColor = false;
            btnAbrirCaja.Click += btnAbrirCaja_Click;
            //
            // btnSalir
            //
            btnSalir.DialogResult = DialogResult.Cancel;
            btnSalir.Font = new Font("Segoe UI", 10F);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(110, 40);
            btnSalir.TabIndex = 1;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            //
            // AperturaCajaForm
            //
            AcceptButton = btnAbrirCaja;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnSalir;
            ClientSize = new Size(460, 296);
            Controls.Add(lblMensaje);
            Controls.Add(txtMontoInicial);
            Controls.Add(lblInstruccion);
            Controls.Add(barraAcciones);
            Controls.Add(encabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AperturaCajaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Apertura de caja";
            barraAcciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Label lblInstruccion;
        private System.Windows.Forms.TextBox txtMontoInicial;
        private System.Windows.Forms.Label lblMensaje;
        private GBPColmadoNet.UI.Forms.Controles.BarraAcciones barraAcciones;
        private System.Windows.Forms.Button btnAbrirCaja;
        private System.Windows.Forms.Button btnSalir;
    }
}
