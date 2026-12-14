namespace GBPColmadoNet.UI.Forms.Clientes
{
    partial class ClienteList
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
            btnCrearCliente = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            pnlBuscar = new Panel();
            txBuscarCliente = new TextBox();
            pnlContenido = new Panel();
            clienteDataGridView = new DataGridView();
            lblConteo = new Label();
            pnlHerramientas.SuspendLayout();
            flpAcciones.SuspendLayout();
            pnlBuscar.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)clienteDataGridView).BeginInit();
            SuspendLayout();
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(1100, 76);
            encabezado.Subtitulo = "Clientes registrados para ventas a crédito. Doble clic para modificar.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Clientes";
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
            flpAcciones.Controls.Add(btnCrearCliente);
            flpAcciones.Controls.Add(btnModificar);
            flpAcciones.Controls.Add(btnEliminar);
            flpAcciones.Dock = DockStyle.Fill;
            flpAcciones.Location = new Point(24, 14);
            flpAcciones.Name = "flpAcciones";
            flpAcciones.Size = new Size(812, 38);
            flpAcciones.TabIndex = 0;
            flpAcciones.WrapContents = false;
            // 
            // btnCrearCliente
            // 
            btnCrearCliente.BackColor = Color.Teal;
            btnCrearCliente.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCrearCliente.ForeColor = Color.White;
            btnCrearCliente.Margin = new Padding(0, 0, 8, 0);
            btnCrearCliente.Name = "btnCrearCliente";
            btnCrearCliente.Size = new Size(125, 36);
            btnCrearCliente.TabIndex = 0;
            btnCrearCliente.Text = "Nuevo cliente";
            btnCrearCliente.UseVisualStyleBackColor = false;
            btnCrearCliente.Click += btnCrearCliente_Click;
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
            pnlBuscar.Controls.Add(txBuscarCliente);
            pnlBuscar.Dock = DockStyle.Right;
            pnlBuscar.Location = new Point(836, 14);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Size = new Size(240, 38);
            pnlBuscar.TabIndex = 1;
            // 
            // txBuscarCliente
            // 
            txBuscarCliente.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txBuscarCliente.Font = new Font("Segoe UI", 11F);
            txBuscarCliente.Location = new Point(0, 4);
            txBuscarCliente.Name = "txBuscarCliente";
            txBuscarCliente.PlaceholderText = "Buscar por nombre o ID";
            txBuscarCliente.Size = new Size(240, 27);
            txBuscarCliente.TabIndex = 0;
            txBuscarCliente.TextChanged += txBuscarCliente_TextChanged;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(clienteDataGridView);
            pnlContenido.Controls.Add(lblConteo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 142);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(24, 20, 24, 8);
            pnlContenido.Size = new Size(1100, 538);
            pnlContenido.TabIndex = 2;
            // 
            // clienteDataGridView
            // 
            clienteDataGridView.AllowUserToAddRows = false;
            clienteDataGridView.AllowUserToDeleteRows = false;
            clienteDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            clienteDataGridView.BackgroundColor = Color.White;
            clienteDataGridView.Dock = DockStyle.Fill;
            clienteDataGridView.Location = new Point(24, 20);
            clienteDataGridView.MultiSelect = false;
            clienteDataGridView.Name = "clienteDataGridView";
            clienteDataGridView.ReadOnly = true;
            clienteDataGridView.RowHeadersVisible = false;
            clienteDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            clienteDataGridView.Size = new Size(1052, 482);
            clienteDataGridView.TabIndex = 0;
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
            // ClienteList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHerramientas);
            Controls.Add(encabezado);
            MinimumSize = new Size(900, 560);
            Name = "ClienteList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clientes";
            Load += ClienteList_Load;
            pnlHerramientas.ResumeLayout(false);
            flpAcciones.ResumeLayout(false);
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)clienteDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Panel pnlHerramientas;
        private System.Windows.Forms.FlowLayoutPanel flpAcciones;
        private System.Windows.Forms.Button btnCrearCliente;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Panel pnlBuscar;
        private System.Windows.Forms.TextBox txBuscarCliente;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.DataGridView clienteDataGridView;
        private System.Windows.Forms.Label lblConteo;
    }
}
