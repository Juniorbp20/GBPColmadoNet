namespace GBPColmadoNet.UI.Forms.Ventas
{
    partial class VentaRapidaForm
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
            PanelResumen = new Panel();
            lblCliente = new Label();
            cmbCliente = new ComboBox();
            lblTipoPago = new Label();
            cmbTipoPago = new ComboBox();
            lblSubtotalLabel = new Label();
            lblSubtotal = new Label();
            lblItbisTotalLabel = new Label();
            lblItbisTotal = new Label();
            lblDescuento = new Label();
            txtDescuento = new TextBox();
            lblMontoDescLabel = new Label();
            lblMontoDesc = new Label();
            pnlTotal = new Panel();
            lblTotalPagarLabel = new Label();
            lblTotalPagar = new Label();
            lblDineroRecibido = new Label();
            txtDineroRecibido = new TextBox();
            lblCambioLabel = new Label();
            lblCambio = new Label();
            btnConfirmarVenta = new Button();
            btnCancelarVenta = new Button();
            PanelContenido = new Panel();
            PanelItems = new Panel();
            dgvVenta = new DataGridView();
            pnlItemsEncabezado = new Panel();
            lblItemsTitle = new Label();
            btnEliminarItem = new Button();
            pnlEspacio = new Panel();
            PanelTop = new Panel();
            lblProducto = new Label();
            cmbProducto = new ComboBox();
            lblCantidad = new Label();
            numCantidad = new NumericUpDown();
            btnAgregarVenta = new Button();
            lblStockLabel = new Label();
            lblStockDisp = new Label();
            lblPrecioLabel = new Label();
            lblPrecioU = new Label();
            PanelResumen.SuspendLayout();
            pnlTotal.SuspendLayout();
            PanelContenido.SuspendLayout();
            PanelItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVenta).BeginInit();
            pnlItemsEncabezado.SuspendLayout();
            PanelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            SuspendLayout();
            //
            // encabezado
            //
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(1180, 76);
            encabezado.Subtitulo = "Busca por nombre o escanea el código de barras. F2: buscar · F12: cobrar · Supr: quitar artículo";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Venta rápida";
            //
            // PanelResumen
            //
            PanelResumen.BackColor = Color.White;
            PanelResumen.Controls.Add(lblCliente);
            PanelResumen.Controls.Add(cmbCliente);
            PanelResumen.Controls.Add(lblTipoPago);
            PanelResumen.Controls.Add(cmbTipoPago);
            PanelResumen.Controls.Add(lblSubtotalLabel);
            PanelResumen.Controls.Add(lblSubtotal);
            PanelResumen.Controls.Add(lblItbisTotalLabel);
            PanelResumen.Controls.Add(lblItbisTotal);
            PanelResumen.Controls.Add(lblDescuento);
            PanelResumen.Controls.Add(txtDescuento);
            PanelResumen.Controls.Add(lblMontoDescLabel);
            PanelResumen.Controls.Add(lblMontoDesc);
            PanelResumen.Controls.Add(pnlTotal);
            PanelResumen.Controls.Add(lblDineroRecibido);
            PanelResumen.Controls.Add(txtDineroRecibido);
            PanelResumen.Controls.Add(lblCambioLabel);
            PanelResumen.Controls.Add(lblCambio);
            PanelResumen.Controls.Add(btnConfirmarVenta);
            PanelResumen.Controls.Add(btnCancelarVenta);
            PanelResumen.Dock = DockStyle.Right;
            PanelResumen.Location = new Point(800, 76);
            PanelResumen.Name = "PanelResumen";
            PanelResumen.Size = new Size(380, 644);
            PanelResumen.TabIndex = 2;
            //
            // lblCliente
            //
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblCliente.Location = new Point(24, 20);
            lblCliente.Name = "lblCliente";
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente";
            //
            // cmbCliente
            //
            cmbCliente.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCliente.Font = new Font("Segoe UI", 11F);
            cmbCliente.Location = new Point(24, 42);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(332, 28);
            cmbCliente.TabIndex = 1;
            cmbCliente.SelectedIndexChanged += CmbCliente_SelectedIndexChanged;
            //
            // lblTipoPago
            //
            lblTipoPago.AutoSize = true;
            lblTipoPago.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblTipoPago.Location = new Point(24, 82);
            lblTipoPago.Name = "lblTipoPago";
            lblTipoPago.TabIndex = 2;
            lblTipoPago.Text = "Tipo de pago";
            lblTipoPago.Visible = false;
            //
            // cmbTipoPago
            //
            cmbTipoPago.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbTipoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoPago.Font = new Font("Segoe UI", 11F);
            cmbTipoPago.Items.AddRange(new object[] { "Efectivo", "Crédito" });
            cmbTipoPago.Location = new Point(24, 104);
            cmbTipoPago.Name = "cmbTipoPago";
            cmbTipoPago.Size = new Size(332, 28);
            cmbTipoPago.TabIndex = 3;
            cmbTipoPago.Visible = false;
            cmbTipoPago.SelectedIndexChanged += CmbTipoPago_SelectedIndexChanged;
            //
            // lblSubtotalLabel
            //
            lblSubtotalLabel.AutoSize = true;
            lblSubtotalLabel.Font = new Font("Segoe UI", 10F);
            lblSubtotalLabel.ForeColor = Color.DimGray;
            lblSubtotalLabel.Location = new Point(24, 152);
            lblSubtotalLabel.Name = "lblSubtotalLabel";
            lblSubtotalLabel.TabIndex = 4;
            lblSubtotalLabel.Text = "Subtotal (con ITBIS)";
            //
            // lblSubtotal
            //
            lblSubtotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSubtotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSubtotal.Location = new Point(196, 150);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(160, 23);
            lblSubtotal.TabIndex = 5;
            lblSubtotal.Text = "0.00";
            lblSubtotal.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblItbisTotalLabel
            //
            lblItbisTotalLabel.AutoSize = true;
            lblItbisTotalLabel.Font = new Font("Segoe UI", 10F);
            lblItbisTotalLabel.ForeColor = Color.DimGray;
            lblItbisTotalLabel.Location = new Point(24, 182);
            lblItbisTotalLabel.Name = "lblItbisTotalLabel";
            lblItbisTotalLabel.TabIndex = 6;
            lblItbisTotalLabel.Text = "ITBIS incluido";
            //
            // lblItbisTotal
            //
            lblItbisTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblItbisTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblItbisTotal.Location = new Point(196, 180);
            lblItbisTotal.Name = "lblItbisTotal";
            lblItbisTotal.Size = new Size(160, 23);
            lblItbisTotal.TabIndex = 7;
            lblItbisTotal.Text = "0.00";
            lblItbisTotal.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblDescuento
            //
            lblDescuento.AutoSize = true;
            lblDescuento.Font = new Font("Segoe UI", 10F);
            lblDescuento.ForeColor = Color.DimGray;
            lblDescuento.Location = new Point(24, 216);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.TabIndex = 8;
            lblDescuento.Text = "Descuento (RD$)";
            //
            // txtDescuento
            //
            txtDescuento.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtDescuento.Font = new Font("Segoe UI", 10F);
            txtDescuento.Location = new Point(236, 212);
            txtDescuento.Name = "txtDescuento";
            txtDescuento.Size = new Size(120, 25);
            txtDescuento.TabIndex = 9;
            txtDescuento.Text = "0.00";
            txtDescuento.TextAlign = HorizontalAlignment.Right;
            txtDescuento.TextChanged += TxtDescuento_TextChanged;
            //
            // lblMontoDescLabel
            //
            lblMontoDescLabel.AutoSize = true;
            lblMontoDescLabel.Font = new Font("Segoe UI", 10F);
            lblMontoDescLabel.ForeColor = Color.DimGray;
            lblMontoDescLabel.Location = new Point(24, 248);
            lblMontoDescLabel.Name = "lblMontoDescLabel";
            lblMontoDescLabel.TabIndex = 10;
            lblMontoDescLabel.Text = "Descuento aplicado";
            //
            // lblMontoDesc
            //
            lblMontoDesc.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMontoDesc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMontoDesc.Location = new Point(196, 246);
            lblMontoDesc.Name = "lblMontoDesc";
            lblMontoDesc.Size = new Size(160, 23);
            lblMontoDesc.TabIndex = 11;
            lblMontoDesc.Text = "0.00";
            lblMontoDesc.TextAlign = ContentAlignment.MiddleRight;
            //
            // pnlTotal
            //
            pnlTotal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTotal.BackColor = Color.FromArgb(240, 253, 250);
            pnlTotal.Controls.Add(lblTotalPagarLabel);
            pnlTotal.Controls.Add(lblTotalPagar);
            pnlTotal.Location = new Point(24, 282);
            pnlTotal.Name = "pnlTotal";
            pnlTotal.Size = new Size(332, 80);
            pnlTotal.TabIndex = 12;
            //
            // lblTotalPagarLabel
            //
            lblTotalPagarLabel.AutoSize = true;
            lblTotalPagarLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalPagarLabel.ForeColor = Color.FromArgb(13, 148, 136);
            lblTotalPagarLabel.Location = new Point(14, 10);
            lblTotalPagarLabel.Name = "lblTotalPagarLabel";
            lblTotalPagarLabel.TabIndex = 0;
            lblTotalPagarLabel.Text = "TOTAL A PAGAR (RD$)";
            //
            // lblTotalPagar
            //
            lblTotalPagar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTotalPagar.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalPagar.ForeColor = Color.FromArgb(15, 23, 42);
            lblTotalPagar.Location = new Point(10, 28);
            lblTotalPagar.Name = "lblTotalPagar";
            lblTotalPagar.Size = new Size(310, 46);
            lblTotalPagar.TabIndex = 1;
            lblTotalPagar.Text = "0.00";
            lblTotalPagar.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblDineroRecibido
            //
            lblDineroRecibido.AutoSize = true;
            lblDineroRecibido.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblDineroRecibido.Location = new Point(24, 378);
            lblDineroRecibido.Name = "lblDineroRecibido";
            lblDineroRecibido.TabIndex = 13;
            lblDineroRecibido.Text = "Dinero recibido (RD$)";
            //
            // txtDineroRecibido
            //
            txtDineroRecibido.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDineroRecibido.Font = new Font("Segoe UI", 16F);
            txtDineroRecibido.Location = new Point(24, 400);
            txtDineroRecibido.Name = "txtDineroRecibido";
            txtDineroRecibido.PlaceholderText = "0.00";
            txtDineroRecibido.Size = new Size(332, 36);
            txtDineroRecibido.TabIndex = 14;
            txtDineroRecibido.TextAlign = HorizontalAlignment.Right;
            txtDineroRecibido.TextChanged += TxtDineroRecibido_TextChanged;
            //
            // lblCambioLabel
            //
            lblCambioLabel.AutoSize = true;
            lblCambioLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCambioLabel.Location = new Point(24, 456);
            lblCambioLabel.Name = "lblCambioLabel";
            lblCambioLabel.TabIndex = 15;
            lblCambioLabel.Text = "Cambio";
            //
            // lblCambio
            //
            lblCambio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCambio.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCambio.Location = new Point(110, 448);
            lblCambio.Name = "lblCambio";
            lblCambio.Size = new Size(246, 34);
            lblCambio.TabIndex = 16;
            lblCambio.Text = "RD$ 0.00";
            lblCambio.TextAlign = ContentAlignment.MiddleRight;
            //
            // btnConfirmarVenta
            //
            btnConfirmarVenta.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnConfirmarVenta.BackColor = Color.Teal;
            btnConfirmarVenta.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnConfirmarVenta.ForeColor = Color.White;
            btnConfirmarVenta.Location = new Point(24, 522);
            btnConfirmarVenta.Name = "btnConfirmarVenta";
            btnConfirmarVenta.Size = new Size(332, 52);
            btnConfirmarVenta.TabIndex = 17;
            btnConfirmarVenta.Text = "Cobrar  (F12)";
            btnConfirmarVenta.UseVisualStyleBackColor = false;
            btnConfirmarVenta.Click += BtnConfirmarVenta_Click;
            //
            // btnCancelarVenta
            //
            btnCancelarVenta.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnCancelarVenta.Font = new Font("Segoe UI", 10F);
            btnCancelarVenta.Location = new Point(24, 584);
            btnCancelarVenta.Name = "btnCancelarVenta";
            btnCancelarVenta.Size = new Size(332, 40);
            btnCancelarVenta.TabIndex = 18;
            btnCancelarVenta.Text = "Cancelar venta";
            btnCancelarVenta.UseVisualStyleBackColor = true;
            btnCancelarVenta.Click += BtnCancelarVenta_Click;
            //
            // PanelContenido
            //
            PanelContenido.Controls.Add(PanelItems);
            PanelContenido.Controls.Add(pnlEspacio);
            PanelContenido.Controls.Add(PanelTop);
            PanelContenido.Dock = DockStyle.Fill;
            PanelContenido.Location = new Point(0, 76);
            PanelContenido.Name = "PanelContenido";
            PanelContenido.Padding = new Padding(24, 20, 24, 24);
            PanelContenido.Size = new Size(800, 644);
            PanelContenido.TabIndex = 1;
            //
            // PanelItems
            //
            PanelItems.BackColor = Color.White;
            PanelItems.Controls.Add(dgvVenta);
            PanelItems.Controls.Add(pnlItemsEncabezado);
            PanelItems.Dock = DockStyle.Fill;
            PanelItems.Location = new Point(24, 148);
            PanelItems.Name = "PanelItems";
            PanelItems.Padding = new Padding(16, 8, 16, 16);
            PanelItems.Size = new Size(752, 472);
            PanelItems.TabIndex = 2;
            //
            // dgvVenta
            //
            dgvVenta.AllowUserToAddRows = false;
            dgvVenta.AllowUserToDeleteRows = false;
            dgvVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVenta.BackgroundColor = Color.White;
            dgvVenta.Dock = DockStyle.Fill;
            dgvVenta.MultiSelect = false;
            dgvVenta.Name = "dgvVenta";
            dgvVenta.RowHeadersVisible = false;
            dgvVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVenta.TabIndex = 1;
            //
            // pnlItemsEncabezado
            //
            pnlItemsEncabezado.Controls.Add(lblItemsTitle);
            pnlItemsEncabezado.Controls.Add(btnEliminarItem);
            pnlItemsEncabezado.Dock = DockStyle.Top;
            pnlItemsEncabezado.Location = new Point(16, 8);
            pnlItemsEncabezado.Name = "pnlItemsEncabezado";
            pnlItemsEncabezado.Size = new Size(720, 48);
            pnlItemsEncabezado.TabIndex = 0;
            //
            // lblItemsTitle
            //
            lblItemsTitle.AutoSize = true;
            lblItemsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblItemsTitle.Location = new Point(0, 12);
            lblItemsTitle.Name = "lblItemsTitle";
            lblItemsTitle.TabIndex = 0;
            lblItemsTitle.Text = "Artículos en la venta";
            //
            // btnEliminarItem
            //
            btnEliminarItem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEliminarItem.Font = new Font("Segoe UI", 9.75F);
            btnEliminarItem.Location = new Point(570, 6);
            btnEliminarItem.Name = "btnEliminarItem";
            btnEliminarItem.Size = new Size(150, 34);
            btnEliminarItem.TabIndex = 1;
            btnEliminarItem.Text = "Quitar artículo";
            btnEliminarItem.UseVisualStyleBackColor = true;
            btnEliminarItem.Click += BtnEliminarItem_Click;
            //
            // pnlEspacio
            //
            pnlEspacio.Dock = DockStyle.Top;
            pnlEspacio.Location = new Point(24, 132);
            pnlEspacio.Name = "pnlEspacio";
            pnlEspacio.Size = new Size(752, 16);
            pnlEspacio.TabIndex = 1;
            //
            // PanelTop
            //
            PanelTop.BackColor = Color.White;
            PanelTop.Controls.Add(lblProducto);
            PanelTop.Controls.Add(cmbProducto);
            PanelTop.Controls.Add(lblCantidad);
            PanelTop.Controls.Add(numCantidad);
            PanelTop.Controls.Add(btnAgregarVenta);
            PanelTop.Controls.Add(lblStockLabel);
            PanelTop.Controls.Add(lblStockDisp);
            PanelTop.Controls.Add(lblPrecioLabel);
            PanelTop.Controls.Add(lblPrecioU);
            PanelTop.Dock = DockStyle.Top;
            PanelTop.Location = new Point(24, 20);
            PanelTop.Name = "PanelTop";
            PanelTop.Size = new Size(752, 112);
            PanelTop.TabIndex = 0;
            //
            // lblProducto
            //
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblProducto.Location = new Point(16, 12);
            lblProducto.Name = "lblProducto";
            lblProducto.TabIndex = 0;
            lblProducto.Text = "Producto o código de barras";
            //
            // cmbProducto
            //
            cmbProducto.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbProducto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbProducto.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbProducto.Font = new Font("Segoe UI", 12F);
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(16, 36);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(430, 29);
            cmbProducto.TabIndex = 1;
            cmbProducto.SelectedIndexChanged += CmbProducto_SelectedIndexChanged;
            cmbProducto.KeyUp += CmbProducto_KeyUp;
            //
            // lblCantidad
            //
            lblCantidad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblCantidad.Location = new Point(460, 12);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.TabIndex = 2;
            lblCantidad.Text = "Cantidad";
            //
            // numCantidad
            //
            numCantidad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numCantidad.DecimalPlaces = 0;
            numCantidad.Font = new Font("Segoe UI", 12F);
            numCantidad.Location = new Point(460, 36);
            numCantidad.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(100, 29);
            numCantidad.TabIndex = 3;
            numCantidad.TextAlign = HorizontalAlignment.Right;
            numCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnAgregarVenta
            //
            btnAgregarVenta.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAgregarVenta.BackColor = Color.Teal;
            btnAgregarVenta.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAgregarVenta.ForeColor = Color.White;
            btnAgregarVenta.Location = new Point(576, 34);
            btnAgregarVenta.Name = "btnAgregarVenta";
            btnAgregarVenta.Size = new Size(160, 34);
            btnAgregarVenta.TabIndex = 4;
            btnAgregarVenta.Text = "Agregar";
            btnAgregarVenta.UseVisualStyleBackColor = false;
            btnAgregarVenta.Click += BtnAgregarVenta_Click;
            //
            // lblStockLabel
            //
            lblStockLabel.AutoSize = true;
            lblStockLabel.ForeColor = Color.DimGray;
            lblStockLabel.Location = new Point(16, 80);
            lblStockLabel.Name = "lblStockLabel";
            lblStockLabel.TabIndex = 5;
            lblStockLabel.Text = "Stock disponible:";
            //
            // lblStockDisp
            //
            lblStockDisp.AutoSize = true;
            lblStockDisp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStockDisp.Location = new Point(120, 80);
            lblStockDisp.Name = "lblStockDisp";
            lblStockDisp.TabIndex = 6;
            lblStockDisp.Text = "-";
            //
            // lblPrecioLabel
            //
            lblPrecioLabel.AutoSize = true;
            lblPrecioLabel.ForeColor = Color.DimGray;
            lblPrecioLabel.Location = new Point(220, 80);
            lblPrecioLabel.Name = "lblPrecioLabel";
            lblPrecioLabel.TabIndex = 7;
            lblPrecioLabel.Text = "Precio:";
            //
            // lblPrecioU
            //
            lblPrecioU.AutoSize = true;
            lblPrecioU.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrecioU.Location = new Point(268, 80);
            lblPrecioU.Name = "lblPrecioU";
            lblPrecioU.TabIndex = 8;
            lblPrecioU.Text = "-";
            //
            // VentaRapidaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1180, 720);
            Controls.Add(PanelContenido);
            Controls.Add(PanelResumen);
            Controls.Add(encabezado);
            KeyPreview = true;
            MinimumSize = new Size(1000, 720);
            Name = "VentaRapidaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Venta rápida";
            WindowState = FormWindowState.Maximized;
            Load += VentaRapidaForm_Load;
            PanelResumen.ResumeLayout(false);
            PanelResumen.PerformLayout();
            pnlTotal.ResumeLayout(false);
            pnlTotal.PerformLayout();
            PanelContenido.ResumeLayout(false);
            PanelItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVenta).EndInit();
            pnlItemsEncabezado.ResumeLayout(false);
            pnlItemsEncabezado.PerformLayout();
            PanelTop.ResumeLayout(false);
            PanelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
        private System.Windows.Forms.Panel PanelContenido;
        private System.Windows.Forms.Panel PanelTop;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.ComboBox cmbCliente;
        private System.Windows.Forms.Label lblTipoPago;
        private System.Windows.Forms.ComboBox cmbTipoPago;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.ComboBox cmbProducto;
        private System.Windows.Forms.Label lblStockLabel;
        private System.Windows.Forms.Label lblStockDisp;
        private System.Windows.Forms.Label lblPrecioLabel;
        private System.Windows.Forms.Label lblPrecioU;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Button btnAgregarVenta;

        private System.Windows.Forms.Panel pnlEspacio;
        private System.Windows.Forms.Panel PanelItems;
        private System.Windows.Forms.Panel pnlItemsEncabezado;
        private System.Windows.Forms.Label lblItemsTitle;
        private System.Windows.Forms.DataGridView dgvVenta;

        private System.Windows.Forms.Panel PanelResumen;
        private System.Windows.Forms.Label lblSubtotalLabel;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblMontoDescLabel;
        private System.Windows.Forms.Label lblMontoDesc;
        private System.Windows.Forms.Panel pnlTotal;
        private System.Windows.Forms.Label lblTotalPagarLabel;
        private System.Windows.Forms.Label lblTotalPagar;
        private System.Windows.Forms.Label lblDineroRecibido;
        private System.Windows.Forms.TextBox txtDineroRecibido;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.TextBox txtDescuento;
        private System.Windows.Forms.Label lblItbisTotalLabel;
        private System.Windows.Forms.Label lblItbisTotal;
        private System.Windows.Forms.Label lblCambioLabel;
        private System.Windows.Forms.Label lblCambio;

        private System.Windows.Forms.Button btnEliminarItem;
        private System.Windows.Forms.Button btnCancelarVenta;
        private System.Windows.Forms.Button btnConfirmarVenta;
    }
}
