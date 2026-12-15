namespace GBPColmadoNet.UI.Forms.Inventario.ESForm
{
    partial class ListarProductosList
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
            btnCreaProductos = new Button();
            btnModificar = new Button();
            btnEntradaProductos = new Button();
            lbSalidaProductoss = new Button();
            btnMovimientos = new Button();
            btnAbrirPaquete = new Button();
            btnELiminar = new Button();
            btnToggleVista = new Button();
            pnlBuscar = new Panel();
            txBuscarProducto = new TextBox();
            pnlContenido = new Panel();
            productoDataGridView = new DataGridView();
            lblConteo = new Label();
            pnlHerramientas.SuspendLayout();
            flpAcciones.SuspendLayout();
            pnlBuscar.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)productoDataGridView).BeginInit();
            SuspendLayout();
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(1100, 76);
            encabezado.Subtitulo = "Consulta y administra el inventario. Doble clic para modificar.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Productos";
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
            flpAcciones.Controls.Add(btnCreaProductos);
            flpAcciones.Controls.Add(btnModificar);
            flpAcciones.Controls.Add(btnEntradaProductos);
            flpAcciones.Controls.Add(lbSalidaProductoss);
            flpAcciones.Controls.Add(btnMovimientos);
            flpAcciones.Controls.Add(btnAbrirPaquete);
            flpAcciones.Controls.Add(btnELiminar);
            flpAcciones.Controls.Add(btnToggleVista);
            flpAcciones.Dock = DockStyle.Fill;
            flpAcciones.Location = new Point(24, 14);
            flpAcciones.Name = "flpAcciones";
            flpAcciones.Size = new Size(812, 38);
            flpAcciones.TabIndex = 0;
            flpAcciones.WrapContents = false;
            // 
            // btnCreaProductos
            // 
            btnCreaProductos.BackColor = Color.Teal;
            btnCreaProductos.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCreaProductos.ForeColor = Color.White;
            btnCreaProductos.Margin = new Padding(0, 0, 8, 0);
            btnCreaProductos.Name = "btnCreaProductos";
            btnCreaProductos.Size = new Size(132, 36);
            btnCreaProductos.TabIndex = 0;
            btnCreaProductos.Text = "Nuevo producto";
            btnCreaProductos.UseVisualStyleBackColor = false;
            btnCreaProductos.Click += btnEntrada_Click;
            // 
            // btnModificar
            // 
            btnModificar.Font = new Font("Segoe UI", 9.75F);
            btnModificar.Margin = new Padding(0, 0, 8, 0);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(97, 36);
            btnModificar.TabIndex = 1;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEntradaProductos
            // 
            btnEntradaProductos.Font = new Font("Segoe UI", 9.75F);
            btnEntradaProductos.Margin = new Padding(0, 0, 8, 0);
            btnEntradaProductos.Name = "btnEntradaProductos";
            btnEntradaProductos.Size = new Size(92, 36);
            btnEntradaProductos.TabIndex = 2;
            btnEntradaProductos.Text = "Entrada";
            btnEntradaProductos.UseVisualStyleBackColor = true;
            btnEntradaProductos.Click += btnSalida_Click;
            // 
            // lbSalidaProductoss
            // 
            lbSalidaProductoss.Font = new Font("Segoe UI", 9.75F);
            lbSalidaProductoss.Margin = new Padding(0, 0, 8, 0);
            lbSalidaProductoss.Name = "lbSalidaProductoss";
            lbSalidaProductoss.Size = new Size(92, 36);
            lbSalidaProductoss.TabIndex = 3;
            lbSalidaProductoss.Text = "Salida";
            lbSalidaProductoss.UseVisualStyleBackColor = true;
            lbSalidaProductoss.Click += lbSalidaProductoss_Click;
            // 
            // btnMovimientos
            // 
            btnMovimientos.Font = new Font("Segoe UI", 9.75F);
            btnMovimientos.Margin = new Padding(0, 0, 8, 0);
            btnMovimientos.Name = "btnMovimientos";
            btnMovimientos.Size = new Size(111, 36);
            btnMovimientos.TabIndex = 4;
            btnMovimientos.Text = "Movimientos";
            btnMovimientos.UseVisualStyleBackColor = true;
            btnMovimientos.Click += btnMovimientos_Click;
            // 
            // btnAbrirPaquete
            // 
            btnAbrirPaquete.Font = new Font("Segoe UI", 9.75F);
            btnAbrirPaquete.Margin = new Padding(0, 0, 8, 0);
            btnAbrirPaquete.Name = "btnAbrirPaquete";
            btnAbrirPaquete.Size = new Size(125, 36);
            btnAbrirPaquete.TabIndex = 5;
            btnAbrirPaquete.Text = "Abrir paquete";
            btnAbrirPaquete.UseVisualStyleBackColor = true;
            btnAbrirPaquete.Click += btnAbrirPaquete_Click;
            // 
            // btnELiminar
            // 
            btnELiminar.Font = new Font("Segoe UI", 9.75F);
            btnELiminar.Margin = new Padding(0, 0, 8, 0);
            btnELiminar.Name = "btnELiminar";
            btnELiminar.Size = new Size(104, 36);
            btnELiminar.TabIndex = 6;
            btnELiminar.Text = "Desactivar";
            btnELiminar.UseVisualStyleBackColor = true;
            btnELiminar.Click += btnELiminar_Click;
            // 
            // btnToggleVista
            // 
            btnToggleVista.Font = new Font("Segoe UI", 9.75F);
            btnToggleVista.Margin = new Padding(0, 0, 8, 0);
            btnToggleVista.Name = "btnToggleVista";
            btnToggleVista.Size = new Size(125, 36);
            btnToggleVista.TabIndex = 7;
            btnToggleVista.Text = "Ver inactivos";
            btnToggleVista.UseVisualStyleBackColor = true;
            btnToggleVista.Click += btnToggleVista_Click;
            // 
            // pnlBuscar
            // 
            pnlBuscar.Controls.Add(txBuscarProducto);
            pnlBuscar.Dock = DockStyle.Right;
            pnlBuscar.Location = new Point(836, 14);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Size = new Size(240, 38);
            pnlBuscar.TabIndex = 1;
            // 
            // txBuscarProducto
            // 
            txBuscarProducto.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txBuscarProducto.Font = new Font("Segoe UI", 11F);
            txBuscarProducto.Location = new Point(0, 4);
            txBuscarProducto.Name = "txBuscarProducto";
            txBuscarProducto.PlaceholderText = "Nombre, código o ID";
            txBuscarProducto.Size = new Size(240, 27);
            txBuscarProducto.TabIndex = 0;
            txBuscarProducto.TextChanged += txBuscarProducto_TextChanged;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(productoDataGridView);
            pnlContenido.Controls.Add(lblConteo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 142);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(24, 20, 24, 8);
            pnlContenido.Size = new Size(1100, 538);
            pnlContenido.TabIndex = 2;
            // 
            // productoDataGridView
            // 
            productoDataGridView.AllowUserToAddRows = false;
            productoDataGridView.AllowUserToDeleteRows = false;
            productoDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            productoDataGridView.BackgroundColor = Color.White;
            productoDataGridView.Dock = DockStyle.Fill;
            productoDataGridView.Location = new Point(24, 20);
            productoDataGridView.MultiSelect = false;
            productoDataGridView.Name = "productoDataGridView";
            productoDataGridView.ReadOnly = true;
            productoDataGridView.RowHeadersVisible = false;
            productoDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            productoDataGridView.Size = new Size(1052, 482);
            productoDataGridView.TabIndex = 0;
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
            // ListarProductosList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHerramientas);
            Controls.Add(encabezado);
            MinimumSize = new Size(1160, 560);
            Name = "ListarProductosList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Productos";
            Load += ESList_Load;
            pnlHerramientas.ResumeLayout(false);
            flpAcciones.ResumeLayout(false);
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)productoDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Panel pnlHerramientas;
        private System.Windows.Forms.FlowLayoutPanel flpAcciones;
        private System.Windows.Forms.Button btnCreaProductos;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEntradaProductos;
        private System.Windows.Forms.Button lbSalidaProductoss;
        private System.Windows.Forms.Button btnMovimientos;
        private System.Windows.Forms.Button btnAbrirPaquete;
        private System.Windows.Forms.Button btnELiminar;
        private System.Windows.Forms.Button btnToggleVista;
        private System.Windows.Forms.Panel pnlBuscar;
        private System.Windows.Forms.TextBox txBuscarProducto;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.DataGridView productoDataGridView;
        private System.Windows.Forms.Label lblConteo;
    }
}
