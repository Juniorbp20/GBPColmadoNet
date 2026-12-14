using System;
using System.Drawing;
using System.Windows.Forms;

namespace GBPColmadoNet
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                _timer.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// La interfaz se construye en código (ver ConstruirInterfaz en MainForm.cs) porque
        /// se reorganiza según el tamaño de la ventana.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            SuspendLayout();
            //
            // MainForm
            //
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1280, 760);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema Colmado GBPColmadoNet";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            ResumeLayout(false);
        }

        #endregion
    }
}
