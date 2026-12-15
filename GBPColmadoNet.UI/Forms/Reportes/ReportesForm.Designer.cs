namespace GBPColmadoNet.UI.Forms.Reportes
{
    partial class ReportesForm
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
            btnHoy = new Button();
            btnSemana = new Button();
            btnMes = new Button();
            btnMesPasado = new Button();
            btnExportar = new Button();
            pnlContenido = new Panel();
            reporteDataGridView = new DataGridView();
            lblConteo = new Label();
            pnlHerramientas.SuspendLayout();
            flpAcciones.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)reporteDataGridView).BeginInit();
            SuspendLayout();
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(1100, 76);
            encabezado.Subtitulo = "Ventas, ganancias e inventario del período elegido.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Reportes";
            // 
            // pnlHerramientas
            // 
            pnlHerramientas.BackColor = Color.White;
            pnlHerramientas.Controls.Add(flpAcciones);
            pnlHerramientas.Dock = DockStyle.Top;
            pnlHerramientas.Location = new Point(0, 76);
            pnlHerramientas.Name = "pnlHerramientas";
            pnlHerramientas.Padding = new Padding(24, 14, 24, 14);
            pnlHerramientas.Size = new Size(1100, 66);
            pnlHerramientas.TabIndex = 1;
            // 
            // flpAcciones
            // 
            flpAcciones.Controls.Add(btnHoy);
            flpAcciones.Controls.Add(btnSemana);
            flpAcciones.Controls.Add(btnMes);
            flpAcciones.Controls.Add(btnMesPasado);
            flpAcciones.Controls.Add(btnExportar);
            flpAcciones.Dock = DockStyle.Fill;
            flpAcciones.Location = new Point(24, 14);
            flpAcciones.Name = "flpAcciones";
            flpAcciones.Size = new Size(1052, 38);
            flpAcciones.TabIndex = 0;
            flpAcciones.WrapContents = false;
            // 
            // btnHoy
            // 
            btnHoy.Font = new Font("Segoe UI", 9.75F);
            btnHoy.Margin = new Padding(0, 0, 8, 0);
            btnHoy.Name = "btnHoy";
            btnHoy.Size = new Size(92, 36);
            btnHoy.TabIndex = 0;
            btnHoy.Text = "Hoy";
            btnHoy.UseVisualStyleBackColor = true;
            btnHoy.Click += btnHoy_Click;
            // 
            // btnSemana
            // 
            btnSemana.Font = new Font("Segoe UI", 9.75F);
            btnSemana.Margin = new Padding(0, 0, 8, 0);
            btnSemana.Name = "btnSemana";
            btnSemana.Size = new Size(111, 36);
            btnSemana.TabIndex = 1;
            btnSemana.Text = "Esta semana";
            btnSemana.UseVisualStyleBackColor = true;
            btnSemana.Click += btnSemana_Click;
            // 
            // btnMes
            // 
            btnMes.Font = new Font("Segoe UI", 9.75F);
            btnMes.Margin = new Padding(0, 0, 8, 0);
            btnMes.Name = "btnMes";
            btnMes.Size = new Size(92, 36);
            btnMes.TabIndex = 2;
            btnMes.Text = "Este mes";
            btnMes.UseVisualStyleBackColor = true;
            btnMes.Click += btnMes_Click;
            // 
            // btnMesPasado
            // 
            btnMesPasado.Font = new Font("Segoe UI", 9.75F);
            btnMesPasado.Margin = new Padding(0, 0, 8, 0);
            btnMesPasado.Name = "btnMesPasado";
            btnMesPasado.Size = new Size(104, 36);
            btnMesPasado.TabIndex = 3;
            btnMesPasado.Text = "Mes pasado";
            btnMesPasado.UseVisualStyleBackColor = true;
            btnMesPasado.Click += btnMesPasado_Click;
            // 
            // btnExportar
            // 
            btnExportar.BackColor = Color.Teal;
            btnExportar.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnExportar.ForeColor = Color.White;
            btnExportar.Margin = new Padding(0, 0, 8, 0);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(92, 36);
            btnExportar.TabIndex = 4;
            btnExportar.Text = "Exportar";
            btnExportar.UseVisualStyleBackColor = false;
            btnExportar.Click += btnExportar_Click;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(reporteDataGridView);
            pnlContenido.Controls.Add(lblConteo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 142);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(24, 20, 24, 8);
            pnlContenido.Size = new Size(1100, 538);
            pnlContenido.TabIndex = 2;
            // 
            // reporteDataGridView
            // 
            reporteDataGridView.AllowUserToAddRows = false;
            reporteDataGridView.AllowUserToDeleteRows = false;
            reporteDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            reporteDataGridView.BackgroundColor = Color.White;
            reporteDataGridView.Dock = DockStyle.Fill;
            reporteDataGridView.Location = new Point(24, 20);
            reporteDataGridView.MultiSelect = false;
            reporteDataGridView.Name = "reporteDataGridView";
            reporteDataGridView.ReadOnly = true;
            reporteDataGridView.RowHeadersVisible = false;
            reporteDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            reporteDataGridView.Size = new Size(1052, 482);
            reporteDataGridView.TabIndex = 0;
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
            // ReportesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHerramientas);
            Controls.Add(encabezado);
            MinimumSize = new Size(1180, 560);
            Name = "ReportesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reportes";
            Load += ReportesForm_Load;
            pnlHerramientas.ResumeLayout(false);
            flpAcciones.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)reporteDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Panel pnlHerramientas;
        private System.Windows.Forms.FlowLayoutPanel flpAcciones;
        private System.Windows.Forms.Button btnHoy;
        private System.Windows.Forms.Button btnSemana;
        private System.Windows.Forms.Button btnMes;
        private System.Windows.Forms.Button btnMesPasado;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.DataGridView reporteDataGridView;
        private System.Windows.Forms.Label lblConteo;
    }
}
