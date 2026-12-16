using GBPColmadoNet.Data.Context;
using GBPColmadoNet.UI.Forms;
using GBPColmadoNet.UI.Forms.Ayuda;
using GBPColmadoNet.UI.Forms.Clientes;
using GBPColmadoNet.UI.Forms.Clientes.CuentasPorCobrar;
using GBPColmadoNet.UI.Forms.Configuracion;
using GBPColmadoNet.UI.Forms.Historial.HProveedorList;
using GBPColmadoNet.UI.Forms.Historial.HVentasForm;
using GBPColmadoNet.UI.Forms.Inventario.Devoluciones;
using GBPColmadoNet.UI.Forms.Inventario.ESForm;
using GBPColmadoNet.UI.Forms.LoginForm;
using GBPColmadoNet.UI.Forms.Proveedor;
using GBPColmadoNet.UI.Forms.Ventas;
using GBPColmadoNet.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GBPColmadoNet;

static class Program
{
    public static ServiceProvider ServiceProvider { get; private set; } = null!;
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        var services = new ServiceCollection();
        ConfigureServices(services);

        ServiceProvider = services.BuildServiceProvider();

        if (!PrepararBaseDatos())
        {
            Application.Exit();
            return;
        }

        MigrarContrasenasEnTextoPlano();

        // Cerrar sesión o guardar el cuadre vuelve al login; cerrar el login o la ventana principal (X) sale.
        while (IniciarSesion())
        {
            bool volverAlLogin;
            using (var principal = ServiceProvider.GetRequiredService<MainForm>())
            {
                Application.Run(principal);
                volverAlLogin = principal.VolverAlLogin;
            }
            SessionManager.Logout();
            if (!volverAlLogin) break;
        }
    }

    /// <summary>
    /// Muestra el login y, si el usuario es de caja y no tiene caja abierta, la apertura.
    /// Devuelve false si se cerró el login (salir del programa).
    /// </summary>
    private static bool IniciarSesion()
    {
        while (true)
        {
            using (var loginForm = ServiceProvider.GetRequiredService<GBPColmadoNet.UI.Forms.LoginForm.LoginForm>())
            {
                if (loginForm.ShowDialog() != DialogResult.OK) return false;
            }

            InitializePermissions();

            var currentUser = SessionManager.CurrentUser;
            var cierreCajaService = ServiceProvider.GetRequiredService<CierreCajaService>();
            if (!Task.Run(() => cierreCajaService.NecesitaAbrirCajaAsync(currentUser)).GetAwaiter().GetResult()) return true;

            using var aperturaForm = ServiceProvider.GetRequiredService<GBPColmadoNet.UI.Forms.Ventas.AperturaCajaForm>();
            if (aperturaForm.ShowDialog() == DialogResult.OK) return true;

            // Sin abrir caja no se puede vender: vuelve al login (otro usuario puede entrar).
            SessionManager.Logout();
        }
    }

    internal static string ConnectionString =>
        System.Configuration.ConfigurationManager.ConnectionStrings["GBPColmado"].ConnectionString;

    private static void ConfigureServices(ServiceCollection services)
    {
        var connectionString = ConnectionString;

        services.AddDbContext<ColmadoContext>(options =>
            options.UseSqlServer(connectionString, sqlServerOptionsAction: sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure();
            }), ServiceLifetime.Transient);

        //Form y List
        services.AddTransient<LoginForm>();
        services.AddTransient<GBPColmadoNet.UI.Forms.Ventas.AperturaCajaForm>();
        services.AddTransient<MainForm>();
        services.AddTransient<ClienteForm>();
        services.AddTransient<ClienteList>();
        services.AddTransient<CuentasPorCobrarList>();
        services.AddTransient<CuentasPorCobrarForm>();
        services.AddTransient<ConfiguracionForm>();
        services.AddTransient<CrearUsuarioForm>();
        services.AddTransient<UsuarioListForm>();
        services.AddTransient<HClienteList>();
        services.AddTransient<HProveedorList>();
        services.AddTransient<HVentasList>();
        services.AddTransient<GBPColmadoNet.UI.Forms.Historial.HMovimientosList.HMovimientosList>();
        services.AddTransient<DevolucionesForm>();
        services.AddTransient<DevolucionesList>();
        services.AddTransient<ListarProductosList>();
        services.AddTransient<CrearProductoForm>();
        services.AddTransient<ProveedorForm>();
        services.AddTransient<ProveedorList>();
        services.AddTransient<CuadreForm>();
        services.AddTransient<VentaRapidaForm>();
        services.AddTransient<EForm>();
        services.AddTransient<GBPColmadoNet.UI.Forms.Inventario.ESForm.AbrirPaqueteForm>();
        services.AddTransient<GBPColmadoNet.UI.Forms.Inventario.ESForm.ImportarInventarioForm>();
        services.AddTransient<InventarioArchivoService>();
        services.AddTransient<ReportesService>();
        services.AddTransient<GBPColmadoNet.UI.Forms.Reportes.ReportesForm>();
        services.AddTransient<GBPColmadoNet.UI.Forms.Inventario.PorRecibir.PorPedirList>();
        services.AddTransient<GBPColmadoNet.UI.Forms.Inventario.PorRecibir.PorRecibirList>();
        services.AddTransient<GBPColmadoNet.UI.Forms.Inventario.PorRecibir.PorRecibirForm>();
        services.AddTransient<ModificarInventarioForm>();
        services.AddTransient<SForm>();
        services.AddTransient<InfoForm>();

        //Services 
        services.AddTransient<ProductoService>();
        services.AddTransient<AbonoService>();
        services.AddTransient<BitacoraService>();
        services.AddTransient<CategoriaService>();
        services.AddTransient<CierreCajaService>();
        services.AddTransient<NcfService>();
        services.AddTransient<ClienteService>();
        services.AddTransient<ComprasService>();
        services.AddTransient<CuentasPorCobrarService>();
        services.AddTransient<ProveedorService>();
        services.AddTransient<RoleService>();
        services.AddTransient<UsuarioServices>();
        services.AddTransient<VentasService>();
        services.AddTransient<CarritoItemService>();
        services.AddTransient<ConfiguracionService>();
        services.AddTransient<RespaldoService>();
        services.AddTransient<DevolucionService>();
        services.AddTransient<PermisoService>();
        services.AddTransient<DashboardService>();


    }

    /// <summary>
    /// Crea la base si no existe y aplica las migraciones que falten (antes había que correr
    /// "dotnet ef database update" a mano y, si se olvidaba, las pantallas salían vacías).
    /// Si la base ya tiene datos, primero hace un respaldo. Devuelve false si el usuario decide salir.
    /// </summary>
    private static bool PrepararBaseDatos()
    {
        while (true)
        {
            try
            {
                // Sin reintentos automáticos: si SQL Server está apagado, se avisa enseguida.
                var opciones = new DbContextOptionsBuilder<ColmadoContext>()
                    .UseSqlServer(ConnectionString, o => o.CommandTimeout(600))
                    .Options;
                using var contexto = new ColmadoContext(opciones);
                var servicio = new BaseDatosService(contexto);

                Cursor.Current = Cursors.WaitCursor;
                var estado = Task.Run(servicio.RevisarAsync).GetAwaiter().GetResult();
                if (estado.AlDia) return true;

                if (estado.SinHistorial)
                {
                    // MigrateAsync intentaría crear tablas que ya existen y fallaría a medias: no se toca nada.
                    Cursor.Current = Cursors.Default;
                    var nombreBase = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(ConnectionString).InitialCatalog;
                    return MessageBox.Show(
                        $"La base de datos \"{nombreBase}\" ya tiene tablas, pero no fue creada por este programa " +
                        "(no tiene el historial de cambios), así que no se puede actualizar sola.\n\n" +
                        "No se modificó nada. Si alguna pantalla falla, haga un respaldo de la base y pida que la " +
                        "actualicen, o restaure un respaldo hecho por el programa.\n\n" +
                        "¿Abrir el programa de todos modos?",
                        "Base de datos sin historial", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button1) == DialogResult.Yes;
                }

                string? respaldo = null;
                if (estado.Existe)
                {
                    var resultado = Task.Run(servicio.RespaldarAntesDeActualizarAsync).GetAwaiter().GetResult();
                    Cursor.Current = Cursors.Default;
                    if (resultado.Exito)
                    {
                        respaldo = resultado.Archivo;
                    }
                    else if (MessageBox.Show(
                        "Hay que actualizar la base de datos para esta versión del programa, " +
                        "pero no se pudo hacer un respaldo antes:\n\n" + resultado.Error +
                        "\n\n¿Actualizar de todos modos, sin respaldo?",
                        "Actualizar base de datos", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    {
                        return false;
                    }
                }

                Cursor.Current = Cursors.WaitCursor;
                Task.Run(servicio.ActualizarAsync).GetAwaiter().GetResult();
                Cursor.Current = Cursors.Default;

                if (estado.Existe)
                    MessageBox.Show(
                        $"La base de datos se actualizó ({estado.Pendientes.Count} cambio(s))." +
                        (respaldo != null ? $"\n\nAntes se guardó un respaldo en:\n{respaldo}" : ""),
                        "Base de datos actualizada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                Cursor.Current = Cursors.Default;
                var servidor = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(ConnectionString).DataSource;
                var respuesta = MessageBox.Show(
                    "No se pudo conectar ni preparar la base de datos.\n\n" +
                    $"Revise que SQL Server ({servidor}) esté encendido y vuelva a intentar.\n\n" +
                    $"Detalle: {ex.GetBaseException().Message}",
                    "Base de datos no disponible", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                if (respuesta != DialogResult.Retry) return false;
            }
        }
    }

    private static void MigrarContrasenasEnTextoPlano()
    {
        try
        {
            using var scope = ServiceProvider.CreateScope();
            var usuarioServices = scope.ServiceProvider.GetRequiredService<UsuarioServices>();
            Task.Run(() => usuarioServices.MigrarContrasenasEnTextoPlanoAsync()).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            // No impide abrir la aplicación: los usuarios con contraseña sin migrar
            // simplemente no podrán entrar hasta que la migración se complete.
            MessageBox.Show(
                $"No se pudieron proteger las contraseñas guardadas en texto plano.\n\n{ex.Message}",
                "Advertencia de seguridad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void InitializePermissions()
    {
        using var scope = ServiceProvider.CreateScope();
        var contexto = scope.ServiceProvider.GetRequiredService<ColmadoContext>();
        var permisoService = new PermisoService(contexto);
        try
        {
            Task.Run(() => permisoService.InicializarPermisos()).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            // No impide usar la aplicación, pero hay que saber que los roles no se crearon.
            MessageBox.Show(
                $"No se pudieron inicializar los roles y permisos.\n\n{ex.Message}",
                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}