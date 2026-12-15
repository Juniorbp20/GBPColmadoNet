namespace GBPColmadoNet.UI.Forms.Inventario.PorRecibir
{
    partial class PorRecibirList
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
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnDesbloquear = new Button();
            btnEntrada = new Button();
            pnlBuscar = new Panel();
            txBuscar = new TextBox();
            pnlContenido = new Panel();
            porRecibirDataGridView = new DataGridView();
            lblConteo = new Label();
            pnlHerramientas.SuspendLayout();
            flpAcciones.SuspendLayout();
            pnlBuscar.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)porRecibirDataGridView).BeginInit();
            SuspendLayout();
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(1100, 76);
            encabezado.Subtitulo = "Mercancía que se espera recibir. Almacén la registra en Entrada de mercancía.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Por recibir";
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
            flpAcciones.Controls.Add(btnAgregar);
            flpAcciones.Controls.Add(btnModificar);
            flpAcciones.Controls.Add(btnEliminar);
            flpAcciones.Controls.Add(btnDesbloquear);
            flpAcciones.Controls.Add(btnEntrada);
            flpAcciones.Dock = DockStyle.Fill;
            flpAcciones.Location = new Point(24, 14);
            flpAcciones.Name = "flpAcciones";
            flpAcciones.Size = new Size(812, 38);
            flpAcciones.TabIndex = 0;
            flpAcciones.WrapContents = false;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.Teal;
            btnAgregar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Margin = new Padding(0, 0, 8, 0);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(92, 36);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Font = new Font("Segoe UI", 9.75F);
            btnModificar.Margin = new Padding(0, 0, 8, 0);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(146, 36);
            btnModificar.TabIndex = 1;
            btnModificar.Text = "Cambiar cantidad";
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
            btnEliminar.Text = "Quitar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnDesbloquear
            // 
            btnDesbloquear.Font = new Font("Segoe UI", 9.75F);
            btnDesbloquear.Margin = new Padding(0, 0, 8, 0);
            btnDesbloquear.Name = "btnDesbloquear";
            btnDesbloquear.Size = new Size(160, 36);
            btnDesbloquear.TabIndex = 3;
            btnDesbloquear.Text = "Desbloquear conteo";
            btnDesbloquear.UseVisualStyleBackColor = true;
            btnDesbloquear.Click += btnDesbloquear_Click;
            // 
            // btnEntrada
            // 
            btnEntrada.Font = new Font("Segoe UI", 9.75F);
            btnEntrada.Margin = new Padding(0, 0, 8, 0);
            btnEntrada.Name = "btnEntrada";
            btnEntrada.Size = new Size(153, 36);
            btnEntrada.TabIndex = 4;
            btnEntrada.Text = "Registrar entrada";
            btnEntrada.UseVisualStyleBackColor = true;
            btnEntrada.Click += btnEntrada_Click;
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
            txBuscar.PlaceholderText = "Producto o código";
            txBuscar.Size = new Size(240, 27);
            txBuscar.TabIndex = 0;
            txBuscar.TextChanged += txBuscar_TextChanged;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(porRecibirDataGridView);
            pnlContenido.Controls.Add(lblConteo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 142);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(24, 20, 24, 8);
            pnlContenido.Size = new Size(1100, 538);
            pnlContenido.TabIndex = 2;
            // 
            // porRecibirDataGridView
            // 
            porRecibirDataGridView.AllowUserToAddRows = false;
            porRecibirDataGridView.AllowUserToDeleteRows = false;
            porRecibirDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            porRecibirDataGridView.BackgroundColor = Color.White;
            porRecibirDataGridView.Dock = DockStyle.Fill;
            porRecibirDataGridView.Location = new Point(24, 20);
            porRecibirDataGridView.MultiSelect = false;
            porRecibirDataGridView.Name = "porRecibirDataGridView";
            porRecibirDataGridView.ReadOnly = true;
            porRecibirDataGridView.RowHeadersVisible = false;
            porRecibirDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            porRecibirDataGridView.Size = new Size(1052, 482);
            porRecibirDataGridView.TabIndex = 0;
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
            // PorRecibirList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHerramientas);
            Controls.Add(encabezado);
            MinimumSize = new Size(900, 560);
            Name = "PorRecibirList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Por recibir";
            Load += PorRecibirList_Load;
            pnlHerramientas.ResumeLayout(false);
            flpAcciones.ResumeLayout(false);
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)porRecibirDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Panel pnlHerramientas;
        private System.Windows.Forms.FlowLayoutPanel flpAcciones;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnDesbloquear;
        private System.Windows.Forms.Button btnEntrada;
        private System.Windows.Forms.Panel pnlBuscar;
        private System.Windows.Forms.TextBox txBuscar;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.DataGridView porRecibirDataGridView;
        private System.Windows.Forms.Label lblConteo;
    }
}
