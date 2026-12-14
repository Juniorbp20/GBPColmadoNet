namespace GBPColmadoNet.UI.Forms.Proveedor
{
    partial class ProveedorList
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
            btnCrearProveedor = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            pnlBuscar = new Panel();
            txBuscarProveedor = new TextBox();
            pnlContenido = new Panel();
            proveedorDataGridView = new DataGridView();
            lblConteo = new Label();
            pnlHerramientas.SuspendLayout();
            flpAcciones.SuspendLayout();
            pnlBuscar.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)proveedorDataGridView).BeginInit();
            SuspendLayout();
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(1100, 76);
            encabezado.Subtitulo = "Proveedores de mercancía. Doble clic para modificar.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Proveedores";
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
            flpAcciones.Controls.Add(btnCrearProveedor);
            flpAcciones.Controls.Add(btnModificar);
            flpAcciones.Controls.Add(btnEliminar);
            flpAcciones.Dock = DockStyle.Fill;
            flpAcciones.Location = new Point(24, 14);
            flpAcciones.Name = "flpAcciones";
            flpAcciones.Size = new Size(812, 38);
            flpAcciones.TabIndex = 0;
            flpAcciones.WrapContents = false;
            // 
            // btnCrearProveedor
            // 
            btnCrearProveedor.BackColor = Color.Teal;
            btnCrearProveedor.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCrearProveedor.ForeColor = Color.White;
            btnCrearProveedor.Margin = new Padding(0, 0, 8, 0);
            btnCrearProveedor.Name = "btnCrearProveedor";
            btnCrearProveedor.Size = new Size(139, 36);
            btnCrearProveedor.TabIndex = 0;
            btnCrearProveedor.Text = "Nuevo proveedor";
            btnCrearProveedor.UseVisualStyleBackColor = false;
            btnCrearProveedor.Click += btnCrearProveedor_Click;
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
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Segoe UI", 9.75F);
            btnEliminar.Margin = new Padding(0, 0, 8, 0);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(92, 36);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // pnlBuscar
            // 
            pnlBuscar.Controls.Add(txBuscarProveedor);
            pnlBuscar.Dock = DockStyle.Right;
            pnlBuscar.Location = new Point(836, 14);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Size = new Size(240, 38);
            pnlBuscar.TabIndex = 1;
            // 
            // txBuscarProveedor
            // 
            txBuscarProveedor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txBuscarProveedor.Font = new Font("Segoe UI", 11F);
            txBuscarProveedor.Location = new Point(0, 4);
            txBuscarProveedor.Name = "txBuscarProveedor";
            txBuscarProveedor.PlaceholderText = "Buscar por nombre o ID";
            txBuscarProveedor.Size = new Size(240, 27);
            txBuscarProveedor.TabIndex = 0;
            txBuscarProveedor.TextChanged += txBuscarProveedor_TextChanged;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(proveedorDataGridView);
            pnlContenido.Controls.Add(lblConteo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 142);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(24, 20, 24, 8);
            pnlContenido.Size = new Size(1100, 538);
            pnlContenido.TabIndex = 2;
            // 
            // proveedorDataGridView
            // 
            proveedorDataGridView.AllowUserToAddRows = false;
            proveedorDataGridView.AllowUserToDeleteRows = false;
            proveedorDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            proveedorDataGridView.BackgroundColor = Color.White;
            proveedorDataGridView.Dock = DockStyle.Fill;
            proveedorDataGridView.Location = new Point(24, 20);
            proveedorDataGridView.MultiSelect = false;
            proveedorDataGridView.Name = "proveedorDataGridView";
            proveedorDataGridView.ReadOnly = true;
            proveedorDataGridView.RowHeadersVisible = false;
            proveedorDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            proveedorDataGridView.Size = new Size(1052, 482);
            proveedorDataGridView.TabIndex = 0;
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
            // ProveedorList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHerramientas);
            Controls.Add(encabezado);
            MinimumSize = new Size(900, 560);
            Name = "ProveedorList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Proveedores";
            Load += ProveedorList_Load;
            pnlHerramientas.ResumeLayout(false);
            flpAcciones.ResumeLayout(false);
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)proveedorDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Panel pnlHerramientas;
        private System.Windows.Forms.FlowLayoutPanel flpAcciones;
        private System.Windows.Forms.Button btnCrearProveedor;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Panel pnlBuscar;
        private System.Windows.Forms.TextBox txBuscarProveedor;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.DataGridView proveedorDataGridView;
        private System.Windows.Forms.Label lblConteo;
    }
}
