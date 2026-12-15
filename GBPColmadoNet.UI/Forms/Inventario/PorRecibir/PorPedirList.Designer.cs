namespace GBPColmadoNet.UI.Forms.Inventario.PorRecibir
{
    partial class PorPedirList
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
            btnPedir = new Button();
            btnModificar = new Button();
            btnAbrirPaquete = new Button();
            btnExportar = new Button();
            btnRefrescar = new Button();
            pnlBuscar = new Panel();
            txBuscar = new TextBox();
            pnlContenido = new Panel();
            porPedirDataGridView = new DataGridView();
            lblConteo = new Label();
            pnlHerramientas.SuspendLayout();
            flpAcciones.SuspendLayout();
            pnlBuscar.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)porPedirDataGridView).BeginInit();
            SuspendLayout();
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(1100, 76);
            encabezado.Subtitulo = "Productos en su stock mínimo o por debajo, agrupados por proveedor.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Por pedir";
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
            flpAcciones.Controls.Add(btnPedir);
            flpAcciones.Controls.Add(btnModificar);
            flpAcciones.Controls.Add(btnAbrirPaquete);
            flpAcciones.Controls.Add(btnExportar);
            flpAcciones.Controls.Add(btnRefrescar);
            flpAcciones.Dock = DockStyle.Fill;
            flpAcciones.Location = new Point(24, 14);
            flpAcciones.Name = "flpAcciones";
            flpAcciones.Size = new Size(812, 38);
            flpAcciones.TabIndex = 0;
            flpAcciones.WrapContents = false;
            // 
            // btnPedir
            // 
            btnPedir.BackColor = Color.Teal;
            btnPedir.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnPedir.ForeColor = Color.White;
            btnPedir.Margin = new Padding(0, 0, 8, 0);
            btnPedir.Name = "btnPedir";
            btnPedir.Size = new Size(167, 36);
            btnPedir.TabIndex = 0;
            btnPedir.Text = "Pasar a Por recibir";
            btnPedir.UseVisualStyleBackColor = false;
            btnPedir.Click += btnPedir_Click;
            // 
            // btnModificar
            // 
            btnModificar.Font = new Font("Segoe UI", 9.75F);
            btnModificar.Margin = new Padding(0, 0, 8, 0);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(160, 36);
            btnModificar.TabIndex = 1;
            btnModificar.Text = "Modificar producto";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnAbrirPaquete
            // 
            btnAbrirPaquete.Font = new Font("Segoe UI", 9.75F);
            btnAbrirPaquete.Margin = new Padding(0, 0, 8, 0);
            btnAbrirPaquete.Name = "btnAbrirPaquete";
            btnAbrirPaquete.Size = new Size(125, 36);
            btnAbrirPaquete.TabIndex = 2;
            btnAbrirPaquete.Text = "Abrir paquete";
            btnAbrirPaquete.UseVisualStyleBackColor = true;
            btnAbrirPaquete.Click += btnAbrirPaquete_Click;
            // 
            // btnExportar
            // 
            btnExportar.Font = new Font("Segoe UI", 9.75F);
            btnExportar.Margin = new Padding(0, 0, 8, 0);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(92, 36);
            btnExportar.TabIndex = 3;
            btnExportar.Text = "Exportar";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Font = new Font("Segoe UI", 9.75F);
            btnRefrescar.Margin = new Padding(0, 0, 8, 0);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(97, 36);
            btnRefrescar.TabIndex = 4;
            btnRefrescar.Text = "Refrescar";
            btnRefrescar.UseVisualStyleBackColor = true;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // pnlBuscar
            // 
            pnlBuscar.Controls.Add(txBuscar);
            pnlBuscar.Dock = DockStyle.Right;
            pnlBuscar.Location = new Point(836, 14);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Size = new Size(240, 38);
            pnlBuscar.TabIndex = 1;
            // 
            // txBuscar
            // 
            txBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txBuscar.Font = new Font("Segoe UI", 11F);
            txBuscar.Location = new Point(0, 4);
            txBuscar.Name = "txBuscar";
            txBuscar.PlaceholderText = "Producto, código o proveedor";
            txBuscar.Size = new Size(240, 27);
            txBuscar.TabIndex = 0;
            txBuscar.TextChanged += txBuscar_TextChanged;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(porPedirDataGridView);
            pnlContenido.Controls.Add(lblConteo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 142);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(24, 20, 24, 8);
            pnlContenido.Size = new Size(1100, 538);
            pnlContenido.TabIndex = 2;
            // 
            // porPedirDataGridView
            // 
            porPedirDataGridView.AllowUserToAddRows = false;
            porPedirDataGridView.AllowUserToDeleteRows = false;
            porPedirDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            porPedirDataGridView.BackgroundColor = Color.White;
            porPedirDataGridView.Dock = DockStyle.Fill;
            porPedirDataGridView.Location = new Point(24, 20);
            porPedirDataGridView.MultiSelect = false;
            porPedirDataGridView.Name = "porPedirDataGridView";
            porPedirDataGridView.ReadOnly = true;
            porPedirDataGridView.RowHeadersVisible = false;
            porPedirDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            porPedirDataGridView.Size = new Size(1052, 482);
            porPedirDataGridView.TabIndex = 0;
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
            // PorPedirList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHerramientas);
            Controls.Add(encabezado);
            MinimumSize = new Size(900, 560);
            Name = "PorPedirList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Por pedir";
            Load += PorPedirList_Load;
            pnlHerramientas.ResumeLayout(false);
            flpAcciones.ResumeLayout(false);
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)porPedirDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Panel pnlHerramientas;
        private System.Windows.Forms.FlowLayoutPanel flpAcciones;
        private System.Windows.Forms.Button btnPedir;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnAbrirPaquete;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Panel pnlBuscar;
        private System.Windows.Forms.TextBox txBuscar;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.DataGridView porPedirDataGridView;
        private System.Windows.Forms.Label lblConteo;
    }
}
