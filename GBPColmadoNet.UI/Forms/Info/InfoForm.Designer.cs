namespace GBPColmadoNet.UI.Forms.Ayuda
{
    partial class InfoForm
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
            label1 = new Label();
            lbNombreSistema = new Label();
            label4 = new Label();
            lbVersion = new Label();
            label2 = new Label();
            lbCreador = new Label();
            label3 = new Label();
            lbProfesor = new Label();
            barraAcciones = new GBPColmadoNet.UI.Forms.Controles.BarraAcciones();
            btnCerrar = new Button();
            encabezado = new GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(100, 116, 139);
            label1.Location = new Point(24, 100);
            label1.Name = "label1";
            label1.Size = new Size(140, 28);
            label1.TabIndex = 0;
            label1.Text = "Sistema";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbNombreSistema
            // 
            lbNombreSistema.Font = new Font("Segoe UI", 11F);
            lbNombreSistema.ForeColor = Color.FromArgb(15, 23, 42);
            lbNombreSistema.Location = new Point(164, 100);
            lbNombreSistema.Name = "lbNombreSistema";
            lbNombreSistema.Size = new Size(292, 28);
            lbNombreSistema.TabIndex = 1;
            lbNombreSistema.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(100, 116, 139);
            label4.Location = new Point(24, 136);
            label4.Name = "label4";
            label4.Size = new Size(140, 28);
            label4.TabIndex = 2;
            label4.Text = "Versión";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbVersion
            // 
            lbVersion.Font = new Font("Segoe UI", 11F);
            lbVersion.ForeColor = Color.FromArgb(15, 23, 42);
            lbVersion.Location = new Point(164, 136);
            lbVersion.Name = "lbVersion";
            lbVersion.Size = new Size(292, 28);
            lbVersion.TabIndex = 3;
            lbVersion.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(100, 116, 139);
            label2.Location = new Point(24, 172);
            label2.Name = "label2";
            label2.Size = new Size(140, 28);
            label2.TabIndex = 4;
            label2.Text = "Desarrollado por";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbCreador
            // 
            lbCreador.Font = new Font("Segoe UI", 11F);
            lbCreador.ForeColor = Color.FromArgb(15, 23, 42);
            lbCreador.Location = new Point(164, 172);
            lbCreador.Name = "lbCreador";
            lbCreador.Size = new Size(292, 28);
            lbCreador.TabIndex = 5;
            lbCreador.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(100, 116, 139);
            label3.Location = new Point(24, 208);
            label3.Name = "label3";
            label3.Size = new Size(140, 28);
            label3.TabIndex = 6;
            label3.Text = "Profesor guía";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbProfesor
            // 
            lbProfesor.Font = new Font("Segoe UI", 11F);
            lbProfesor.ForeColor = Color.FromArgb(15, 23, 42);
            lbProfesor.Location = new Point(164, 208);
            lbProfesor.Name = "lbProfesor";
            lbProfesor.Size = new Size(292, 28);
            lbProfesor.TabIndex = 7;
            lbProfesor.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // barraAcciones
            // 
            barraAcciones.Controls.Add(btnCerrar);
            barraAcciones.Dock = DockStyle.Bottom;
            barraAcciones.FlowDirection = FlowDirection.RightToLeft;
            barraAcciones.Location = new Point(0, 256);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Padding = new Padding(16, 14, 16, 14);
            barraAcciones.Size = new Size(480, 68);
            barraAcciones.TabIndex = 90;
            barraAcciones.WrapContents = false;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.Teal;
            btnCerrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.DialogResult = DialogResult.Cancel;
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(110, 40);
            btnCerrar.TabIndex = 0;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(480, 76);
            encabezado.Subtitulo = "Información de la aplicación.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Acerca del sistema";
            // 
            // InfoForm
            // 
            AcceptButton = btnCerrar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCerrar;
            ClientSize = new Size(480, 324);
            Controls.Add(label1);
            Controls.Add(lbNombreSistema);
            Controls.Add(label4);
            Controls.Add(lbVersion);
            Controls.Add(label2);
            Controls.Add(lbCreador);
            Controls.Add(label3);
            Controls.Add(lbProfesor);
            Controls.Add(barraAcciones);
            Controls.Add(encabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "InfoForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Acerca del sistema";
            barraAcciones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbNombreSistema;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbVersion;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbCreador;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbProfesor;
        private GBPColmadoNet.UI.Forms.Controles.BarraAcciones barraAcciones;
        private System.Windows.Forms.Button btnCerrar;
        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
    }
}
