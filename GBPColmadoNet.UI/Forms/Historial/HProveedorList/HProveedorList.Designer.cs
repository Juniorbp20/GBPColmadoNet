namespace GBPColmadoNet.UI.Forms.Historial.HProveedorList
{
    partial class HProveedorList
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
            lblBuscar = new Label();
            txtBusquedaProveedor = new TextBox();
            btnBuscar = new Button();
            btnLimpiar = new Button();
            pnlContenido = new Panel();
            dgvHistorialProveedor = new DataGridView();
            lblConteo = new Label();
            pnlHerramientas.SuspendLayout();
            flpFiltros.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorialProveedor).BeginInit();
            SuspendLayout();
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(1100, 76);
            encabezado.Subtitulo = "Productos de cada proveedor con sus precios y stock.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Historial de proveedores";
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
            flpFiltros.Controls.Add(lblBuscar);
            flpFiltros.Controls.Add(txtBusquedaProveedor);
            flpFiltros.Controls.Add(btnBuscar);
            flpFiltros.Controls.Add(btnLimpiar);
            flpFiltros.Dock = DockStyle.Fill;
            flpFiltros.Location = new Point(24, 14);
            flpFiltros.Name = "flpFiltros";
            flpFiltros.Size = new Size(1052, 38);
            flpFiltros.TabIndex = 0;
            flpFiltros.WrapContents = false;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblBuscar.Margin = new Padding(0, 9, 8, 0);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.TabIndex = 0;
            lblBuscar.Text = "Proveedor";
            // 
            // txtBusquedaProveedor
            // 
            txtBusquedaProveedor.Font = new Font("Segoe UI", 11F);
            txtBusquedaProveedor.Margin = new Padding(0, 4, 16, 0);
            txtBusquedaProveedor.Name = "txtBusquedaProveedor";
            txtBusquedaProveedor.PlaceholderText = "Nombre o ID del proveedor";
            txtBusquedaProveedor.Size = new Size(260, 27);
            txtBusquedaProveedor.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.Teal;
            btnBuscar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Margin = new Padding(0, 0, 8, 0);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(92, 36);
            btnBuscar.TabIndex = 2;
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
            btnLimpiar.TabIndex = 3;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(dgvHistorialProveedor);
            pnlContenido.Controls.Add(lblConteo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 142);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(24, 20, 24, 8);
            pnlContenido.Size = new Size(1100, 538);
            pnlContenido.TabIndex = 2;
            // 
            // dgvHistorialProveedor
            // 
            dgvHistorialProveedor.AllowUserToAddRows = false;
            dgvHistorialProveedor.AllowUserToDeleteRows = false;
            dgvHistorialProveedor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorialProveedor.BackgroundColor = Color.White;
            dgvHistorialProveedor.Dock = DockStyle.Fill;
            dgvHistorialProveedor.Location = new Point(24, 20);
            dgvHistorialProveedor.MultiSelect = false;
            dgvHistorialProveedor.Name = "dgvHistorialProveedor";
            dgvHistorialProveedor.ReadOnly = true;
            dgvHistorialProveedor.RowHeadersVisible = false;
            dgvHistorialProveedor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorialProveedor.Size = new Size(1052, 482);
            dgvHistorialProveedor.TabIndex = 0;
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
            // HProveedorList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHerramientas);
            Controls.Add(encabezado);
            MinimumSize = new Size(900, 560);
            Name = "HProveedorList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Historial de proveedores";
            Load += HProveedorList_Load;
            pnlHerramientas.ResumeLayout(false);
            flpFiltros.ResumeLayout(false);
            flpFiltros.PerformLayout();
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistorialProveedor).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Panel pnlHerramientas;
        private System.Windows.Forms.FlowLayoutPanel flpFiltros;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBusquedaProveedor;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.DataGridView dgvHistorialProveedor;
        private System.Windows.Forms.Label lblConteo;
    }
}
