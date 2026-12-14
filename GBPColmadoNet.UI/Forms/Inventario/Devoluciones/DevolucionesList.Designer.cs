namespace GBPColmadoNet.UI.Forms.Inventario.Devoluciones
{
    partial class DevolucionesList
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
            btnRegistrarDevolucion = new Button();
            pnlBuscar = new Panel();
            txBuscarDevolucion = new TextBox();
            pnlContenido = new Panel();
            devolucionDataGridView = new DataGridView();
            lblConteo = new Label();
            pnlHerramientas.SuspendLayout();
            flpAcciones.SuspendLayout();
            pnlBuscar.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)devolucionDataGridView).BeginInit();
            SuspendLayout();
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(1100, 76);
            encabezado.Subtitulo = "Devoluciones registradas de ventas.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Devoluciones";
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
            flpAcciones.Controls.Add(btnRegistrarDevolucion);
            flpAcciones.Dock = DockStyle.Fill;
            flpAcciones.Location = new Point(24, 14);
            flpAcciones.Name = "flpAcciones";
            flpAcciones.Size = new Size(812, 38);
            flpAcciones.TabIndex = 0;
            flpAcciones.WrapContents = false;
            // 
            // btnRegistrarDevolucion
            // 
            btnRegistrarDevolucion.BackColor = Color.Teal;
            btnRegistrarDevolucion.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnRegistrarDevolucion.ForeColor = Color.White;
            btnRegistrarDevolucion.Margin = new Padding(0, 0, 8, 0);
            btnRegistrarDevolucion.Name = "btnRegistrarDevolucion";
            btnRegistrarDevolucion.Size = new Size(174, 36);
            btnRegistrarDevolucion.TabIndex = 0;
            btnRegistrarDevolucion.Text = "Registrar devolución";
            btnRegistrarDevolucion.UseVisualStyleBackColor = false;
            btnRegistrarDevolucion.Click += btnRegistrarDevolucion_Click;
            // 
            // pnlBuscar
            // 
            pnlBuscar.Controls.Add(txBuscarDevolucion);
            pnlBuscar.Dock = DockStyle.Right;
            pnlBuscar.Location = new Point(836, 14);
            pnlBuscar.Name = "pnlBuscar";
            pnlBuscar.Size = new Size(240, 38);
            pnlBuscar.TabIndex = 1;
            // 
            // txBuscarDevolucion
            // 
            txBuscarDevolucion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txBuscarDevolucion.Font = new Font("Segoe UI", 11F);
            txBuscarDevolucion.Location = new Point(0, 4);
            txBuscarDevolucion.Name = "txBuscarDevolucion";
            txBuscarDevolucion.PlaceholderText = "Producto, motivo o venta";
            txBuscarDevolucion.Size = new Size(240, 27);
            txBuscarDevolucion.TabIndex = 0;
            txBuscarDevolucion.TextChanged += txBuscarDevolucion_TextChanged;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(devolucionDataGridView);
            pnlContenido.Controls.Add(lblConteo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 142);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(24, 20, 24, 8);
            pnlContenido.Size = new Size(1100, 538);
            pnlContenido.TabIndex = 2;
            // 
            // devolucionDataGridView
            // 
            devolucionDataGridView.AllowUserToAddRows = false;
            devolucionDataGridView.AllowUserToDeleteRows = false;
            devolucionDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            devolucionDataGridView.BackgroundColor = Color.White;
            devolucionDataGridView.Dock = DockStyle.Fill;
            devolucionDataGridView.Location = new Point(24, 20);
            devolucionDataGridView.MultiSelect = false;
            devolucionDataGridView.Name = "devolucionDataGridView";
            devolucionDataGridView.ReadOnly = true;
            devolucionDataGridView.RowHeadersVisible = false;
            devolucionDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            devolucionDataGridView.Size = new Size(1052, 482);
            devolucionDataGridView.TabIndex = 0;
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
            // DevolucionesList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHerramientas);
            Controls.Add(encabezado);
            MinimumSize = new Size(900, 560);
            Name = "DevolucionesList";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Devoluciones";
            Load += DevolucionesList_Load;
            pnlHerramientas.ResumeLayout(false);
            flpAcciones.ResumeLayout(false);
            pnlBuscar.ResumeLayout(false);
            pnlBuscar.PerformLayout();
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)devolucionDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Panel pnlHerramientas;
        private System.Windows.Forms.FlowLayoutPanel flpAcciones;
        private System.Windows.Forms.Button btnRegistrarDevolucion;
        private System.Windows.Forms.Panel pnlBuscar;
        private System.Windows.Forms.TextBox txBuscarDevolucion;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.DataGridView devolucionDataGridView;
        private System.Windows.Forms.Label lblConteo;
    }
}
