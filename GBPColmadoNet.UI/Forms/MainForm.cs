using System.Globalization;
using GBPColmadoNet.UI.Forms.Ayuda;
using GBPColmadoNet.UI.Forms.Clientes;
using GBPColmadoNet.UI.Forms.Clientes.CuentasPorCobrar;
using GBPColmadoNet.UI.Forms.Configuracion;
using GBPColmadoNet.UI.Forms.Controles;
using GBPColmadoNet.UI.Forms.Historial.HProveedorList;
using GBPColmadoNet.UI.Forms.Historial.HVentasForm;
using GBPColmadoNet.UI.Forms.Inventario.Devoluciones;
using GBPColmadoNet.UI.Forms.Proveedor;
using GBPColmadoNet.UI.Forms.Ventas;
using GBPColmadoNet.UI.Services;
using Microsoft.Extensions.DependencyInjection;
using static GBPColmadoNet.UI.Forms.Controles.Tema;
using ListarProductosList = GBPColmadoNet.UI.Forms.Inventario.ESForm.ListarProductosList;

namespace GBPColmadoNet
{
    public partial class MainForm : Form
    {
        private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-DO");
        private static readonly string[] RolesCaja = ["Admin", "Cajero"];
        private static readonly string[] RolesAlmacen = ["Admin", "Almacen"];
        private static readonly string[] RolesAdmin = ["Admin"];

        private readonly DashboardService _dashboardService;
        private readonly ConfiguracionService _configuracionService;
        private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };

        private MenuLateral _menu = null!;
        private Panel _scroll = null!;
        private Panel _contenedor = null!;
        private Label _lblTitulo = null!;
        private Label _lblSubtitulo = null!;
        private Label _lblHora = null!;
        private Label _lblFecha = null!;
        private TarjetaKpi[] _kpis = null!;
        private TarjetaKpi _kpiVentas = null!;
        private TarjetaKpi _kpiGanancia = null!;
        private TarjetaKpi _kpiFiados = null!;
        private TarjetaKpi _kpiProductos = null!;
        private TarjetaKpi _kpiStock = null!;
        private GraficoVentas _grafico = null!;
        private TarjetaLista _listaStock = null!;
        private TarjetaLista _listaVentas = null!;
        private TarjetaAviso _avisoConteos = null!;
        private TarjetaAviso _avisoNcf = null!;

        private string _descripcionNegocio = "Gestiona tu inventario, ventas y proveedores desde un solo lugar";
        private bool _cargando;
        private bool _recargaPendiente;
        private bool _organizando;
        private int _minutosBloqueo = 10;
        private bool _bloqueado;

        public MainForm(DashboardService dashboardService, ConfiguracionService configuracionService)
        {
            _dashboardService = dashboardService;
            _configuracionService = configuracionService;

            InitializeComponent();
            if (Tema.IconoApp != null) Icon = Tema.IconoApp;
            MinimumSize = new Size(S(900), S(600));
            KeyPreview = true;

            ConstruirInterfaz();
            ConfigurarMenu();

            _timer.Tick += (_, _) =>
            {
                ActualizarReloj();
                RevisarInactividad();
            };
            ActualizarReloj();
            Inactividad.Instancia.Activar();
            _timer.Start();
        }

        #region Construcción de la interfaz

        private void ConstruirInterfaz()
        {
            SuspendLayout();

            _menu = new MenuLateral();
            _menu.ContraidoCambiado += (_, _) => OrganizarDashboard();

            var barraSuperior = ConstruirBarraSuperior();

            _scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Fondo };
            _contenedor = new Panel { BackColor = Fondo };
            _scroll.Controls.Add(_contenedor);
            _scroll.Resize += (_, _) => OrganizarDashboard();

            _kpiVentas = new TarjetaKpi(Iconos.Carrito, "Ventas de hoy", Verde);
            _kpiGanancia = new TarjetaKpi(Iconos.Tendencia, "Ganancia estimada", Azul);
            _kpiFiados = new TarjetaKpi(Iconos.Tarjeta, "Fiados pendientes", Ambar);
            _kpiProductos = new TarjetaKpi(Iconos.Paquete, "Productos activos", Marca);
            _kpiStock = new TarjetaKpi(Iconos.Alerta, "Stock crítico", Rojo);
            _kpis = [_kpiVentas, _kpiGanancia, _kpiFiados, _kpiProductos, _kpiStock];

            _grafico = new GraficoVentas();
            _listaStock = new TarjetaLista("Productos con stock crítico", "Ningún producto está por debajo del mínimo.");
            _listaVentas = new TarjetaLista("Últimas ventas", "Todavía no hay ventas registradas.");

            // Solo para el administrador: conteos de entrada que no coincidieron.
            _avisoConteos = new TarjetaAviso { Visible = false, Accion = "Revisar en Por recibir" };
            _avisoConteos.Click += async (_, _) =>
            {
                AbrirModal<GBPColmadoNet.UI.Forms.Inventario.PorRecibir.PorRecibirList>(RolesAlmacen, "No tiene permisos para ver la mercancía por recibir.");
                await CargarDashboardAsync();
            };

            // Solo para el administrador: comprobantes fiscales que se acaban o vencen.
            _avisoNcf = new TarjetaAviso { Visible = false, Accion = "Ver comprobantes" };
            _avisoNcf.Click += async (_, _) =>
            {
                using (var f = new GBPColmadoNet.UI.Forms.Configuracion.SecuenciasNcfForm()) f.ShowDialog(this);
                await CargarDashboardAsync();
            };

            // Stock crítico: abre la lista de lo que hay que pedir (admin y almacén).
            if (RolesAlmacen.Contains(SessionManager.CurrentRole))
                foreach (Control tarjeta in new Control[] { _kpiStock, _listaStock })
                {
                    tarjeta.Cursor = Cursors.Hand;
                    tarjeta.Click += async (_, _) => { AbrirPorPedir(); await CargarDashboardAsync(); };
                }

            _contenedor.Controls.AddRange([_avisoConteos, _avisoNcf, .. _kpis, _grafico, _listaStock, _listaVentas]);

            // El orden importa: Fill primero, luego Top y Left.
            Controls.Add(_scroll);
            Controls.Add(barraSuperior);
            Controls.Add(_menu);

            ResumeLayout(true);
        }

        private Panel ConstruirBarraSuperior()
        {
            var barra = new Panel { Dock = DockStyle.Top, Height = S(84), BackColor = Fondo };

            _lblTitulo = new Label
            {
                AutoSize = false,
                AutoEllipsis = true,
                Font = new Font(FuenteTexto, 17F, FontStyle.Bold),
                ForeColor = Texto,
                Text = "Panel principal",
                TextAlign = ContentAlignment.BottomLeft
            };
            _lblSubtitulo = new Label
            {
                AutoSize = false,
                AutoEllipsis = true,
                Font = new Font(FuenteTexto, 9.5F),
                ForeColor = TextoTenue,
                TextAlign = ContentAlignment.TopLeft
            };
            _lblHora = new Label
            {
                AutoSize = false,
                Font = new Font(FuenteTexto, 15F, FontStyle.Bold),
                ForeColor = Texto,
                TextAlign = ContentAlignment.BottomRight
            };
            _lblFecha = new Label
            {
                AutoSize = false,
                Font = new Font(FuenteTexto, 9F),
                ForeColor = TextoTenue,
                TextAlign = ContentAlignment.TopRight
            };
            var btnRefrescar = new BotonIcono(Iconos.Refrescar, Texto, Borde)
            {
                Size = new Size(S(40), S(40)),
                BackColor = Fondo,
                AccessibleName = "Actualizar panel (F5)"
            };
            btnRefrescar.Click += async (_, _) => await CargarDashboardAsync();
            new ToolTip().SetToolTip(btnRefrescar, "Actualizar datos (F5)");

            barra.Controls.AddRange([_lblTitulo, _lblSubtitulo, _lblHora, _lblFecha, btnRefrescar]);
            barra.Resize += (_, _) =>
            {
                int margen = S(24);
                int anchoReloj = S(260);
                int medio = barra.Height / 2 + S(6);
                btnRefrescar.Location = new Point(barra.Width - margen - btnRefrescar.Width, medio - btnRefrescar.Height / 2 - S(2));
                int derechaReloj = btnRefrescar.Left - S(12);
                _lblHora.SetBounds(derechaReloj - anchoReloj, S(14), anchoReloj, medio - S(14));
                _lblFecha.SetBounds(derechaReloj - anchoReloj, medio, anchoReloj, S(22));
                int anchoTitulo = Math.Max(S(100), derechaReloj - anchoReloj - margen - S(12));
                _lblTitulo.SetBounds(margen, S(10), anchoTitulo, medio - S(10));
                _lblSubtitulo.SetBounds(margen, medio + S(2), anchoTitulo, S(22));
            };
            return barra;
        }

        /// <summary>
        /// Reparte las tarjetas según el ancho disponible: 5, 3, 2 o 1 columnas de indicadores,
        /// y el gráfico junto a la lista de stock o uno debajo del otro.
        /// </summary>
        private void OrganizarDashboard()
        {
            if (_organizando || _scroll == null) return;
            _organizando = true;
            try
            {
                OrganizarDashboardUnaVez();
                // Recalcular las barras de desplazamiento con el tamaño nuevo; si no, al achicar
                // la ventana el panel conserva el ancho anterior y muestra una barra horizontal.
                _scroll.PerformLayout();
            }
            finally
            {
                _organizando = false;
            }
        }

        private void OrganizarDashboardUnaVez()
        {
            {
                _contenedor.SuspendLayout();
                int margen = S(24);
                int sep = S(16);
                // Se reserva siempre el ancho de la barra vertical: así el contenido nunca
                // es más ancho que el área visible y no aparece una barra horizontal.
                int anchoVisible = Math.Max(0, _scroll.Width - SystemInformation.VerticalScrollBarWidth);
                int ancho = Math.Max(S(240), anchoVisible - 2 * margen);
                int y = S(4);

                if (_avisoConteos.Visible)
                {
                    _avisoConteos.SetBounds(margen, y, ancho, _avisoConteos.Height);
                    y += _avisoConteos.Height + sep;
                }
                if (_avisoNcf.Visible)
                {
                    _avisoNcf.SetBounds(margen, y, ancho, _avisoNcf.Height);
                    y += _avisoNcf.Height + sep;
                }

                int columnas = ancho >= S(1100) ? 5 : ancho >= S(780) ? 3 : ancho >= S(480) ? 2 : 1;
                for (int inicio = 0; inicio < _kpis.Length; inicio += columnas)
                {
                    var fila = _kpis.Skip(inicio).Take(columnas).ToArray();
                    int anchoTarjeta = (ancho - sep * (fila.Length - 1)) / fila.Length;
                    for (int i = 0; i < fila.Length; i++)
                    {
                        int x = margen + i * (anchoTarjeta + sep);
                        int w = i == fila.Length - 1 ? margen + ancho - x : anchoTarjeta;
                        fila[i].SetBounds(x, y, w, fila[i].Height);
                    }
                    y += fila[0].Height + sep;
                }

                int altoFila2 = S(340);
                if (ancho >= S(860))
                {
                    int anchoGrafico = (int)((ancho - sep) * 0.62);
                    _grafico.SetBounds(margen, y, anchoGrafico, altoFila2);
                    _listaStock.SetBounds(margen + anchoGrafico + sep, y, ancho - anchoGrafico - sep, altoFila2);
                    y += altoFila2 + sep;
                }
                else
                {
                    _grafico.SetBounds(margen, y, ancho, S(300));
                    y += _grafico.Height + sep;
                    _listaStock.SetBounds(margen, y, ancho, AltoLista(_listaStock, 6));
                    y += _listaStock.Height + sep;
                }

                _listaVentas.SetBounds(margen, y, ancho, AltoLista(_listaVentas, 8));
                y += _listaVentas.Height + margen;

                _contenedor.SetBounds(0, _scroll.AutoScrollPosition.Y, anchoVisible, y);
                _contenedor.ResumeLayout();
            }
        }

        private static int AltoLista(TarjetaLista lista, int maxFilas)
        {
            int filas = Math.Clamp(lista.CantidadFilas, 0, maxFilas);
            int cuerpo = filas == 0 ? S(80) : filas * TarjetaLista.AltoFila;
            return TarjetaLista.AltoEncabezado + cuerpo + S(12);
        }

        #endregion

        #region Menú y navegación

        private void ConfigurarMenu()
        {
            var usuario = SessionManager.CurrentUser;
            var rol = usuario?.Rol ?? "";
            bool admin = rol == "Admin";
            bool almacen = rol == "Almacen";
            bool cajero = rol == "Cajero";

            _menu.EstablecerUsuario(usuario?.Username ?? "Invitado", NombreRol(rol));

            _menu.AgregarSeccion("General");
            var inicio = _menu.AgregarElemento(Iconos.Inicio, "Panel principal", async (_, _) => await CargarDashboardAsync());
            inicio.Activo = true;

            _menu.AgregarSeccion("Ventas");
            _menu.AgregarElemento(Iconos.Carrito, "Venta rápida", (_, _) =>
                AbrirModal<VentaRapidaForm>(RolesCaja, "No tiene permisos para realizar ventas.")).Mostrar = admin || cajero;
            _menu.AgregarElemento(Iconos.Calculadora, "Cuadre de caja", (_, _) => AbrirCuadre()).Mostrar = admin || cajero;

            _menu.AgregarSeccion("Inventario");
            _menu.AgregarElemento(Iconos.Paquete, "Entradas y salidas", (_, _) => AbrirVentana<ListarProductosList>()).Mostrar = admin || almacen;
            _menu.AgregarElemento(Iconos.Lista, "Productos", (_, _) => AbrirVentana<ListarProductosList>()).Mostrar = admin || almacen;
            _menu.AgregarElemento(Iconos.Recibir, "Por recibir", (_, _) =>
                AbrirModal<GBPColmadoNet.UI.Forms.Inventario.PorRecibir.PorRecibirList>(RolesAlmacen, "No tiene permisos para ver la mercancía por recibir.")).Mostrar = admin || almacen;
            _menu.AgregarElemento(Iconos.Alerta, "Por pedir", (_, _) => AbrirPorPedir()).Mostrar = admin || almacen;
            _menu.AgregarElemento(Iconos.Devolver, "Devoluciones", (_, _) => AbrirVentana<DevolucionesList>()).Mostrar = admin || almacen;
            _menu.AgregarElemento(Iconos.Camion, "Proveedores", (_, _) =>
                AbrirModal<ProveedorList>(RolesAlmacen, "No tiene permisos para gestionar proveedores.")).Mostrar = admin || almacen;

            _menu.AgregarSeccion("Clientes");
            _menu.AgregarElemento(Iconos.Personas, "Clientes", (_, _) =>
                AbrirModal<ClienteList>(RolesAlmacen, "No tiene permisos para gestionar clientes.")).Mostrar = admin || almacen || cajero;
            _menu.AgregarElemento(Iconos.Tarjeta, "Cuentas por cobrar", (_, _) =>
                AbrirModal<CuentasPorCobrarList>(RolesAlmacen, "No tiene permisos para gestionar cuentas por cobrar.")).Mostrar = admin || almacen;

            _menu.AgregarSeccion("Historial");
            _menu.AgregarElemento(Iconos.Tendencia, "Reportes", (_, _) =>
                AbrirModal<GBPColmadoNet.UI.Forms.Reportes.ReportesForm>(RolesAdmin, "Solo el administrador puede ver los reportes.")).Mostrar = admin;
            _menu.AgregarElemento(Iconos.Historial, "Ventas", (_, _) => AbrirModal<HVentasList>()).Mostrar = admin || almacen || cajero;
            _menu.AgregarElemento(Iconos.Paquete, "Movimientos de inventario", (_, _) =>
                AbrirModal<GBPColmadoNet.UI.Forms.Historial.HMovimientosList.HMovimientosList>(RolesAlmacen, "No tiene permisos para ver los movimientos de inventario.")).Mostrar = admin || almacen;
            _menu.AgregarElemento(Iconos.Contacto, "Clientes", (_, _) => AbrirModal<HClienteList>()).Mostrar = admin || almacen || cajero;
            _menu.AgregarElemento(Iconos.Camion, "Proveedores", (_, _) =>
                AbrirModal<HProveedorList>(RolesAlmacen, "No tiene permisos para ver historial de proveedores.")).Mostrar = admin || almacen;

            _menu.AgregarSeccion("Sistema");
            _menu.AgregarElemento(Iconos.Ajustes, "Configuración", async (_, _) =>
            {
                if (AbrirModal<ConfiguracionForm>(RolesAdmin, "Solo el administrador puede acceder a configuración."))
                    await CargarConfiguracionAsync();
            }).Mostrar = admin;
            _menu.AgregarElemento(Iconos.Info, "Información", (_, _) => AbrirModal<InfoForm>());

            _menu.AgregarElementoPie(Iconos.Salir, "Cerrar sesión", (_, _) => CerrarSesion());
            _menu.Organizar();
        }

        private static string NombreRol(string rol) => rol switch
        {
            "Admin" => "Administrador",
            "Almacen" => "Almacén",
            "Cajero" => "Cajero",
            _ => rol
        };

        private bool TieneAcceso(string[]? roles, string? mensajeDenegado)
        {
            if (roles == null || SessionManager.HasAccess(roles)) return true;
            MessageBox.Show(mensajeDenegado ?? "No tiene permisos para esta opción.", "Acceso denegado",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        /// <summary>Abre un formulario modal y al cerrarlo actualiza el panel. Devuelve false si no hubo acceso.</summary>
        private void AbrirPorPedir() =>
            AbrirModal<GBPColmadoNet.UI.Forms.Inventario.PorRecibir.PorPedirList>(RolesAlmacen, "No tiene permisos para ver lo que hay que pedir.");

        private bool AbrirModal<TForm>(string[]? roles = null, string? mensajeDenegado = null) where TForm : Form
        {
            if (!TieneAcceso(roles, mensajeDenegado)) return false;
            using (var form = Program.ServiceProvider.GetRequiredService<TForm>())
                form.ShowDialog(this);
            _ = CargarDashboardAsync();
            return true;
        }

        /// <summary>Abre un formulario no modal y actualiza el panel cuando se cierra.</summary>
        private void AbrirVentana<TForm>() where TForm : Form
        {
            var form = Program.ServiceProvider.GetRequiredService<TForm>();
            form.FormClosed += async (_, _) => await CargarDashboardAsync();
            form.Show();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                _ = CargarDashboardAsync();
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        #endregion

        #region Datos

        private async void MainForm_Load(object? sender, EventArgs e)
        {
            await CargarConfiguracionAsync();
        }

        private async Task CargarConfiguracionAsync()
        {
            // El logo es un archivo, no depende de la base de datos.
            _menu.LogoMarca = LogoNegocio.Cargar();
            try
            {
                var config = await _configuracionService.ObtenerConfiguracionAsync();
                if (config != null)
                {
                    var nombre = string.IsNullOrWhiteSpace(config.NombreComercial) ? "Cuadra POS" : config.NombreComercial;
                    _menu.TituloMarca = nombre;
                    Text = nombre == "Cuadra POS" ? nombre : $"{nombre} - Cuadra POS";
                    if (!string.IsNullOrWhiteSpace(config.Descripcion))
                        _descripcionNegocio = config.Descripcion;
                    _minutosBloqueo = config.MinutosBloqueo;
                }
            }
            catch
            {
                // Sin configuración se usan los valores por defecto; el panel informa si la BD no responde.
            }
            ActualizarSaludo();
            await CargarDashboardAsync();
        }

        private void ActualizarSaludo()
        {
            var usuario = SessionManager.CurrentUser?.Username;
            var hora = DateTime.Now.Hour;
            var saludo = hora < 12 ? "Buenos días" : hora < 19 ? "Buenas tardes" : "Buenas noches";
            _lblTitulo.Text = string.IsNullOrWhiteSpace(usuario) ? saludo : $"{saludo}, {usuario}";
            _lblSubtitulo.ForeColor = TextoTenue;
            _lblSubtitulo.Text = _descripcionNegocio;
        }

        private async Task CargarDashboardAsync()
        {
            if (_cargando)
            {
                _recargaPendiente = true;
                return;
            }

            _cargando = true;
            try
            {
                do
                {
                    _recargaPendiente = false;
                    var resumen = await _dashboardService.ObtenerResumenAsync();
                    if (IsDisposed) return;
                    MostrarResumen(resumen);
                    ActualizarSaludo();
                } while (_recargaPendiente);
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                _lblSubtitulo.ForeColor = Rojo;
                _lblSubtitulo.Text = $"No se pudieron cargar los datos del panel: {ex.GetBaseException().Message}";
            }
            finally
            {
                _cargando = false;
            }
        }

        private void MostrarResumen(DashboardResumen r)
        {
            _kpiVentas.Mostrar($"RD$ {r.VentasHoy:N2}",
                r.CantidadVentasHoy == 1 ? "1 venta registrada hoy" : $"{r.CantidadVentasHoy} ventas registradas hoy");
            _kpiGanancia.Mostrar($"RD$ {r.GananciaHoy:N2}", "Venta menos costo de lo vendido hoy",
                r.GananciaHoy < 0 ? Rojo : null);
            _kpiFiados.Mostrar($"RD$ {r.FiadosPendientes:N2}",
                r.CuentasPendientes == 1 ? "1 cuenta por cobrar" : $"{r.CuentasPendientes} cuentas por cobrar");
            _kpiProductos.Mostrar(r.ProductosActivos.ToString("N0"), "En el catálogo");
            _kpiStock.Mostrar(r.StockCritico.ToString("N0"),
                "En su stock mínimo o por debajo",
                r.StockCritico > 0 ? Rojo : Verde);

            bool verAviso = SessionManager.EsAdmin && r.ConteosConFallos > 0;
            if (verAviso)
            {
                string texto = r.ConteosBloqueados > 0
                    ? (r.ConteosBloqueados == 1 ? "1 entrada de mercancía bloqueada" : $"{r.ConteosBloqueados} entradas de mercancía bloqueadas") +
                      " por conteos que no coinciden. Almacén espera que la revise."
                    : (r.ConteosConFallos == 1 ? "1 producto tiene" : $"{r.ConteosConFallos} productos tienen") +
                      " conteos de entrada que no coincidieron.";
                _avisoConteos.Mostrar(texto, r.ConteosBloqueados > 0 ? Rojo : Ambar);
            }
            if (_avisoConteos.Visible != verAviso)
            {
                _avisoConteos.Visible = verAviso;
                OrganizarDashboard();
            }

            bool verNcf = SessionManager.EsAdmin && r.AvisosNcf.Count > 0;
            if (verNcf)
                _avisoNcf.Mostrar("Comprobantes fiscales: " + string.Join("  ·  ", r.AvisosNcf),
                    r.AvisosNcf.Any(a => a.Contains("agotada") || a.Contains("venció")) ? Rojo : Ambar);
            if (_avisoNcf.Visible != verNcf)
            {
                _avisoNcf.Visible = verNcf;
                OrganizarDashboard();
            }

            _grafico.Mostrar(r.VentasUltimosDias.Select(v => (v.Dia, v.Total)));

            _listaStock.Mostrar(
                r.ProductosStockCritico.Select(p => new FilaLista(
                    p.Nombre,
                    p.Stock <= 0 ? "Sin existencia" : $"Mínimo: {p.Minimo:0.##}",
                    p.Stock <= 0 ? "Agotado" : $"{p.Stock:0.##} {p.Unidad}",
                    p.Stock <= 0 ? Rojo : Ambar)),
                r.StockCritico == 0 ? "Todo el inventario está en niveles normales" :
                    r.StockCritico > r.ProductosStockCritico.Count
                        ? $"Mostrando {r.ProductosStockCritico.Count} de {r.StockCritico}"
                        : $"{r.StockCritico} producto(s) por reponer");

            _listaVentas.Mostrar(
                r.UltimasVentas.Select(v => new FilaLista(
                    $"Venta #{v.VentaId}",
                    $"{v.Cliente} · {v.Fecha?.ToString("dd/MM/yyyy h:mm tt", Cultura) ?? "sin fecha"}",
                    $"RD$ {v.Total:N2}")),
                "Las ventas más recientes del sistema");

            OrganizarDashboard();
        }

        private void ActualizarReloj()
        {
            var ahora = DateTime.Now;
            _lblHora.Text = ahora.ToString("h:mm:ss tt", Cultura);
            var fecha = ahora.ToString("dddd, d 'de' MMMM 'de' yyyy", Cultura);
            _lblFecha.Text = char.ToUpper(fecha[0], Cultura) + fecha[1..];
        }

        #endregion

        /// <summary>
        /// True si la ventana se cerró para cambiar de usuario (Cerrar sesión o cuadre guardado):
        /// Program vuelve a mostrar el login en vez de terminar el programa.
        /// </summary>
        public bool VolverAlLogin { get; private set; }

        /// <summary>Con el cuadre guardado la caja queda cerrada y la sesión termina: se vuelve al login.</summary>
        private void AbrirCuadre()
        {
            if (!TieneAcceso(RolesCaja, "No tiene permisos para acceder a cuadre de caja.")) return;
            DialogResult resultado;
            using (var form = Program.ServiceProvider.GetRequiredService<CuadreForm>())
                resultado = form.ShowDialog(this);

            if (resultado == DialogResult.OK) CerrarSesion();
            else _ = CargarDashboardAsync();
        }

        private void CerrarSesion()
        {
            if (!CajaCuadrada()) return;

            // Las ventanas abiertas (no modales) son de este usuario: se cierran antes de cambiar de sesión.
            // Si alguna no se deja cerrar (por ejemplo, pide confirmar), no se cierra la sesión.
            foreach (var abierta in Application.OpenForms.Cast<Form>().Where(f => f != this).ToList())
            {
                abierta.Close();
                if (!abierta.IsDisposed && abierta.Visible) return;
            }

            VolverAlLogin = true;
            Close();
        }

        /// <summary>Admin y Cajero no pueden salir con la caja abierta: avisa y devuelve false.</summary>
        private bool CajaCuadrada()
        {
            var currentUser = SessionManager.CurrentUser;
            var cierreCajaService = Program.ServiceProvider.GetRequiredService<CierreCajaService>();
            if (Task.Run(() => cierreCajaService.PuedeSalirAsync(currentUser)).GetAwaiter().GetResult()) return true;

            MessageBox.Show("No puede cerrar el sistema ni la sesión sin antes realizar el cuadre de caja.", "Caja Abierta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        /// <summary>
        /// Sin teclado ni ratón por los minutos de Configuración: tapa la pantalla hasta que el usuario
        /// (o un administrador) ponga su contraseña. No cierra nada, así que una venta a medias sigue ahí.
        /// </summary>
        private void RevisarInactividad()
        {
            var usuario = SessionManager.CurrentUser;
            if (_bloqueado || usuario == null ||
                !Inactividad.Vencido(Inactividad.Instancia.UltimaActividad, DateTime.Now, _minutosBloqueo)) return;

            _bloqueado = true;
            try
            {
                // Encima de la ventana que esté al frente (puede ser un modal abierto).
                var dueño = Application.OpenForms.Cast<Form>().LastOrDefault(f => f.Visible && !f.IsDisposed) ?? this;
                var pantalla = Screen.FromControl(dueño).Bounds;
                using var bloqueo = new GBPColmadoNet.UI.Forms.BloqueoForm(usuario, _minutosBloqueo, pantalla);
                bloqueo.ShowDialog(dueño);
            }
            finally
            {
                Inactividad.Instancia.Registrar();
                _bloqueado = false;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Al cerrar sesión la caja ya se revisó en CerrarSesion (no se pregunta dos veces).
            if (!VolverAlLogin && !CajaCuadrada())
            {
                e.Cancel = true;
                return;
            }
            _timer.Stop();
            base.OnFormClosing(e);
        }
    }
}
