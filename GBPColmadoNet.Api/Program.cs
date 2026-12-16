using System.Threading.RateLimiting;
using GBPColmadoNet.Api.Endpoints;
using GBPColmadoNet.Api.Seguridad;
using GBPColmadoNet.Core.Services;
using GBPColmadoNet.Data.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

// Al arrancar con Windows (desde el programa de escritorio) la carpeta actual no es la de la API:
// se usa la del ejecutable para encontrar appsettings.json.
if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json")) &&
    File.Exists(Path.Combine(AppContext.BaseDirectory, "appsettings.json")))
{
    Directory.SetCurrentDirectory(AppContext.BaseDirectory);
}

var builder = WebApplication.CreateBuilder(args);

// Puerto 5080 en todas las tarjetas de red, salvo que se indique otro (launchSettings.json, --urls).
if (string.IsNullOrEmpty(builder.Configuration["urls"]))
    builder.WebHost.UseUrls("http://0.0.0.0:5080");

// Base de datos: la misma del programa de escritorio (appsettings.json → ConnectionStrings:GBPColmado).
builder.Services.AddDbContext<ColmadoContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("GBPColmado")
        ?? throw new InvalidOperationException("Falta ConnectionStrings:GBPColmado en appsettings.json.")));

// La lógica del negocio, compartida con el programa de escritorio.
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioActual, UsuarioDelToken>();
builder.Services.AddScoped<UsuarioServices>();
builder.Services.AddScoped<ProductoService>();
builder.Services.AddScoped<VentasService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<ReportesService>();
builder.Services.AddScoped<CuentasPorCobrarService>();
builder.Services.AddScoped<CierreCajaService>();
builder.Services.AddScoped<DevolucionService>();
builder.Services.AddScoped<NcfService>();

// Sesión con token (JWT) y permisos por rol.
builder.Services.AddSingleton<Tokens>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<Tokens>((o, tokens) => o.TokenValidationParameters = tokens.Validacion());
builder.Services.AddAuthorizationBuilder()
    .AddPolicy(Roles.PuedeVender, p => p.RequireRole(Roles.Admin, Roles.Cajero))
    .AddPolicy(Roles.PuedeVerInventario, p => p.RequireRole(Roles.Admin, Roles.Almacen))
    .AddPolicy(Roles.SoloAdmin, p => p.RequireRole(Roles.Admin));

// Contra quien prueba contraseñas: 10 intentos de inicio de sesión por minuto desde cada dirección.
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy(AuthEndpoints.LimiteLogin, ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "desconocido",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapEstado();
app.MapAuth();
app.MapProductos();
app.MapVentas();
app.MapFiao();
app.MapInventario();
app.MapCaja();
app.MapClientes();
app.MapDevoluciones();
app.MapComprobantes();
app.MapAdmin();

app.Run();

/// <summary>Visible para las pruebas de integración (WebApplicationFactory).</summary>
public partial class Program;
