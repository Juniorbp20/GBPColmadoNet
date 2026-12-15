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

        MigrarContrasenasEnTextoPlano();

        var loginForm = ServiceProvider.GetRequiredService<GBPColmadoNet.UI.Forms.LoginForm.LoginForm>();
        if (loginForm.ShowDialog() == DialogResult.OK)
        {
            InitializePermissions();

            var cierreCajaService = ServiceProvider.GetRequiredService<CierreCajaService>();
            var currentUser = SessionManager.CurrentUser;

            if (currentUser != null && (currentUser.Rol == "Admin" || currentUser.Rol == "Cajero"))
            {
                var cajaAbierta = cierreCajaService.ObtenerCajaAbiertaAsync(currentUser.UsuarioId).Result;
                if (cajaAbierta == null)
                {
                    var aperturaForm = ServiceProvider.GetRequiredService<GBPColmadoNet.UI.Forms.Ventas.AperturaCajaForm>();
                    if (aperturaForm.ShowDialog() != DialogResult.OK)
                    {
                        Application.Exit();
                        return;
                    }
                }
            }

            Application.Run(ServiceProvider.GetRequiredService<MainForm>());
        }
        else
        {
            Application.Exit();
        }
    }

    private static void ConfigureServices(ServiceCollection services)
    {

        var connectionString = System.Configuration.ConfigurationManager
            .ConnectionStrings["GBPColmado"].ConnectionString;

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