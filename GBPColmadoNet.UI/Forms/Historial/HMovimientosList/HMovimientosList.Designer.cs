namespace GBPColmadoNet.UI.Forms.Historial.HMovimientosList
{
    partial class HMovimientosList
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
            lblProducto = new Label();
            txtProducto = new TextBox();
            btnBuscar = new Button();
            btnLimpiar = new Button();
            pnlContenido = new Panel();
            dgvMovimientos = new DataGridView();
            lblConteo = new Label();
            pnlHerramientas.SuspendLayout();
            flpFiltros.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
            SuspendLayout();
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(1100, 76);
            encabezado.Subtitulo = "Cada cambio de stock: ventas, entradas, salidas y devoluciones, con quién lo hizo.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Movimientos de inventario";
            // 
            // pnlHerramientas
            // 
            pnlHerramientas.BackColor = Color.White;
            pnlHerramientas.Controls.Add(flpFiltros);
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
            flpFiltros.Controls.Add(lblProducto);
            flpFiltros.Controls.Add(txtProducto);
            flpFiltros.Controls.Add(btnBuscar);
            flpFiltros.Controls.Add(btnLimpiar);
            flpFiltros.Dock = DockStyle.Fill;
            flpFiltros.Location = new Point(24, 14);
            flpFiltros.Name = "flpFiltros";
            flpFiltros.Size = new Size(1052, 38);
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
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblProducto.Margin = new Padding(0, 9, 8, 0);
            lblProducto.Name = "lblProducto";
            lblProducto.TabIndex = 4;
            lblProducto.Text = "Producto";
            // 
            // txtProducto
            // 
            txtProducto.Font = new Font("Segoe UI", 11F);
            txtProducto.Margin = new Padding(0, 4, 16, 0);
            txtProducto.Name = "txtProducto";
            txtProducto.PlaceholderText = "Nombre o código";
            txtProducto.Size = new Size(180, 27);
            txtProducto.TabIndex = 5;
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
            // pnlContenido
            // 
            pnlContenido.Controls.Add(dgvMovimientos);
            pnlContenido.Controls.Add(lblConteo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 142);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(24, 20, 24, 8);
            pnlContenido.Size = new Size(1100, 538);
            pnlContenido.TabIndex = 2;
            // 
            // dgvMovimientos
            // 
            dgvMovimientos.AllowUserToAddRows = false;
            dgvMovimientos.AllowUserToDeleteRows = false;
            dgvMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMovimientos.BackgroundColor = Color.White;
            dgvMovimientos.Dock = DockStyle.Fill;
            dgvMovimientos.Location = new Point(24, 20);
            dgvMovimientos.MultiSelect = false;
            dgvMovimientos.Name = "dgvMovimientos";
            dgvMovimientos.ReadOnly = true;
            dgvMovimientos.RowHeadersVisible = false;
            dgvMovimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovimientos.Size = new Size(1052, 482);
            dgvMovimientos.TabIndex = 0;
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
            // HMovimientosList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHerramientas);
            Controls.Add(encabezado);
            MinimumSize = new Size(1100, 560);
            Name = "HMovimientosList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Movimientos de inventario";
            Load += HMovimientosList_Load;
            pnlHerramientas.ResumeLayout(false);
            flpFiltros.ResumeLayout(false);
            flpFiltros.PerformLayout();
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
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
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.TextBox txtProducto;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.DataGridView dgvMovimientos;
        private System.Windows.Forms.Label lblConteo;
    }
}
