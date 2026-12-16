namespace GBPColmadoNet.UI.Forms.Configuracion
{
    partial class ConfiguracionForm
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
            lblSeccionNegocio = new Label();
            lblNombreComercial = new Label();
            txtNombreComercial = new TextBox();
            lblRnc = new Label();
            txtRnc = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            lblCiudad = new Label();
            txtCiudadProvincia = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            lblSeccionParametros = new Label();
            lblImpresora = new Label();
            cmbImpresora = new ComboBox();
            lblMargenGanancia = new Label();
            lblMinutosBloqueo = new Label();
            numMinutosBloqueo = new NumericUpDown();
            numMargenGanancia = new NumericUpDown();
            lblMensajeTicket = new Label();
            txtMensajeTicket = new TextBox();
            lblSeccionLogo = new Label();
            picLogoPreview = new PictureBox();
            btnSeleccionarLogo = new Button();
            lblSeccionUsuarios = new Label();
            btnVerUsuarios = new Button();
            btnCrearUsuario = new Button();
            btnComprobantes = new Button();
            lblSeccionRespaldo = new Label();
            lblUltimoRespaldo = new Label();
            btnRespaldarAhora = new Button();
            btnAbrirRespaldos = new Button();
            btnCarpetaRespaldos = new Button();
            lblCarpetaRespaldos = new Label();
            grpDatosNegocio = new Panel();
            grpParametros = new Panel();
            grpLogo = new Panel();
            grpUsuarios = new Panel();
            grpRespaldo = new Panel();
            grpServidorApp = new Panel();
            lblSeccionServidor = new Label();
            lblEstadoServidor = new Label();
            chkInicioAutomatico = new CheckBox();
            lblAyudaServidor = new Label();
            btnEncenderServidor = new Button();
            btnFirewall = new Button();
            barraAcciones = new GBPColmadoNet.UI.Forms.Controles.BarraAcciones();
            btnGuardar = new Button();
            btnCancelar = new Button();
            encabezado = new GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario();
            ((System.ComponentModel.ISupportInitialize)numMargenGanancia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMinutosBloqueo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLogoPreview).BeginInit();
            grpDatosNegocio.SuspendLayout();
            grpParametros.SuspendLayout();
            grpLogo.SuspendLayout();
            grpUsuarios.SuspendLayout();
            grpRespaldo.SuspendLayout();
            grpServidorApp.SuspendLayout();
            barraAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // lblSeccionNegocio
            // 
            lblSeccionNegocio.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSeccionNegocio.ForeColor = Color.FromArgb(13, 148, 136);
            lblSeccionNegocio.Location = new Point(0, 0);
            lblSeccionNegocio.Name = "lblSeccionNegocio";
            lblSeccionNegocio.Size = new Size(536, 24);
            lblSeccionNegocio.TabIndex = 0;
            lblSeccionNegocio.Text = "Datos del negocio";
            // 
            // lblNombreComercial
            // 
            lblNombreComercial.AutoSize = true;
            lblNombreComercial.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombreComercial.ForeColor = Color.FromArgb(15, 23, 42);
            lblNombreComercial.Location = new Point(-2, 34);
            lblNombreComercial.Name = "lblNombreComercial";
            lblNombreComercial.TabIndex = 1;
            lblNombreComercial.Text = "Nombre comercial";
            // 
            // txtNombreComercial
            // 
            txtNombreComercial.Font = new Font("Segoe UI", 10F);
            txtNombreComercial.Location = new Point(0, 56);
            txtNombreComercial.Name = "txtNombreComercial";
            txtNombreComercial.Size = new Size(536, 27);
            txtNombreComercial.TabIndex = 2;
            // 
            // lblRnc
            // 
            lblRnc.AutoSize = true;
            lblRnc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRnc.ForeColor = Color.FromArgb(15, 23, 42);
            lblRnc.Location = new Point(-2, 97);
            lblRnc.Name = "lblRnc";
            lblRnc.TabIndex = 3;
            lblRnc.Text = "RNC";
            // 
            // txtRnc
            // 
            txtRnc.Font = new Font("Segoe UI", 10F);
            txtRnc.Location = new Point(0, 119);
            txtRnc.Name = "txtRnc";
            txtRnc.Size = new Size(260, 27);
            txtRnc.TabIndex = 4;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTelefono.ForeColor = Color.FromArgb(15, 23, 42);
            lblTelefono.Location = new Point(274, 97);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.TabIndex = 5;
            lblTelefono.Text = "Teléfono";
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Segoe UI", 10F);
            txtTelefono.Location = new Point(276, 119);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(260, 27);
            txtTelefono.TabIndex = 6;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDireccion.ForeColor = Color.FromArgb(15, 23, 42);
            lblDireccion.Location = new Point(-2, 160);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.TabIndex = 7;
            lblDireccion.Text = "Dirección";
            // 
            // txtDireccion
            // 
            txtDireccion.Font = new Font("Segoe UI", 10F);
            txtDireccion.Location = new Point(0, 182);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(536, 27);
            txtDireccion.TabIndex = 8;
            // 
            // lblCiudad
            // 
            lblCiudad.AutoSize = true;
            lblCiudad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCiudad.ForeColor = Color.FromArgb(15, 23, 42);
            lblCiudad.Location = new Point(-2, 223);
            lblCiudad.Name = "lblCiudad";
            lblCiudad.TabIndex = 9;
            lblCiudad.Text = "Ciudad / provincia";
            // 
            // txtCiudadProvincia
            // 
            txtCiudadProvincia.Font = new Font("Segoe UI", 10F);
            txtCiudadProvincia.Location = new Point(0, 245);
            txtCiudadProvincia.Name = "txtCiudadProvincia";
            txtCiudadProvincia.Size = new Size(260, 27);
            txtCiudadProvincia.TabIndex = 10;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCorreo.ForeColor = Color.FromArgb(15, 23, 42);
            lblCorreo.Location = new Point(274, 223);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.TabIndex = 11;
            lblCorreo.Text = "Correo electrónico";
            // 
            // txtCorreo
            // 
            txtCorreo.Font = new Font("Segoe UI", 10F);
            txtCorreo.Location = new Point(276, 245);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(260, 27);
            txtCorreo.TabIndex = 12;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDescripcion.ForeColor = Color.FromArgb(15, 23, 42);
            lblDescripcion.Location = new Point(-2, 286);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.TabIndex = 13;
            lblDescripcion.Text = "Descripción corta";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Font = new Font("Segoe UI", 10F);
            txtDescripcion.Location = new Point(0, 308);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(536, 27);
            txtDescripcion.TabIndex = 14;
            // 
            // lblSeccionParametros
            // 
            lblSeccionParametros.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSeccionParametros.ForeColor = Color.FromArgb(13, 148, 136);
            lblSeccionParametros.Location = new Point(0, 0);
            lblSeccionParametros.Name = "lblSeccionParametros";
            lblSeccionParametros.Size = new Size(536, 24);
            lblSeccionParametros.TabIndex = 0;
            lblSeccionParametros.Text = "Ticket e impresión";
            // 
            // lblImpresora
            // 
            lblImpresora.AutoSize = true;
            lblImpresora.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblImpresora.ForeColor = Color.FromArgb(15, 23, 42);
            lblImpresora.Location = new Point(-2, 34);
            lblImpresora.Name = "lblImpresora";
            lblImpresora.TabIndex = 1;
            lblImpresora.Text = "Impresora por defecto";
            // 
            // cmbImpresora
            // 
            cmbImpresora.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbImpresora.Font = new Font("Segoe UI", 10F);
            cmbImpresora.FormattingEnabled = true;
            cmbImpresora.Location = new Point(0, 56);
            cmbImpresora.Name = "cmbImpresora";
            cmbImpresora.Size = new Size(260, 27);
            cmbImpresora.TabIndex = 2;
            // 
            // lblMargenGanancia
            // 
            lblMargenGanancia.AutoSize = true;
            lblMargenGanancia.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMargenGanancia.ForeColor = Color.FromArgb(15, 23, 42);
            lblMargenGanancia.Location = new Point(274, 34);
            lblMargenGanancia.Name = "lblMargenGanancia";
            lblMargenGanancia.TabIndex = 3;
            lblMargenGanancia.Text = "Margen de ganancia (%)";
            // 
            // numMargenGanancia
            // 
            numMargenGanancia.DecimalPlaces = 2;
            numMargenGanancia.Font = new Font("Segoe UI", 10F);
            numMargenGanancia.Location = new Point(276, 56);
            numMargenGanancia.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numMargenGanancia.Name = "numMargenGanancia";
            numMargenGanancia.Size = new Size(260, 27);
            numMargenGanancia.TabIndex = 4;
            numMargenGanancia.TextAlign = HorizontalAlignment.Right;
            // 
            // lblMensajeTicket
            // 
            lblMensajeTicket.AutoSize = true;
            lblMensajeTicket.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMensajeTicket.ForeColor = Color.FromArgb(15, 23, 42);
            lblMensajeTicket.Location = new Point(-2, 97);
            lblMensajeTicket.Name = "lblMensajeTicket";
            lblMensajeTicket.TabIndex = 5;
            lblMensajeTicket.Text = "Mensaje al pie del ticket";
            // 
            // txtMensajeTicket
            // 
            txtMensajeTicket.Font = new Font("Segoe UI", 10F);
            txtMensajeTicket.Location = new Point(0, 119);
            txtMensajeTicket.Name = "txtMensajeTicket";
            txtMensajeTicket.PlaceholderText = "¡Gracias por su compra!";
            txtMensajeTicket.Size = new Size(360, 27);
            txtMensajeTicket.TabIndex = 6;
            // 
            // lblMinutosBloqueo
            // 
            lblMinutosBloqueo.AutoSize = true;
            lblMinutosBloqueo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMinutosBloqueo.ForeColor = Color.FromArgb(15, 23, 42);
            lblMinutosBloqueo.Location = new Point(374, 97);
            lblMinutosBloqueo.Name = "lblMinutosBloqueo";
            lblMinutosBloqueo.TabIndex = 7;
            lblMinutosBloqueo.Text = "Bloquear sin uso (min)";
            // 
            // numMinutosBloqueo
            // 
            numMinutosBloqueo.Font = new Font("Segoe UI", 10F);
            numMinutosBloqueo.Location = new Point(376, 119);
            numMinutosBloqueo.Maximum = new decimal(new int[] { 240, 0, 0, 0 });
            numMinutosBloqueo.Name = "numMinutosBloqueo";
            numMinutosBloqueo.Size = new Size(160, 27);
            numMinutosBloqueo.TabIndex = 8;
            numMinutosBloqueo.TextAlign = HorizontalAlignment.Right;
            numMinutosBloqueo.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblSeccionLogo
            // 
            lblSeccionLogo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSeccionLogo.ForeColor = Color.FromArgb(13, 148, 136);
            lblSeccionLogo.Location = new Point(0, 0);
            lblSeccionLogo.Name = "lblSeccionLogo";
            lblSeccionLogo.Size = new Size(252, 24);
            lblSeccionLogo.TabIndex = 0;
            lblSeccionLogo.Text = "Logo";
            // 
            // picLogoPreview
            // 
            picLogoPreview.BackColor = Color.FromArgb(241, 245, 249);
            picLogoPreview.Location = new Point(0, 34);
            picLogoPreview.Name = "picLogoPreview";
            picLogoPreview.Size = new Size(252, 140);
            picLogoPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picLogoPreview.TabIndex = 1;
            picLogoPreview.TabStop = false;
            // 
            // btnSeleccionarLogo
            // 
            btnSeleccionarLogo.Font = new Font("Segoe UI", 9.75F);
            btnSeleccionarLogo.Location = new Point(0, 182);
            btnSeleccionarLogo.Name = "btnSeleccionarLogo";
            btnSeleccionarLogo.Size = new Size(252, 36);
            btnSeleccionarLogo.TabIndex = 2;
            btnSeleccionarLogo.Text = "Cambiar logo…";
            btnSeleccionarLogo.UseVisualStyleBackColor = true;
            btnSeleccionarLogo.Click += btnSeleccionarLogo_Click;
            // 
            // lblSeccionUsuarios
            // 
            lblSeccionUsuarios.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSeccionUsuarios.ForeColor = Color.FromArgb(13, 148, 136);
            lblSeccionUsuarios.Location = new Point(0, 0);
            lblSeccionUsuarios.Name = "lblSeccionUsuarios";
            lblSeccionUsuarios.Size = new Size(252, 24);
            lblSeccionUsuarios.TabIndex = 0;
            lblSeccionUsuarios.Text = "Usuarios y comprobantes";
            // 
            // btnVerUsuarios
            // 
            btnVerUsuarios.Font = new Font("Segoe UI", 9.75F);
            btnVerUsuarios.Location = new Point(0, 34);
            btnVerUsuarios.Name = "btnVerUsuarios";
            btnVerUsuarios.Size = new Size(122, 36);
            btnVerUsuarios.TabIndex = 1;
            btnVerUsuarios.Text = "Ver usuarios";
            btnVerUsuarios.UseVisualStyleBackColor = true;
            btnVerUsuarios.Click += btnVerUsuarios_Click;
            // 
            // btnCrearUsuario
            // 
            btnCrearUsuario.Font = new Font("Segoe UI", 9.75F);
            btnCrearUsuario.Location = new Point(130, 34);
            btnCrearUsuario.Name = "btnCrearUsuario";
            btnCrearUsuario.Size = new Size(122, 36);
            btnCrearUsuario.TabIndex = 2;
            btnCrearUsuario.Text = "Nuevo usuario";
            btnCrearUsuario.UseVisualStyleBackColor = true;
            btnCrearUsuario.Click += btnCrearUsuario_Click_1;
            // 
            // btnComprobantes
            // 
            btnComprobantes.Font = new Font("Segoe UI", 9.75F);
            btnComprobantes.Location = new Point(0, 78);
            btnComprobantes.Name = "btnComprobantes";
            btnComprobantes.Size = new Size(252, 36);
            btnComprobantes.TabIndex = 3;
            btnComprobantes.Text = "Comprobantes fiscales (NCF)";
            btnComprobantes.UseVisualStyleBackColor = true;
            btnComprobantes.Click += btnComprobantes_Click;
            // 
            // lblSeccionRespaldo
            // 
            lblSeccionRespaldo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSeccionRespaldo.ForeColor = Color.FromArgb(13, 148, 136);
            lblSeccionRespaldo.Location = new Point(0, 0);
            lblSeccionRespaldo.Name = "lblSeccionRespaldo";
            lblSeccionRespaldo.Size = new Size(252, 24);
            lblSeccionRespaldo.TabIndex = 0;
            lblSeccionRespaldo.Text = "Respaldo";
            // 
            // lblUltimoRespaldo
            // 
            lblUltimoRespaldo.Font = new Font("Segoe UI", 9F);
            lblUltimoRespaldo.ForeColor = Color.FromArgb(100, 116, 139);
            lblUltimoRespaldo.Location = new Point(0, 28);
            lblUltimoRespaldo.Name = "lblUltimoRespaldo";
            lblUltimoRespaldo.Size = new Size(252, 36);
            lblUltimoRespaldo.TabIndex = 1;
            lblUltimoRespaldo.Text = "Último respaldo: —";
            // 
            // btnRespaldarAhora
            // 
            btnRespaldarAhora.Font = new Font("Segoe UI", 9.75F);
            btnRespaldarAhora.Location = new Point(0, 68);
            btnRespaldarAhora.Name = "btnRespaldarAhora";
            btnRespaldarAhora.Size = new Size(252, 36);
            btnRespaldarAhora.TabIndex = 2;
            btnRespaldarAhora.Text = "Respaldar ahora";
            btnRespaldarAhora.UseVisualStyleBackColor = true;
            btnRespaldarAhora.Click += btnRespaldarAhora_Click;
            // 
            // btnAbrirRespaldos
            // 
            btnAbrirRespaldos.Font = new Font("Segoe UI", 9F);
            btnAbrirRespaldos.Location = new Point(0, 112);
            btnAbrirRespaldos.Name = "btnAbrirRespaldos";
            btnAbrirRespaldos.Size = new Size(122, 32);
            btnAbrirRespaldos.TabIndex = 3;
            btnAbrirRespaldos.Text = "Abrir carpeta";
            btnAbrirRespaldos.UseVisualStyleBackColor = true;
            btnAbrirRespaldos.Click += btnAbrirRespaldos_Click;
            // 
            // btnCarpetaRespaldos
            // 
            btnCarpetaRespaldos.Font = new Font("Segoe UI", 9F);
            btnCarpetaRespaldos.Location = new Point(130, 112);
            btnCarpetaRespaldos.Name = "btnCarpetaRespaldos";
            btnCarpetaRespaldos.Size = new Size(122, 32);
            btnCarpetaRespaldos.TabIndex = 4;
            btnCarpetaRespaldos.Text = "Cambiar carpeta";
            btnCarpetaRespaldos.UseVisualStyleBackColor = true;
            btnCarpetaRespaldos.Click += btnCarpetaRespaldos_Click;
            // 
            // lblCarpetaRespaldos
            // 
            lblCarpetaRespaldos.Font = new Font("Segoe UI", 8.25F);
            lblCarpetaRespaldos.ForeColor = Color.FromArgb(100, 116, 139);
            lblCarpetaRespaldos.Location = new Point(0, 150);
            lblCarpetaRespaldos.Name = "lblCarpetaRespaldos";
            lblCarpetaRespaldos.Size = new Size(252, 34);
            lblCarpetaRespaldos.TabIndex = 5;
            lblCarpetaRespaldos.Text = "Carpeta: —";
            // 
            // grpDatosNegocio
            // 
            grpDatosNegocio.Controls.Add(lblSeccionNegocio);
            grpDatosNegocio.Controls.Add(lblNombreComercial);
            grpDatosNegocio.Controls.Add(txtNombreComercial);
            grpDatosNegocio.Controls.Add(lblRnc);
            grpDatosNegocio.Controls.Add(txtRnc);
            grpDatosNegocio.Controls.Add(lblTelefono);
            grpDatosNegocio.Controls.Add(txtTelefono);
            grpDatosNegocio.Controls.Add(lblDireccion);
            grpDatosNegocio.Controls.Add(txtDireccion);
            grpDatosNegocio.Controls.Add(lblCiudad);
            grpDatosNegocio.Controls.Add(txtCiudadProvincia);
            grpDatosNegocio.Controls.Add(lblCorreo);
            grpDatosNegocio.Controls.Add(txtCorreo);
            grpDatosNegocio.Controls.Add(lblDescripcion);
            grpDatosNegocio.Controls.Add(txtDescripcion);
            grpDatosNegocio.Location = new Point(24, 94);
            grpDatosNegocio.Name = "grpDatosNegocio";
            grpDatosNegocio.Size = new Size(536, 339);
            grpDatosNegocio.TabIndex = 1;
            // 
            // grpParametros
            // 
            grpParametros.Controls.Add(lblSeccionParametros);
            grpParametros.Controls.Add(lblImpresora);
            grpParametros.Controls.Add(cmbImpresora);
            grpParametros.Controls.Add(lblMargenGanancia);
            grpParametros.Controls.Add(numMargenGanancia);
            grpParametros.Controls.Add(lblMensajeTicket);
            grpParametros.Controls.Add(txtMensajeTicket);
            grpParametros.Controls.Add(lblMinutosBloqueo);
            grpParametros.Controls.Add(numMinutosBloqueo);
            grpParametros.Location = new Point(24, 443);
            grpParametros.Name = "grpParametros";
            grpParametros.Size = new Size(536, 150);
            grpParametros.TabIndex = 2;
            // 
            // grpLogo
            // 
            grpLogo.Controls.Add(lblSeccionLogo);
            grpLogo.Controls.Add(picLogoPreview);
            grpLogo.Controls.Add(btnSeleccionarLogo);
            grpLogo.Location = new Point(584, 94);
            grpLogo.Name = "grpLogo";
            grpLogo.Size = new Size(252, 218);
            grpLogo.TabIndex = 3;
            // 
            // grpUsuarios
            // 
            grpUsuarios.Controls.Add(lblSeccionUsuarios);
            grpUsuarios.Controls.Add(btnVerUsuarios);
            grpUsuarios.Controls.Add(btnCrearUsuario);
            grpUsuarios.Controls.Add(btnComprobantes);
            grpUsuarios.Location = new Point(584, 322);
            grpUsuarios.Name = "grpUsuarios";
            grpUsuarios.Size = new Size(252, 114);
            grpUsuarios.TabIndex = 4;
            // 
            // grpRespaldo
            // 
            grpRespaldo.Controls.Add(lblSeccionRespaldo);
            grpRespaldo.Controls.Add(lblUltimoRespaldo);
            grpRespaldo.Controls.Add(btnRespaldarAhora);
            grpRespaldo.Controls.Add(btnAbrirRespaldos);
            grpRespaldo.Controls.Add(btnCarpetaRespaldos);
            grpRespaldo.Controls.Add(lblCarpetaRespaldos);
            grpRespaldo.Location = new Point(584, 446);
            grpRespaldo.Name = "grpRespaldo";
            grpRespaldo.Size = new Size(252, 186);
            grpRespaldo.TabIndex = 5;
            // 
            // lblSeccionServidor
            // 
            lblSeccionServidor.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSeccionServidor.ForeColor = Color.FromArgb(13, 148, 136);
            lblSeccionServidor.Location = new Point(0, 0);
            lblSeccionServidor.Name = "lblSeccionServidor";
            lblSeccionServidor.Size = new Size(536, 24);
            lblSeccionServidor.TabIndex = 0;
            lblSeccionServidor.Text = "Servidor para la app Android";
            // 
            // lblEstadoServidor
            // 
            lblEstadoServidor.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblEstadoServidor.ForeColor = Color.FromArgb(100, 116, 139);
            lblEstadoServidor.Location = new Point(0, 28);
            lblEstadoServidor.Name = "lblEstadoServidor";
            lblEstadoServidor.Size = new Size(536, 22);
            lblEstadoServidor.TabIndex = 1;
            lblEstadoServidor.Text = "Comprobando...";
            // 
            // chkInicioAutomatico
            // 
            chkInicioAutomatico.Font = new Font("Segoe UI", 9.75F);
            chkInicioAutomatico.Location = new Point(0, 54);
            chkInicioAutomatico.Name = "chkInicioAutomatico";
            chkInicioAutomatico.Size = new Size(536, 24);
            chkInicioAutomatico.TabIndex = 2;
            chkInicioAutomatico.Text = "Encender el servidor automáticamente al iniciar Windows";
            chkInicioAutomatico.UseVisualStyleBackColor = true;
            chkInicioAutomatico.CheckedChanged += chkInicioAutomatico_CheckedChanged;
            // 
            // lblAyudaServidor
            // 
            lblAyudaServidor.Font = new Font("Segoe UI", 8.25F);
            lblAyudaServidor.ForeColor = Color.FromArgb(100, 116, 139);
            lblAyudaServidor.Location = new Point(0, 80);
            lblAyudaServidor.Name = "lblAyudaServidor";
            lblAyudaServidor.Size = new Size(536, 34);
            lblAyudaServidor.TabIndex = 3;
            lblAyudaServidor.Text = "La app del teléfono se conecta a esta PC por el Wi-Fi. El teléfono y la PC deben estar en la misma red.";
            // 
            // btnEncenderServidor
            // 
            btnEncenderServidor.Font = new Font("Segoe UI", 9F);
            btnEncenderServidor.Location = new Point(560, 28);
            btnEncenderServidor.Name = "btnEncenderServidor";
            btnEncenderServidor.Size = new Size(252, 36);
            btnEncenderServidor.TabIndex = 4;
            btnEncenderServidor.Text = "Encender ahora";
            btnEncenderServidor.UseVisualStyleBackColor = true;
            btnEncenderServidor.Click += btnEncenderServidor_Click;
            // 
            // btnFirewall
            // 
            btnFirewall.Font = new Font("Segoe UI", 9F);
            btnFirewall.Location = new Point(560, 72);
            btnFirewall.Name = "btnFirewall";
            btnFirewall.Size = new Size(252, 36);
            btnFirewall.TabIndex = 5;
            btnFirewall.Text = "Permitir en el Firewall";
            btnFirewall.UseVisualStyleBackColor = true;
            btnFirewall.Click += btnFirewall_Click;
            // 
            // grpServidorApp
            // 
            grpServidorApp.Controls.Add(lblSeccionServidor);
            grpServidorApp.Controls.Add(lblEstadoServidor);
            grpServidorApp.Controls.Add(chkInicioAutomatico);
            grpServidorApp.Controls.Add(lblAyudaServidor);
            grpServidorApp.Controls.Add(btnEncenderServidor);
            grpServidorApp.Controls.Add(btnFirewall);
            grpServidorApp.Location = new Point(24, 647);
            grpServidorApp.Name = "grpServidorApp";
            grpServidorApp.Size = new Size(812, 114);
            grpServidorApp.TabIndex = 6;
            // 
            // barraAcciones
            // 
            barraAcciones.Controls.Add(btnGuardar);
            barraAcciones.Controls.Add(btnCancelar);
            barraAcciones.Dock = DockStyle.Bottom;
            barraAcciones.FlowDirection = FlowDirection.RightToLeft;
            barraAcciones.Location = new Point(0, 769);
            barraAcciones.Name = "barraAcciones";
            barraAcciones.Padding = new Padding(16, 14, 16, 14);
            barraAcciones.Size = new Size(860, 68);
            barraAcciones.TabIndex = 90;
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
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 10F);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 40);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // encabezado
            // 
            encabezado.Location = new Point(0, 0);
            encabezado.Name = "encabezado";
            encabezado.Size = new Size(860, 76);
            encabezado.Subtitulo = "Datos del negocio, ticket, impresora, usuarios, comprobantes, respaldos y servidor de la app.";
            encabezado.TabIndex = 0;
            encabezado.Titulo = "Configuración";
            // 
            // ConfiguracionForm
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancelar;
            ClientSize = new Size(860, 837);
            Controls.Add(grpServidorApp);
            Controls.Add(grpRespaldo);
            Controls.Add(grpUsuarios);
            Controls.Add(grpLogo);
            Controls.Add(grpParametros);
            Controls.Add(grpDatosNegocio);
            Controls.Add(barraAcciones);
            Controls.Add(encabezado);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ConfiguracionForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configuración del sistema";
            Load += ConfiguracionForm_Load;
            ((System.ComponentModel.ISupportInitialize)numMargenGanancia).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMinutosBloqueo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLogoPreview).EndInit();
            grpDatosNegocio.ResumeLayout(false);
            grpDatosNegocio.PerformLayout();
            grpParametros.ResumeLayout(false);
            grpParametros.PerformLayout();
            grpLogo.ResumeLayout(false);
            grpLogo.PerformLayout();
            grpUsuarios.ResumeLayout(false);
            grpUsuarios.PerformLayout();
            grpRespaldo.ResumeLayout(false);
            grpRespaldo.PerformLayout();
            grpServidorApp.ResumeLayout(false);
            barraAcciones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblSeccionNegocio;
        private System.Windows.Forms.Label lblNombreComercial;
        private System.Windows.Forms.TextBox txtNombreComercial;
        private System.Windows.Forms.Label lblRnc;
        private System.Windows.Forms.TextBox txtRnc;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Label lblCiudad;
        private System.Windows.Forms.TextBox txtCiudadProvincia;
        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblSeccionParametros;
        private System.Windows.Forms.Label lblImpresora;
        private System.Windows.Forms.ComboBox cmbImpresora;
        private System.Windows.Forms.Label lblMargenGanancia;
        private System.Windows.Forms.Label lblMinutosBloqueo;
        private System.Windows.Forms.NumericUpDown numMinutosBloqueo;
        private System.Windows.Forms.NumericUpDown numMargenGanancia;
        private System.Windows.Forms.Label lblMensajeTicket;
        private System.Windows.Forms.TextBox txtMensajeTicket;
        private System.Windows.Forms.Label lblSeccionLogo;
        private System.Windows.Forms.PictureBox picLogoPreview;
        private System.Windows.Forms.Button btnSeleccionarLogo;
        private System.Windows.Forms.Label lblSeccionUsuarios;
        private System.Windows.Forms.Button btnVerUsuarios;
        private System.Windows.Forms.Button btnCrearUsuario;
        private System.Windows.Forms.Label lblSeccionRespaldo;
        private System.Windows.Forms.Label lblUltimoRespaldo;
        private System.Windows.Forms.Button btnRespaldarAhora;
        private System.Windows.Forms.Button btnAbrirRespaldos;
        private System.Windows.Forms.Button btnCarpetaRespaldos;
        private System.Windows.Forms.Label lblCarpetaRespaldos;
        private System.Windows.Forms.Button btnComprobantes;
        private System.Windows.Forms.Panel grpDatosNegocio;
        private System.Windows.Forms.Panel grpParametros;
        private System.Windows.Forms.Panel grpLogo;
        private System.Windows.Forms.Panel grpUsuarios;
        private System.Windows.Forms.Panel grpRespaldo;
        private System.Windows.Forms.Panel grpServidorApp;
        private System.Windows.Forms.Label lblSeccionServidor;
        private System.Windows.Forms.Label lblEstadoServidor;
        private System.Windows.Forms.CheckBox chkInicioAutomatico;
        private System.Windows.Forms.Label lblAyudaServidor;
        private System.Windows.Forms.Button btnEncenderServidor;
        private System.Windows.Forms.Button btnFirewall;
        private GBPColmadoNet.UI.Forms.Controles.BarraAcciones barraAcciones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
        private GBPColmadoNet.UI.Forms.Controles.EncabezadoFormulario encabezado;
    }
}
