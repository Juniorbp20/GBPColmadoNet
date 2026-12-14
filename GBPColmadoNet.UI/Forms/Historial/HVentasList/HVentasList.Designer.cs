namespace GBPColmadoNet.UI.Forms.Historial.HVentasForm
{
    partial class HVentasList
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
            flpFiltros = new FlowLayoutPanel();
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpHasta = new DateTimePicker();
            lblCliente = new Label();
            txtCliente = new TextBox();
            btnBuscar = new Button();
            btnLimpiar = new Button();
            btnReimprimir = new Button();
            pnlDerecha = new Panel();
            pnlContenido = new Panel();
            dgvVentas = new DataGridView();
            lblConteo = new Label();
            pnlHerramientas.SuspendLayout();
            flpFiltros.SuspendLayout();
            pnlDerecha.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            SuspendLayout();
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(1100, 76);
            encabezado.Subtitulo = "Ventas por rango de fechas y cliente. Doble clic para reimprimir la factura.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Historial de ventas";
            // 
            // pnlHerramientas
            // 
            pnlHerramientas.BackColor = Color.White;
            pnlHerramientas.Controls.Add(flpFiltros);
            pnlHerramientas.Controls.Add(pnlDerecha);
            pnlHerramientas.Dock = DockStyle.Top;
            pnlHerramientas.Location = new Point(0, 76);
            pnlHerramientas.Name = "pnlHerramientas";
            pnlHerramientas.Padding = new Padding(24, 14, 24, 14);
            pnlHerramientas.Size = new Size(1100, 66);
            pnlHerramientas.TabIndex = 1;
            // 
            // flpFiltros
            // 
            flpFiltros.Controls.Add(lblDesde);
            flpFiltros.Controls.Add(dtpDesde);
            flpFiltros.Controls.Add(lblHasta);
            flpFiltros.Controls.Add(dtpHasta);
            flpFiltros.Controls.Add(lblCliente);
            flpFiltros.Controls.Add(txtCliente);
            flpFiltros.Controls.Add(btnBuscar);
            flpFiltros.Controls.Add(btnLimpiar);
            flpFiltros.Dock = DockStyle.Fill;
            flpFiltros.Location = new Point(24, 14);
            flpFiltros.Name = "flpFiltros";
            flpFiltros.Size = new Size(872, 38);
            flpFiltros.TabIndex = 0;
            flpFiltros.WrapContents = false;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblDesde.Margin = new Padding(0, 9, 8, 0);
            lblDesde.Name = "lblDesde";
            lblDesde.TabIndex = 0;
            lblDesde.Text = "Desde";
            // 
            // dtpDesde
            // 
            dtpDesde.Font = new Font("Segoe UI", 10F);
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Margin = new Padding(0, 4, 16, 0);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(115, 25);
            dtpDesde.TabIndex = 1;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblHasta.Margin = new Padding(0, 9, 8, 0);
            lblHasta.Name = "lblHasta";
            lblHasta.TabIndex = 2;
            lblHasta.Text = "Hasta";
            // 
            // dtpHasta
            // 
            dtpHasta.Font = new Font("Segoe UI", 10F);
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Margin = new Padding(0, 4, 16, 0);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(115, 25);
            dtpHasta.TabIndex = 3;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblCliente.Margin = new Padding(0, 9, 8, 0);
            lblCliente.Name = "lblCliente";
            lblCliente.TabIndex = 4;
            lblCliente.Text = "Cliente";
            // 
            // txtCliente
            // 
            txtCliente.Font = new Font("Segoe UI", 11F);
            txtCliente.Margin = new Padding(0, 4, 16, 0);
            txtCliente.Name = "txtCliente";
            txtCliente.PlaceholderText = "Nombre del cliente";
            txtCliente.Size = new Size(150, 27);
            txtCliente.TabIndex = 5;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.Teal;
            btnBuscar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Margin = new Padding(0, 0, 8, 0);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(92, 36);
            btnBuscar.TabIndex = 6;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 9.75F);
            btnLimpiar.Margin = new Padding(0, 0, 8, 0);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(92, 36);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnReimprimir
            // 
            btnReimprimir.Font = new Font("Segoe UI", 9.75F);
            btnReimprimir.Dock = DockStyle.Right;
            btnReimprimir.Location = new Point(8, 0);
            btnReimprimir.Name = "btnReimprimir";
            btnReimprimir.Size = new Size(172, 36);
            btnReimprimir.TabIndex = 8;
            btnReimprimir.Text = "Reimprimir factura";
            btnReimprimir.UseVisualStyleBackColor = true;
            btnReimprimir.Click += btnReimprimir_Click;
            // 
            // pnlDerecha
            // 
            pnlDerecha.Controls.Add(btnReimprimir);
            pnlDerecha.Dock = DockStyle.Right;
            pnlDerecha.Location = new Point(896, 14);
            pnlDerecha.Name = "pnlDerecha";
            pnlDerecha.Size = new Size(180, 38);
            pnlDerecha.TabIndex = 1;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(dgvVentas);
            pnlContenido.Controls.Add(lblConteo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 142);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(24, 20, 24, 8);
            pnlContenido.Size = new Size(1100, 538);
            pnlContenido.TabIndex = 2;
            // 
            // dgvVentas
            // 
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.BackgroundColor = Color.White;
            dgvVentas.Dock = DockStyle.Fill;
            dgvVentas.Location = new Point(24, 20);
            dgvVentas.MultiSelect = false;
            dgvVentas.Name = "dgvVentas";
            dgvVentas.ReadOnly = true;
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.Size = new Size(1052, 482);
            dgvVentas.TabIndex = 0;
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
            // HVentasList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHerramientas);
            Controls.Add(encabezado);
            MinimumSize = new Size(1060, 560);
            Name = "HVentasList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Historial de ventas";
            Load += HVentasList_Load;
            pnlHerramientas.ResumeLayout(false);
            flpFiltros.ResumeLayout(false);
            flpFiltros.PerformLayout();
            pnlDerecha.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Panel pnlHerramientas;
        private System.Windows.Forms.FlowLayoutPanel flpFiltros;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnReimprimir;
        private System.Windows.Forms.Panel pnlDerecha;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.DataGridView dgvVentas;
        private System.Windows.Forms.Label lblConteo;
    }
}
