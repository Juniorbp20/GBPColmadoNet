namespace GBPColmadoNet.UI.Forms.Inventario.ESForm
{
    partial class ModificarInventarioForm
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
            components = new System.ComponentModel.Container();
            lbCodigoBarra = new Label();
            txCodigoBarras = new TextBox();
            lbCategoria = new Label();
            CboxCategoria = new ComboBox();
            lbNombreProducto = new Label();
            txNombreProducto = new TextBox();
            lbUnidad = new Label();
            cmbUnidad = new ComboBox();
            lbUnidadesPaquete = new Label();
            numUnidadesPaquete = new NumericUpDown();
            lbPrecioCompra = new Label();
            numericUpDownPrecioCompra = new NumericUpDown();
            lbPrecioVenta = new Label();
            numericUpDownPrecioVenta = new NumericUpDown();
            lbItbis = new Label();
            EbtnNoItebis = new RadioButton();
            RbtnItbis10 = new RadioButton();
            RbtnItbis18 = new RadioButton();
            RbtnItebis28 = new RadioButton();
            lbInfoItbis = new Label();
            lbVentaFinalItbis = new Label();
            lbGanancia = new Label();
            lbProveedor = new Label();
            CboxProveedor = new ComboBox();
            lbStock = new Label();
            numericUpDownStock = new NumericUpDown();
            lbPorRecibir = new Label();
            numericPorRecibir = new NumericUpDown();
            lbAvisoStock = new Label();
            chkActivo = new CheckBox();
            barraAcciones = new GBPColmadoNet.UI.Forms.Controles.BarraAcciones();
            btnGuardar = new Button();
            btnLimpiarFormulario = new Button();
            btnCerrar = new Button();
            encabezado = new GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario();
            ((System.ComponentModel.ISupportInitialize)numUnidadesPaquete).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrecioCompra).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrecioVenta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericPorRecibir).BeginInit();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // lbCodigoBarra
            // 
            lbCodigoBarra.AutoSize = true;
            lbCodigoBarra.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbCodigoBarra.ForeColor = Color.FromArgb(15, 23, 42);
            lbCodigoBarra.Location = new Point(22, 94);
            lbCodigoBarra.Name = "lbCodigoBarra";
            lbCodigoBarra.TabIndex = 0;
            lbCodigoBarra.Text = "Código de barras";
            // 
            // txCodigoBarras
            // 
            txCodigoBarras.Font = new Font("Segoe UI", 10F);
            txCodigoBarras.Location = new Point(24, 116);
            txCodigoBarras.Name = "txCodigoBarras";
            txCodigoBarras.Size = new Size(348, 27);
            txCodigoBarras.TabIndex = 1;
            // 
            // lbCategoria
            // 
            lbCategoria.AutoSize = true;
            lbCategoria.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbCategoria.ForeColor = Color.FromArgb(15, 23, 42);
            lbCategoria.Location = new Point(386, 94);
            lbCategoria.Name = "lbCategoria";
            lbCategoria.TabIndex = 2;
            lbCategoria.Text = "Categoría";
            // 
            // CboxCategoria
            // 
            CboxCategoria.Font = new Font("Segoe UI", 10F);
            CboxCategoria.Location = new Point(388, 116);
            CboxCategoria.Name = "CboxCategoria";
            CboxCategoria.Size = new Size(348, 27);
            CboxCategoria.TabIndex = 3;
            CboxCategoria.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            CboxCategoria.AutoCompleteSource = AutoCompleteSource.ListItems;
            // 
            // lbNombreProducto
            // 
            lbNombreProducto.AutoSize = true;
            lbNombreProducto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbNombreProducto.ForeColor = Color.FromArgb(15, 23, 42);
            lbNombreProducto.Location = new Point(22, 157);
            lbNombreProducto.Name = "lbNombreProducto";
            lbNombreProducto.TabIndex = 4;
            lbNombreProducto.Text = "Nombre del producto";
            // 
            // txNombreProducto
            // 
            txNombreProducto.Font = new Font("Segoe UI", 10F);
            txNombreProducto.Location = new Point(24, 179);
            txNombreProducto.Name = "txNombreProducto";
            txNombreProducto.Size = new Size(712, 27);
            txNombreProducto.TabIndex = 5;
            // 
            // lbUnidad
            // 
            lbUnidad.AutoSize = true;
            lbUnidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbUnidad.ForeColor = Color.FromArgb(15, 23, 42);
            lbUnidad.Location = new Point(22, 220);
            lbUnidad.Name = "lbUnidad";
            lbUnidad.TabIndex = 6;
            lbUnidad.Text = "Se vende por";
            // 
            // cmbUnidad
            // 
            cmbUnidad.Font = new Font("Segoe UI", 10F);
            cmbUnidad.Location = new Point(24, 242);
            cmbUnidad.Name = "cmbUnidad";
            cmbUnidad.Size = new Size(348, 27);
            cmbUnidad.TabIndex = 7;
            cmbUnidad.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // lbUnidadesPaquete
            // 
            lbUnidadesPaquete.AutoSize = true;
            lbUnidadesPaquete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbUnidadesPaquete.ForeColor = Color.FromArgb(15, 23, 42);
            lbUnidadesPaquete.Location = new Point(386, 220);
            lbUnidadesPaquete.Name = "lbUnidadesPaquete";
            lbUnidadesPaquete.TabIndex = 8;
            lbUnidadesPaquete.Text = "Unidades que trae el paquete";
            // 
            // numUnidadesPaquete
            // 
            numUnidadesPaquete.Font = new Font("Segoe UI", 10F);
            numUnidadesPaquete.Location = new Point(388, 242);
            numUnidadesPaquete.Name = "numUnidadesPaquete";
            numUnidadesPaquete.Size = new Size(348, 27);
            numUnidadesPaquete.TabIndex = 9;
            numUnidadesPaquete.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numUnidadesPaquete.TextAlign = HorizontalAlignment.Right;
            // 
            // lbPrecioCompra
            // 
            lbPrecioCompra.AutoSize = true;
            lbPrecioCompra.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbPrecioCompra.ForeColor = Color.FromArgb(15, 23, 42);
            lbPrecioCompra.Location = new Point(22, 283);
            lbPrecioCompra.Name = "lbPrecioCompra";
            lbPrecioCompra.TabIndex = 10;
            lbPrecioCompra.Text = "Precio de compra (RD$)";
            // 
            // numericUpDownPrecioCompra
            // 
            numericUpDownPrecioCompra.Font = new Font("Segoe UI", 10F);
            numericUpDownPrecioCompra.Location = new Point(24, 305);
            numericUpDownPrecioCompra.Name = "numericUpDownPrecioCompra";
            numericUpDownPrecioCompra.Size = new Size(348, 27);
            numericUpDownPrecioCompra.TabIndex = 11;
            numericUpDownPrecioCompra.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDownPrecioCompra.DecimalPlaces = 2;
            numericUpDownPrecioCompra.ThousandsSeparator = true;
            numericUpDownPrecioCompra.TextAlign = HorizontalAlignment.Right;
            // 
            // lbPrecioVenta
            // 
            lbPrecioVenta.AutoSize = true;
            lbPrecioVenta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbPrecioVenta.ForeColor = Color.FromArgb(15, 23, 42);
            lbPrecioVenta.Location = new Point(386, 283);
            lbPrecioVenta.Name = "lbPrecioVenta";
            lbPrecioVenta.TabIndex = 12;
            lbPrecioVenta.Text = "Precio de venta (RD$)";
            // 
            // numericUpDownPrecioVenta
            // 
            numericUpDownPrecioVenta.Font = new Font("Segoe UI", 10F);
            numericUpDownPrecioVenta.Location = new Point(388, 305);
            numericUpDownPrecioVenta.Name = "numericUpDownPrecioVenta";
            numericUpDownPrecioVenta.Size = new Size(348, 27);
            numericUpDownPrecioVenta.TabIndex = 13;
            numericUpDownPrecioVenta.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDownPrecioVenta.DecimalPlaces = 2;
            numericUpDownPrecioVenta.ThousandsSeparator = true;
            numericUpDownPrecioVenta.TextAlign = HorizontalAlignment.Right;
            // 
            // lbItbis
            // 
            lbItbis.AutoSize = true;
            lbItbis.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbItbis.ForeColor = Color.FromArgb(15, 23, 42);
            lbItbis.Location = new Point(22, 346);
            lbItbis.Name = "lbItbis";
            lbItbis.TabIndex = 14;
            lbItbis.Text = "Tasa de ITBIS";
            // 
            // EbtnNoItebis
            // 
            EbtnNoItebis.Font = new Font("Segoe UI", 9.75F);
            EbtnNoItebis.UseVisualStyleBackColor = true;
            EbtnNoItebis.Location = new Point(24, 368);
            EbtnNoItebis.Name = "EbtnNoItebis";
            EbtnNoItebis.Size = new Size(130, 24);
            EbtnNoItebis.TabIndex = 15;
            EbtnNoItebis.Text = "Sin ITBIS (0%)";
            // 
            // RbtnItbis10
            // 
            RbtnItbis10.Font = new Font("Segoe UI", 9.75F);
            RbtnItbis10.UseVisualStyleBackColor = true;
            RbtnItbis10.Location = new Point(170, 368);
            RbtnItbis10.Name = "RbtnItbis10";
            RbtnItbis10.Size = new Size(64, 24);
            RbtnItbis10.TabIndex = 16;
            RbtnItbis10.Text = "10%";
            // 
            // RbtnItbis18
            // 
            RbtnItbis18.Font = new Font("Segoe UI", 9.75F);
            RbtnItbis18.UseVisualStyleBackColor = true;
            RbtnItbis18.Location = new Point(250, 368);
            RbtnItbis18.Name = "RbtnItbis18";
            RbtnItbis18.Size = new Size(64, 24);
            RbtnItbis18.TabIndex = 17;
            RbtnItbis18.Text = "18%";
            // 
            // RbtnItebis28
            // 
            RbtnItebis28.Font = new Font("Segoe UI", 9.75F);
            RbtnItebis28.UseVisualStyleBackColor = true;
            RbtnItebis28.Location = new Point(330, 368);
            RbtnItebis28.Name = "RbtnItebis28";
            RbtnItebis28.Size = new Size(64, 24);
            RbtnItebis28.TabIndex = 18;
            RbtnItebis28.Text = "28%";
            // 
            // lbInfoItbis
            // 
            lbInfoItbis.ForeColor = Color.DimGray;
            lbInfoItbis.Location = new Point(24, 406);
            lbInfoItbis.Name = "lbInfoItbis";
            lbInfoItbis.Size = new Size(220, 34);
            lbInfoItbis.TabIndex = 19;
            lbInfoItbis.Text = "ITBIS: RD$ 0.00";
            lbInfoItbis.BackColor = Color.FromArgb(240, 253, 250);
            lbInfoItbis.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbVentaFinalItbis
            // 
            lbVentaFinalItbis.ForeColor = Color.DimGray;
            lbVentaFinalItbis.Location = new Point(260, 406);
            lbVentaFinalItbis.Name = "lbVentaFinalItbis";
            lbVentaFinalItbis.Size = new Size(220, 34);
            lbVentaFinalItbis.TabIndex = 20;
            lbVentaFinalItbis.Text = "Precio final: RD$ 0.00";
            lbVentaFinalItbis.BackColor = Color.FromArgb(240, 253, 250);
            lbVentaFinalItbis.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbGanancia
            // 
            lbGanancia.ForeColor = Color.DimGray;
            lbGanancia.Location = new Point(496, 406);
            lbGanancia.Name = "lbGanancia";
            lbGanancia.Size = new Size(240, 34);
            lbGanancia.TabIndex = 21;
            lbGanancia.Text = "Ganancia: RD$ 0.00";
            lbGanancia.BackColor = Color.FromArgb(240, 253, 250);
            lbGanancia.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbProveedor
            // 
            lbProveedor.AutoSize = true;
            lbProveedor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbProveedor.ForeColor = Color.FromArgb(15, 23, 42);
            lbProveedor.Location = new Point(22, 454);
            lbProveedor.Name = "lbProveedor";
            lbProveedor.TabIndex = 22;
            lbProveedor.Text = "Proveedor";
            // 
            // CboxProveedor
            // 
            CboxProveedor.Font = new Font("Segoe UI", 10F);
            CboxProveedor.Location = new Point(24, 476);
            CboxProveedor.Name = "CboxProveedor";
            CboxProveedor.Size = new Size(712, 27);
            CboxProveedor.TabIndex = 23;
            CboxProveedor.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            CboxProveedor.AutoCompleteSource = AutoCompleteSource.ListItems;
            // 
            // lbStock
            // 
            lbStock.AutoSize = true;
            lbStock.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbStock.ForeColor = Color.FromArgb(15, 23, 42);
            lbStock.Location = new Point(22, 517);
            lbStock.Name = "lbStock";
            lbStock.TabIndex = 24;
            lbStock.Text = "Stock actual";
            // 
            // numericUpDownStock
            // 
            numericUpDownStock.Font = new Font("Segoe UI", 10F);
            numericUpDownStock.Location = new Point(24, 539);
            numericUpDownStock.Name = "numericUpDownStock";
            numericUpDownStock.Size = new Size(348, 27);
            numericUpDownStock.TabIndex = 25;
            numericUpDownStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDownStock.TextAlign = HorizontalAlignment.Right;
            numericUpDownStock.Enabled = false;
            // 
            // lbPorRecibir
            // 
            lbPorRecibir.AutoSize = true;
            lbPorRecibir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbPorRecibir.ForeColor = Color.FromArgb(15, 23, 42);
            lbPorRecibir.Location = new Point(386, 517);
            lbPorRecibir.Name = "lbPorRecibir";
            lbPorRecibir.TabIndex = 26;
            lbPorRecibir.Text = "Cantidad por recibir";
            // 
            // numericPorRecibir
            // 
            numericPorRecibir.Font = new Font("Segoe UI", 10F);
            numericPorRecibir.Location = new Point(388, 539);
            numericPorRecibir.Name = "numericPorRecibir";
            numericPorRecibir.Size = new Size(348, 27);
            numericPorRecibir.TabIndex = 27;
            numericPorRecibir.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericPorRecibir.TextAlign = HorizontalAlignment.Right;
            // 
            // lbAvisoStock
            // 
            lbAvisoStock.ForeColor = Color.DimGray;
            lbAvisoStock.TextAlign = ContentAlignment.MiddleLeft;
            lbAvisoStock.Location = new Point(24, 580);
            lbAvisoStock.Name = "lbAvisoStock";
            lbAvisoStock.Size = new Size(712, 20);
            lbAvisoStock.TabIndex = 28;
            lbAvisoStock.Text = "El stock solo cambia con entradas y salidas de mercancía.";
            // 
            // chkActivo
            // 
            chkActivo.Font = new Font("Segoe UI", 9.75F);
            chkActivo.UseVisualStyleBackColor = true;
            chkActivo.Location = new Point(24, 614);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(712, 24);
            chkActivo.TabIndex = 29;
            chkActivo.Text = "Producto activo";
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            // 
            // barraAcciones
            // 
            barraAcciones.Controls.Add(btnGuardar);
            barraAcciones.Controls.Add(btnLimpiarFormulario);
            barraAcciones.Controls.Add(btnCerrar);
            barraAcciones.Dock = DockStyle.Bottom;
            barraAcciones.FlowDirection = FlowDirection.RightToLeft;
            barraAcciones.Location = new Point(0, 656);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Padding = new Padding(16, 14, 16, 14);
            barraAcciones.Size = new Size(760, 68);
            barraAcciones.TabIndex = 30;
            barraAcciones.WrapContents = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.Teal;
            btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 40);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiarFormulario
            // 
            btnLimpiarFormulario.Font = new Font("Segoe UI", 10F);
            btnLimpiarFormulario.Name = "btnLimpiarFormulario";
            btnLimpiarFormulario.Size = new Size(110, 40);
            btnLimpiarFormulario.TabIndex = 1;
            btnLimpiarFormulario.Text = "Limpiar";
            btnLimpiarFormulario.UseVisualStyleBackColor = true;
            // 
            // btnCerrar
            // 
            btnCerrar.Font = new Font("Segoe UI", 10F);
            btnCerrar.DialogResult = DialogResult.Cancel;
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(110, 40);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(760, 76);
            encabezado.Subtitulo = "Cambia los datos del producto y guarda.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Modificar producto";
            // 
            // ModificarInventarioForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCerrar;
            ClientSize = new Size(760, 724);
            Controls.Add(chkActivo);
            Controls.Add(lbAvisoStock);
            Controls.Add(numericPorRecibir);
            Controls.Add(lbPorRecibir);
            Controls.Add(numericUpDownStock);
            Controls.Add(lbStock);
            Controls.Add(CboxProveedor);
            Controls.Add(lbProveedor);
            Controls.Add(lbGanancia);
            Controls.Add(lbVentaFinalItbis);
            Controls.Add(lbInfoItbis);
            Controls.Add(RbtnItebis28);
            Controls.Add(RbtnItbis18);
            Controls.Add(RbtnItbis10);
            Controls.Add(EbtnNoItebis);
            Controls.Add(lbItbis);
            Controls.Add(numericUpDownPrecioVenta);
            Controls.Add(lbPrecioVenta);
            Controls.Add(numericUpDownPrecioCompra);
            Controls.Add(lbPrecioCompra);
            Controls.Add(numUnidadesPaquete);
            Controls.Add(lbUnidadesPaquete);
            Controls.Add(cmbUnidad);
            Controls.Add(lbUnidad);
            Controls.Add(txNombreProducto);
            Controls.Add(lbNombreProducto);
            Controls.Add(CboxCategoria);
            Controls.Add(lbCategoria);
            Controls.Add(txCodigoBarras);
            Controls.Add(lbCodigoBarra);
            Controls.Add(barraAcciones);
            Controls.Add(encabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ModificarInventarioForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Modificar producto";
            ((System.ComponentModel.ISupportInitialize)numUnidadesPaquete).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrecioCompra).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrecioVenta).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericPorRecibir).EndInit();
            barraAcciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbCodigoBarra;
        private System.Windows.Forms.TextBox txCodigoBarras;
        private System.Windows.Forms.Label lbCategoria;
        private System.Windows.Forms.ComboBox CboxCategoria;
        private System.Windows.Forms.Label lbNombreProducto;
        private System.Windows.Forms.TextBox txNombreProducto;
        private System.Windows.Forms.Label lbUnidad;
        private System.Windows.Forms.ComboBox cmbUnidad;
        private System.Windows.Forms.Label lbUnidadesPaquete;
        private System.Windows.Forms.NumericUpDown numUnidadesPaquete;
        private System.Windows.Forms.Label lbPrecioCompra;
        private System.Windows.Forms.NumericUpDown numericUpDownPrecioCompra;
        private System.Windows.Forms.Label lbPrecioVenta;
        private System.Windows.Forms.NumericUpDown numericUpDownPrecioVenta;
        private System.Windows.Forms.Label lbItbis;
        private System.Windows.Forms.RadioButton EbtnNoItebis;
        private System.Windows.Forms.RadioButton RbtnItbis10;
        private System.Windows.Forms.RadioButton RbtnItbis18;
        private System.Windows.Forms.RadioButton RbtnItebis28;
        private System.Windows.Forms.Label lbInfoItbis;
        private System.Windows.Forms.Label lbVentaFinalItbis;
        private System.Windows.Forms.Label lbGanancia;
        private System.Windows.Forms.Label lbProveedor;
        private System.Windows.Forms.ComboBox CboxProveedor;
        private System.Windows.Forms.Label lbStock;
        private System.Windows.Forms.NumericUpDown numericUpDownStock;
        private System.Windows.Forms.Label lbPorRecibir;
        private System.Windows.Forms.NumericUpDown numericPorRecibir;
        private System.Windows.Forms.Label lbAvisoStock;
        private System.Windows.Forms.CheckBox chkActivo;
        private GBPColmadoNet.UI.Forms.Controles.BarraAcciones barraAcciones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnLimpiarFormulario;
        private System.Windows.Forms.Button btnCerrar;
        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
    }
}
