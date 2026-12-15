namespace GBPColmadoNet.UI.Forms.Inventario.ESForm
{
    partial class ImportarInventarioForm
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
            btnElegir = new Button();
            btnImportar = new Button();
            btnSoloErrores = new Button();
            btnPlantilla = new Button();
            pnlContenido = new Panel();
            vistaPreviaDataGridView = new DataGridView();
            lblConteo = new Label();
            pnlHerramientas.SuspendLayout();
            flpAcciones.SuspendLayout();
            pnlContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)vistaPreviaDataGridView).BeginInit();
            SuspendLayout();
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(1100, 76);
            encabezado.Subtitulo = "Carga productos desde Excel (.xlsx) o texto (.csv, .txt). Revise la vista previa antes de importar.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Importar inventario";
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
            flpAcciones.Controls.Add(btnElegir);
            flpAcciones.Controls.Add(btnImportar);
            flpAcciones.Controls.Add(btnSoloErrores);
            flpAcciones.Controls.Add(btnPlantilla);
            flpAcciones.Dock = DockStyle.Fill;
            flpAcciones.Location = new Point(24, 14);
            flpAcciones.Name = "flpAcciones";
            flpAcciones.Size = new Size(1052, 38);
            flpAcciones.TabIndex = 0;
            flpAcciones.WrapContents = false;
            // 
            // btnElegir
            // 
            btnElegir.BackColor = Color.Teal;
            btnElegir.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnElegir.ForeColor = Color.White;
            btnElegir.Margin = new Padding(0, 0, 8, 0);
            btnElegir.Name = "btnElegir";
            btnElegir.Size = new Size(153, 36);
            btnElegir.TabIndex = 0;
            btnElegir.Text = "Elegir archivo...";
            btnElegir.UseVisualStyleBackColor = false;
            btnElegir.Click += btnElegir_Click;
            // 
            // btnImportar
            // 
            btnImportar.Font = new Font("Segoe UI", 9.75F);
            btnImportar.Margin = new Padding(0, 0, 8, 0);
            btnImportar.Name = "btnImportar";
            btnImportar.Size = new Size(92, 36);
            btnImportar.TabIndex = 1;
            btnImportar.Text = "Importar";
            btnImportar.UseVisualStyleBackColor = true;
            btnImportar.Click += btnImportar_Click;
            // 
            // btnSoloErrores
            // 
            btnSoloErrores.Font = new Font("Segoe UI", 9.75F);
            btnSoloErrores.Margin = new Padding(0, 0, 8, 0);
            btnSoloErrores.Name = "btnSoloErrores";
            btnSoloErrores.Size = new Size(146, 36);
            btnSoloErrores.TabIndex = 2;
            btnSoloErrores.Text = "Ver solo errores";
            btnSoloErrores.UseVisualStyleBackColor = true;
            btnSoloErrores.Click += btnSoloErrores_Click;
            // 
            // btnPlantilla
            // 
            btnPlantilla.Font = new Font("Segoe UI", 9.75F);
            btnPlantilla.Margin = new Padding(0, 0, 8, 0);
            btnPlantilla.Name = "btnPlantilla";
            btnPlantilla.Size = new Size(167, 36);
            btnPlantilla.TabIndex = 3;
            btnPlantilla.Text = "Descargar plantilla";
            btnPlantilla.UseVisualStyleBackColor = true;
            btnPlantilla.Click += btnPlantilla_Click;
            // 
            // pnlContenido
            // 
            pnlContenido.Controls.Add(vistaPreviaDataGridView);
            pnlContenido.Controls.Add(lblConteo);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 142);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(24, 20, 24, 8);
            pnlContenido.Size = new Size(1100, 538);
            pnlContenido.TabIndex = 2;
            // 
            // vistaPreviaDataGridView
            // 
            vistaPreviaDataGridView.AllowUserToAddRows = false;
            vistaPreviaDataGridView.AllowUserToDeleteRows = false;
            vistaPreviaDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            vistaPreviaDataGridView.BackgroundColor = Color.White;
            vistaPreviaDataGridView.Dock = DockStyle.Fill;
            vistaPreviaDataGridView.Location = new Point(24, 20);
            vistaPreviaDataGridView.MultiSelect = false;
            vistaPreviaDataGridView.Name = "vistaPreviaDataGridView";
            vistaPreviaDataGridView.ReadOnly = true;
            vistaPreviaDataGridView.RowHeadersVisible = false;
            vistaPreviaDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            vistaPreviaDataGridView.Size = new Size(1052, 482);
            vistaPreviaDataGridView.TabIndex = 0;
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
            // ImportarInventarioForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1100, 680);
            Controls.Add(pnlContenido);
            Controls.Add(pnlHerramientas);
            Controls.Add(encabezado);
            MinimumSize = new Size(1100, 560);
            Name = "ImportarInventarioForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Importar inventario";
            Load += ImportarInventarioForm_Load;
            pnlHerramientas.ResumeLayout(false);
            flpAcciones.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)vistaPreviaDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Panel pnlHerramientas;
        private System.Windows.Forms.FlowLayoutPanel flpAcciones;
        private System.Windows.Forms.Button btnElegir;
        private System.Windows.Forms.Button btnImportar;
        private System.Windows.Forms.Button btnSoloErrores;
        private System.Windows.Forms.Button btnPlantilla;
        private System.Windows.Forms.Panel pnlContenido;
        private System.Windows.Forms.DataGridView vistaPreviaDataGridView;
        private System.Windows.Forms.Label lblConteo;
    }
}
