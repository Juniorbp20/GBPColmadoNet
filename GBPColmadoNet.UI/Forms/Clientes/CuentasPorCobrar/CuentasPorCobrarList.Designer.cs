namespace GBPColmadoNet.UI.Forms.Clientes.CuentasPorCobrar
{
    partial class CuentasPorCobrarList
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
            pnlHerramientas = new Panel();
            flpAcciones = new FlowLayoutPanel();
            btnCrearCuenta = new Button();
            btnAbonar = new Button();
            pnlBuscar = new Panel();
            txBuscarCuenta = new TextBox();
            pnlContenido = new Panel();
            cuentaDataGridView = new DataGridView();
            lblConteo = new Label();
            pnlHerramientas.SuspendLayout();
            flpAcciones.SuspendLayout();
            pnlBuscar.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cuentaDataGridView).BeginInit();
            SuspendLayout();
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(1100, 76);
            encabezado.Subtitulo = "Fiados de los clientes y sus abonos.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Cuentas por cobrar";
            // 
            // pnlHerramientas
            // 
            pnlHerramientas.BackColor = Color.White;
            pnlHerramientas.Controls.Add(flpAcciones);
            pnlHerramientas.Controls.Add(pnlBuscar);
            pnlHerramientas.Dock = DockStyle.Top;
            pnlHerramientas.Location = new Point(0, 76);
            pnlHerramientas.Name = "pnlHerramientas";
            pnlHerramientas.Padding = new Padding(24, 14, 24, 14);
            pnlHerramientas.Size = new Size(1100, 66);
            pnlHerramientas.TabIndex = 1;
            // 
            // flpAcciones
            // 
            flpAcciones.Controls.Add(btnCrearCuenta);
            flpAcciones.Controls.Add(btnAbonar);
            flpAcciones.Dock = DockStyle.Fill;
            flpAcciones.Location = new Point(24, 14);
            flpAcciones.Name = "flpAcciones";
            flpAcciones.Size = new Size(812, 38);
            flpAcciones.TabIndex = 0;
            flpAcciones.WrapContents = false;
            // 
            // btnCrearCuenta
            // 
            btnCrearCuenta.BackColor = Color.Teal;
            btnCrearCuenta.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCrearCuenta.ForeColor = Color.White;
            btnCrearCuenta.Margin = new Padding(0, 0, 8, 0);
            btnCrearCuenta.Name = "btnCrearCuenta";
            btnCrearCuenta.Size = new Size(118, 36);
            btnCrearCuenta.TabIndex = 0;
            btnCrearCuenta.Text = "Nueva cuenta";
            btnCrearCuenta.UseVisualStyleBackColor = false;
            btnCrearCuenta.Click += btnCrearCuenta_Click;
            // 
            // btnAbonar
            // 
            btnAbonar.Font = new Font("Segoe UI", 9.75F);
            btnAbonar.Margin = new Padding(0, 0, 8, 0);
            btnAbonar.Name = "btnAbonar";
            btnAbonar.Size = new Size(139, 36);
            btnAbonar.TabIndex = 1;
            btnAbonar.Text = "Registrar abono";
            btnAbonar.UseVisualStyleBackColor = true;
            btnAbonar.Click += btnAbonar_Click;
            // 
            // pnlBuscar
            // 
            pnlBuscar.Controls.Add(txBuscarCuenta);
            pnlBuscar.Dock = DockStyle.Right;
            pnlBuscar.Location = new Point(836, 14);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Size = new Size(240, 38);
            pnlBuscar.TabIndex = 1;
            // 
            // txBuscarCuenta
            // 
            txBuscarCuenta.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txBuscarCuenta.Font = new Font("Segoe UI", 11F);
            txBuscarCuenta.Location = new Point(0, 4);
            txBuscarCuenta.Name = "txBuscarCuenta";
            txBuscarCuenta.PlaceholderText = "Cliente o número";
            txBuscarCuenta.Size = new Size(240, 27);
            txBuscarCuenta.TabIndex = 0;
            txBuscarCuenta.TextChanged += txBuscarCuenta_TextChanged;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(cuentaDataGridView);
            pnlContenido.Controls.Add(lblConteo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 142);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(24, 20, 24, 8);
            pnlContenido.Size = new Size(1100, 538);
            pnlContenido.TabIndex = 2;
            // 
            // cuentaDataGridView
            // 
            cuentaDataGridView.AllowUserToAddRows = false;
            cuentaDataGridView.AllowUserToDeleteRows = false;
            cuentaDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            cuentaDataGridView.BackgroundColor = Color.White;
            cuentaDataGridView.Dock = DockStyle.Fill;
            cuentaDataGridView.Location = new Point(24, 20);
            cuentaDataGridView.MultiSelect = false;
            cuentaDataGridView.Name = "cuentaDataGridView";
            cuentaDataGridView.ReadOnly = true;
            cuentaDataGridView.RowHeadersVisible = false;
            cuentaDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            cuentaDataGridView.Size = new Size(1052, 482);
            cuentaDataGridView.TabIndex = 0;
            // 
            // lblConteo
            // 
            lblConteo.Dock = DockStyle.Bottom;
            lblConteo.ForeColor = Color.DimGray;
            lblConteo.Location = new Point(24, 502);
            lblConteo.Name = "lblConteo";
            lblConteo.Size = new Size(1052, 28);
            lblConteo.TabIndex = 1;
            lblConteo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // CuentasPorCobrarList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHerramientas);
            Controls.Add(encabezado);
            MinimumSize = new Size(900, 560);
            Name = "CuentasPorCobrarList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cuentas por cobrar";
            Load += CuentasPorCobrarList_Load;
            pnlHerramientas.ResumeLayout(false);
            flpAcciones.ResumeLayout(false);
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)cuentaDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Panel pnlHerramientas;
        private System.Windows.Forms.FlowLayoutPanel flpAcciones;
        private System.Windows.Forms.Button btnCrearCuenta;
        private System.Windows.Forms.Button btnAbonar;
        private System.Windows.Forms.Panel pnlBuscar;
        private System.Windows.Forms.TextBox txBuscarCuenta;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.DataGridView cuentaDataGridView;
        private System.Windows.Forms.Label lblConteo;
    }
}
