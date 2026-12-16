using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using GBPColmadoNet.Api;
using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GBPColmadoNet.Tests
{
    /// <summary>La API completa (rutas, tokens, roles) contra una base en memoria.</summary>
    public class ApiTest : IDisposable
    {
        private const string Clave = "clave-de-prueba";
        private readonly string _db = TestDbContextFactory.NewDataBaseName();
        private readonly WebApplicationFactory<Program> _app;

        public ApiTest()
        {
            using (var c = TestDbContextFactory.CreateContext(_db))
            {
                string hash = BCrypt.Net.BCrypt.HashPassword(Clave);
                c.Usuarios.AddRange(
                    new Usuario { UsuarioId = 1, Username = "admin", PasswordHash = hash, Rol = "Admin", Activo = true },
                    new Usuario { UsuarioId = 2, Username = "maria", PasswordHash = hash, Rol = "Cajero", Activo = true },
                    new Usuario { UsuarioId = 3, Username = "luis", PasswordHash = hash, Rol = "Almacen", Activo = true },
                    new Usuario { UsuarioId = 4, Username = "viejo", PasswordHash = hash, Rol = "Cajero", Activo = false });
                c.Productos.AddRange(
                    new Producto { ProductoId = 1, CodigoBarras = "7460001001", Nombre = "Arroz selecto", UnidadVenta = UnidadVenta.Libra, PrecioCompra = 28, PrecioVenta = 35, TasaItbis = 0, Stock = 100, Activo = true },
                    new Producto { ProductoId = 2, CodigoBarras = "7460003001", Nombre = "Refresco 2 L", UnidadVenta = UnidadVenta.Unidad, PrecioCompra = 70, PrecioVenta = 95, TasaItbis = 18, Stock = 10, StockMinimo = 12, Activo = true },
                    new Producto { ProductoId = 3, CodigoBarras = "7460009999", Nombre = "Descontinuado", PrecioVenta = 10, Stock = 5, Activo = false });
                c.Clientes.Add(new Cliente { ClienteId = 1, Nombre = "María Rodríguez", Activo = true });
                c.SaveChanges();
            }

            _app = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
            {
                b.UseSetting("Jwt:Clave", "una-clave-de-pruebas-de-al-menos-32-caracteres");
                b.ConfigureServices(s =>
                {
                    // Cambiar SQL Server por la base en memoria de esta prueba.
                    foreach (var d in s.Where(d => d.ServiceType == typeof(ColmadoContext) ||
                                                   d.ServiceType == typeof(DbContextOptions<ColmadoContext>) ||
                                                   d.ServiceType.Name.StartsWith("IDbContextOptionsConfiguration")).ToList())
                        s.Remove(d);
                    s.AddScoped<ColmadoContext>(_ => TestDbContextFactory.CreateContext(_db));
                });
            });
        }

        public void Dispose() => _app.Dispose();

        private async Task<HttpClient> ClienteAsync(string usuario)
        {
            var http = _app.CreateClient();
            var r = await http.PostAsJsonAsync("/api/auth/login", new SolicitudLogin(usuario, Clave));
            r.EnsureSuccessStatusCode();
            var login = await r.Content.ReadFromJsonAsync<RespuestaLogin>();
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login!.Token);
            return http;
        }

        [Fact]
        public async Task Estado_RespondeSinIniciarSesion()
        {
            var estado = await _app.CreateClient().GetFromJsonAsync<EstadoServidor>("/api/estado");
            Assert.Equal("ok", estado!.Servidor);
            Assert.True(estado.BaseDeDatos);
            Assert.Equal(Environment.MachineName, estado.Equipo);
        }

        [Theory]
        [InlineData("admin", "otra")]
        [InlineData("nadie", Clave)]
        [InlineData("viejo", Clave)]
        public async Task Login_Incorrecto_401(string usuario, string clave)
        {
            var r = await _app.CreateClient().PostAsJsonAsync("/api/auth/login", new SolicitudLogin(usuario, clave));
            Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode);
        }

        [Fact]
        public async Task Login_DevuelveTokenYRol()
        {
            var r = await _app.CreateClient().PostAsJsonAsync("/api/auth/login", new SolicitudLogin("maria", Clave));
            var login = await r.Content.ReadFromJsonAsync<RespuestaLogin>();
            Assert.Equal("Cajero", login!.Rol);
            Assert.Equal(2, login.UsuarioId);
            Assert.False(string.IsNullOrEmpty(login.Token));
        }

        [Fact]
        public async Task SinToken_401()
        {
            var r = await _app.CreateClient().GetAsync("/api/productos");
            Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode);
        }

        [Fact]
        public async Task TokenFalso_401()
        {
            var http = _app.CreateClient();
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "abc.def.ghi");
            Assert.Equal(HttpStatusCode.Unauthorized, (await http.GetAsync("/api/productos")).StatusCode);
        }

        [Fact]
        public async Task Productos_SoloActivos_YPorCodigo()
        {
            var http = await ClienteAsync("maria");

            var lista = await http.GetFromJsonAsync<List<ProductoDto>>("/api/productos");
            Assert.Equal(new[] { "Arroz selecto", "Refresco 2 L" }, lista!.Select(p => p.Nombre));

            var refresco = await http.GetFromJsonAsync<ProductoDto>("/api/productos/codigo/7460003001");
            Assert.Equal(112.10m, refresco!.PrecioFinal);
            Assert.False(refresco.PorPeso);
            Assert.Equal(HttpStatusCode.NotFound, (await http.GetAsync("/api/productos/codigo/7460009999")).StatusCode);
        }

        [Fact]
        public async Task Venta_UsaPrecioDelServidor_DescuentaStock_YQuedaANombreDelCajero()
        {
            var http = await ClienteAsync("maria");

            var r = await http.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi(
                [new LineaVentaApi(1, 1.5m), new LineaVentaApi(2, 2)], MontoRecibido: 500));

            Assert.Equal(HttpStatusCode.Created, r.StatusCode);
            var venta = await r.Content.ReadFromJsonAsync<VentaRegistrada>();
            Assert.Equal(52.50m + 224.20m, venta!.Total);   // 1.5 lb × 35 + 2 × 95 con 18 %
            Assert.Equal(500m - 276.70m, venta.Cambio);

            using var c = TestDbContextFactory.CreateContext(_db);
            Assert.Equal(98.5m, c.Productos.Find(1)!.Stock);
            Assert.Equal(2, c.Ventas.Single().UsuarioId);
            Assert.All(c.MovimientosInventario, m => Assert.Equal(2, m.UsuarioId));
        }

        [Fact]
        public async Task Venta_ConErrores_400ConMotivo()
        {
            var http = await ClienteAsync("maria");

            var sinStock = await http.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(2, 50)], MontoRecibido: 9999));
            Assert.Equal(HttpStatusCode.BadRequest, sinStock.StatusCode);
            Assert.Contains("Stock insuficiente", (await sinStock.Content.ReadFromJsonAsync<Problema>())!.Error);

            var pagoCorto = await http.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(2, 1)], MontoRecibido: 10));
            Assert.Contains("Pago insuficiente", (await pagoCorto.Content.ReadFromJsonAsync<Problema>())!.Error);

            var noExiste = await http.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(77, 1)], MontoRecibido: 10));
            Assert.Equal(HttpStatusCode.BadRequest, noExiste.StatusCode);

            using var c = TestDbContextFactory.CreateContext(_db);
            Assert.Empty(c.Ventas);
        }

        [Fact]
        public async Task VentaACredito_CreaLaCuenta()
        {
            var http = await ClienteAsync("maria");
            var r = await http.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(2, 1)], TipoPago: "Crédito", ClienteId: 1));
            Assert.Equal(HttpStatusCode.Created, r.StatusCode);

            using var c = TestDbContextFactory.CreateContext(_db);
            Assert.Equal(112.10m, c.CuentasPorCobrars.Single().BalancePendiente);
        }

        [Fact]
        public async Task Roles_CadaUnoEnLoSuyo()
        {
            var cajero = await ClienteAsync("maria");
            var almacen = await ClienteAsync("luis");
            var admin = await ClienteAsync("admin");

            Assert.Equal(HttpStatusCode.Forbidden, (await cajero.GetAsync("/api/panel")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await cajero.GetAsync("/api/productos/por-pedir")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden,
                (await almacen.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(1, 1)], MontoRecibido: 100))).StatusCode);

            var porPedir = await almacen.GetFromJsonAsync<List<ProductoDto>>("/api/productos/por-pedir");
            Assert.Equal("Refresco 2 L", Assert.Single(porPedir!).Nombre);

            Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/api/panel")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/api/reportes/resumen?desde=2026-12-01&hasta=2026-12-31")).StatusCode);
        }
    }
}
