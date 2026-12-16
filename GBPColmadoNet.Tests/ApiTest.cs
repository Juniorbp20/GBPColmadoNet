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

        [Fact]
        public async Task Productos_TraenStockMinimoYPorPedir()
        {
            var http = await ClienteAsync("luis");
            var lista = await http.GetFromJsonAsync<List<ProductoDto>>("/api/productos");

            var refresco = lista!.Single(p => p.Nombre == "Refresco 2 L");
            Assert.Equal(12m, refresco.StockMinimo);
            Assert.True(refresco.PorPedir);
            var arroz = lista.Single(p => p.Nombre == "Arroz selecto");
            Assert.Equal(Producto.StockMinimoPredeterminado, arroz.StockMinimo);
            Assert.False(arroz.PorPedir);
        }

        [Fact]
        public async Task Fiao_ListaDetalleYAbono()
        {
            var cajero = await ClienteAsync("maria");
            await cajero.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(2, 1)], TipoPago: "Crédito", ClienteId: 1));
            await cajero.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(1, 2)], TipoPago: "Crédito", ClienteId: 1));

            var deudores = await cajero.GetFromJsonAsync<List<ClienteConDeuda>>("/api/fiao");
            var maria = Assert.Single(deudores!);
            Assert.Equal(112.10m + 70m, maria.Balance);
            Assert.Equal(2, maria.Cuentas);
            Assert.Empty((await cajero.GetFromJsonAsync<List<ClienteConDeuda>>("/api/fiao?buscar=pedro"))!);

            var detalle = await cajero.GetFromJsonAsync<FiaoCliente>("/api/fiao/1");
            Assert.Equal(2, detalle!.Cuentas.Count);
            var primera = detalle.Cuentas[0];

            var r = await cajero.PostAsJsonAsync("/api/fiao/abonos", new SolicitudAbono(primera.CuentaId, 50));
            Assert.Equal(HttpStatusCode.OK, r.StatusCode);
            var abono = await r.Content.ReadFromJsonAsync<AbonoRegistrado>();
            Assert.Equal(primera.Balance - 50, abono!.BalanceCuenta);
            Assert.Equal(maria.Balance - 50, abono.BalanceCliente);

            var deMas = await cajero.PostAsJsonAsync("/api/fiao/abonos", new SolicitudAbono(primera.CuentaId, 10_000));
            Assert.Equal(HttpStatusCode.BadRequest, deMas.StatusCode);
            Assert.Contains("mayor", (await deMas.Content.ReadFromJsonAsync<Problema>())!.Error);

            // Saldar la cuenta la saca de las pendientes.
            await cajero.PostAsJsonAsync("/api/fiao/abonos", new SolicitudAbono(primera.CuentaId, abono.BalanceCuenta));
            detalle = await cajero.GetFromJsonAsync<FiaoCliente>("/api/fiao/1");
            Assert.Single(detalle!.Cuentas);
            Assert.Equal(2, detalle.UltimosAbonos.Count);

            using var c = TestDbContextFactory.CreateContext(_db);
            Assert.All(c.Abonos, a => Assert.Equal(2, a.UsuarioId));

            var almacen = await ClienteAsync("luis");
            Assert.Equal(HttpStatusCode.Forbidden, (await almacen.GetAsync("/api/fiao")).StatusCode);
        }

        [Fact]
        public async Task Ventas_DelDia_ElCajeroVeLasSuyas_YElAdminTodas()
        {
            var cajero = await ClienteAsync("maria");
            var admin = await ClienteAsync("admin");
            await cajero.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(2, 2)], Descuento: 4.20m, MontoRecibido: 500));
            await admin.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(1, 1)], MontoRecibido: 100));

            var suyas = await cajero.GetFromJsonAsync<List<VentaResumen>>("/api/ventas");
            var venta = Assert.Single(suyas!);
            Assert.Equal("maria", venta.Cajero);
            Assert.Equal(2, (await admin.GetFromJsonAsync<List<VentaResumen>>("/api/ventas"))!.Count);
            Assert.Empty((await admin.GetFromJsonAsync<List<VentaResumen>>("/api/ventas?fecha=2020-01-01"))!);

            var detalle = await cajero.GetFromJsonAsync<VentaDetalle>($"/api/ventas/{venta.VentaId}");
            Assert.Equal(190m, detalle!.Subtotal);
            Assert.Equal(4.20m, detalle.Descuento);
            Assert.Equal(34.20m, detalle.Itbis);
            Assert.Equal(220m, detalle.Total);
            Assert.Equal(2m, Assert.Single(detalle.Lineas).Cantidad);

            var ajena = (await admin.GetFromJsonAsync<List<VentaResumen>>("/api/ventas"))!.First(v => v.Cajero == "admin");
            Assert.Equal(HttpStatusCode.NotFound, (await cajero.GetAsync($"/api/ventas/{ajena.VentaId}")).StatusCode);
        }
    
        [Fact]
        public async Task Caja_AbrirVenderYCuadrar()
        {
            var cajero = await ClienteAsync("maria");
            Assert.False((await cajero.GetFromJsonAsync<EstadoCaja>("/api/caja"))!.Abierta);
            Assert.Equal(HttpStatusCode.BadRequest, (await cajero.PostAsJsonAsync("/api/caja/cerrar", new SolicitudMonto(0))).StatusCode);

            Assert.Equal(HttpStatusCode.OK, (await cajero.PostAsJsonAsync("/api/caja/abrir", new SolicitudMonto(1000))).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await cajero.PostAsJsonAsync("/api/caja/abrir", new SolicitudMonto(1000))).StatusCode);

            await cajero.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(1, 2)], MontoRecibido: 100));
            await cajero.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(2, 1)], TipoPago: "Crédito", ClienteId: 1));
            var cuenta = (await cajero.GetFromJsonAsync<FiaoCliente>("/api/fiao/1"))!.Cuentas.Single();
            await cajero.PostAsJsonAsync("/api/fiao/abonos", new SolicitudAbono(cuenta.CuentaId, 50));

            var caja = await cajero.GetFromJsonAsync<EstadoCaja>("/api/caja");
            Assert.Equal(70m, caja!.VentasEfectivo);
            Assert.Equal(112.10m, caja.VentasCredito);
            Assert.Equal(50m, caja.Abonos);
            Assert.Equal(1120m, caja.Esperado);

            var r = await cajero.PostAsJsonAsync("/api/caja/cerrar", new SolicitudMonto(1100));
            var cierre = await r.Content.ReadFromJsonAsync<CajaCerrada>();
            Assert.Equal(-20m, cierre!.Diferencia);
            Assert.False((await cajero.GetFromJsonAsync<EstadoCaja>("/api/caja"))!.Abierta);

            using var c = TestDbContextFactory.CreateContext(_db);
            var guardado = c.CierresCajas.Single();
            Assert.Equal("Cerrada", guardado.Estado);
            Assert.Equal(1100m, guardado.MontoRealEntregado);
            Assert.Equal(-20m, guardado.Diferencia);

            var almacen = await ClienteAsync("luis");
            Assert.Equal(HttpStatusCode.Forbidden, (await almacen.GetAsync("/api/caja")).StatusCode);

            // El cuadre cerrado queda en la lista para compartirlo: el cajero ve el suyo y el admin todos.
            var cierres = await cajero.GetFromJsonAsync<List<CierreDto>>("/api/caja/cierres");
            var visto = Assert.Single(cierres!);
            Assert.Equal("maria", visto.Cajero);
            Assert.Equal(1120m, visto.Esperado);
            Assert.Equal(-20m, visto.Diferencia);
            var admin = await ClienteAsync("admin");
            Assert.Single((await admin.GetFromJsonAsync<List<CierreDto>>("/api/caja/cierres"))!);
        }

        [Fact]
        public async Task ComprobantesFiscales_RegistrarYVenderConNcf()
        {
            var admin = await ClienteAsync("admin");
            var cajero = await ClienteAsync("maria");
            Assert.Empty((await cajero.GetFromJsonAsync<List<TipoComprobanteDto>>("/api/ncf/disponibles"))!);
            Assert.Equal(HttpStatusCode.Forbidden, (await cajero.PostAsJsonAsync("/api/ncf", new SolicitudSecuencia("B02", 1, 100, null))).StatusCode);

            var malo = await admin.PostAsJsonAsync("/api/ncf", new SolicitudSecuencia("B03", 1, 100, null));
            Assert.Equal(HttpStatusCode.BadRequest, malo.StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync("/api/ncf", new SolicitudSecuencia("b02", 1, 20, null))).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync("/api/ncf", new SolicitudSecuencia("B01", 1, 100, null))).StatusCode);

            var tipos = await cajero.GetFromJsonAsync<List<TipoComprobanteDto>>("/api/ncf/disponibles");
            Assert.Equal(["B01", "B02"], tipos!.Select(t => t.Tipo));

            var r = await cajero.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(1, 1)], MontoRecibido: 35, TipoNcf: "B02"));
            var venta = await r.Content.ReadFromJsonAsync<VentaRegistrada>();
            Assert.Equal("B0200000001", venta!.Ncf);

            var sinRnc = await cajero.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(1, 1)], MontoRecibido: 35, TipoNcf: "B01"));
            Assert.Equal(HttpStatusCode.BadRequest, sinRnc.StatusCode);
            var r2 = await cajero.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(1, 1)], MontoRecibido: 35,
                TipoNcf: "B01", RncCliente: "1-01-12345-6", RazonSocial: "Colmado El Sol SRL"));
            var conRnc = await r2.Content.ReadFromJsonAsync<VentaRegistrada>();
            var detalle = await cajero.GetFromJsonAsync<VentaDetalle>($"/api/ventas/{conRnc!.VentaId}");
            Assert.Equal("B0100000001", detalle!.Ncf);
            Assert.Equal("Factura de crédito fiscal", detalle.TipoComprobante);
            Assert.Equal("101123456", detalle.RncCliente);
            Assert.Equal("Colmado El Sol SRL", detalle.RazonSocial);

            var lista = await cajero.GetFromJsonAsync<List<VentaResumen>>("/api/ventas");
            Assert.Equal(["B0100000001", "B0200000001"], lista!.Select(v => v.Ncf).OrderBy(x => x));

            var info = await admin.GetFromJsonAsync<ComprobantesInfo>("/api/ncf");
            Assert.Contains(info!.Avisos, a => a.StartsWith("B02: quedan solo 19"));
            var b02 = info.Secuencias.Single(s => s.Tipo == "B02");
            Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync($"/api/ncf/{b02.SecuenciaNcfId}/activa", new SolicitudActiva(false))).StatusCode);
            Assert.Equal(["B01"], (await cajero.GetFromJsonAsync<List<TipoComprobanteDto>>("/api/ncf/disponibles"))!.Select(t => t.Tipo));
        }

        [Fact]
        public async Task Reportes_PorHora_Trae24Horas()
        {
            var cajero = await ClienteAsync("maria");
            await cajero.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(1, 2)], MontoRecibido: 100));
            var admin = await ClienteAsync("admin");
            var hoy = DateTime.Today.ToString("yyyy-MM-dd");
            var horas = await admin.GetFromJsonAsync<List<GBPColmadoNet.Core.Services.FilaHora>>($"/api/reportes/por-hora?desde={hoy}&hasta={hoy}");
            Assert.Equal(24, horas!.Count);
            Assert.Equal(1, horas.Sum(h => h.Ventas));
            Assert.Equal(70m, horas.Sum(h => h.Vendido));
            Assert.Equal(HttpStatusCode.Forbidden, (await cajero.GetAsync("/api/reportes/por-hora")).StatusCode);
        }

        [Fact]
        public async Task Clientes_CrearEditarYDesactivar()
        {
            var http = await ClienteAsync("luis");
            var r = await http.PostAsJsonAsync("/api/clientes", new SolicitudCliente("  Pedro Gómez ", "809-555-1234"));
            Assert.Equal(HttpStatusCode.Created, r.StatusCode);
            var pedro = await r.Content.ReadFromJsonAsync<ClienteDto>();
            Assert.Equal("Pedro Gómez", pedro!.Nombre);

            Assert.Equal(HttpStatusCode.BadRequest, (await http.PostAsJsonAsync("/api/clientes", new SolicitudCliente("Pedro Gómez", null))).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await http.PostAsJsonAsync("/api/clientes", new SolicitudCliente(" ", null))).StatusCode);

            await http.PutAsJsonAsync($"/api/clientes/{pedro.ClienteId}", new SolicitudCliente("Pedro Gómez", "", Activo: false));
            Assert.DoesNotContain((await http.GetFromJsonAsync<List<ClienteDto>>("/api/clientes"))!, c => c.ClienteId == pedro.ClienteId);
            var todos = await http.GetFromJsonAsync<List<ClienteDto>>("/api/clientes?todos=true");
            var inactivo = todos!.Single(c => c.ClienteId == pedro.ClienteId);
            Assert.False(inactivo.Activo);
            Assert.Null(inactivo.Telefono);
        }

        [Fact]
        public async Task Inventario_EntradaContadaSalidaYPrecio()
        {
            var admin = await ClienteAsync("admin");
            var almacen = await ClienteAsync("luis");

            Assert.Equal(HttpStatusCode.Forbidden, (await almacen.PostAsJsonAsync("/api/inventario/2/por-recibir", new SolicitudCantidad(24))).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync("/api/inventario/2/por-recibir", new SolicitudCantidad(24))).StatusCode);

            // Almacén cuenta a ciegas: no ve cuánto se espera.
            var ficha = await almacen.GetFromJsonAsync<FichaProducto>("/api/inventario/2");
            Assert.True(ficha!.HayPorRecibir);
            Assert.Null(ficha.CantidadPorRecibir);
            Assert.Null(ficha.PrecioCompra);
            Assert.Equal(24m, (await admin.GetFromJsonAsync<FichaProducto>("/api/inventario/2"))!.CantidadPorRecibir);
            Assert.Equal("Refresco 2 L", Assert.Single((await almacen.GetFromJsonAsync<List<ProductoDto>>("/api/inventario/por-recibir"))!).Nombre);

            var mal = await almacen.PostAsJsonAsync("/api/inventario/2/entrada", new SolicitudCantidad(20));
            Assert.Contains("quedan 2", (await mal.Content.ReadFromJsonAsync<Problema>())!.Error);
            Assert.Equal(HttpStatusCode.OK, (await almacen.PostAsJsonAsync("/api/inventario/2/entrada", new SolicitudCantidad(24))).StatusCode);

            Assert.Equal(HttpStatusCode.BadRequest, (await almacen.PostAsJsonAsync("/api/inventario/2/salida", new SolicitudCantidad(1))).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await almacen.PostAsJsonAsync("/api/inventario/2/salida", new SolicitudCantidad(1.5m, "Rota"))).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await almacen.PostAsJsonAsync("/api/inventario/2/salida", new SolicitudCantidad(2, "Rota"))).StatusCode);

            ficha = await almacen.GetFromJsonAsync<FichaProducto>("/api/inventario/2");
            Assert.Equal(32m, ficha!.Producto.Stock);
            Assert.False(ficha.HayPorRecibir);
            Assert.Equal(["Salida", "Entrada"], ficha.Movimientos.Select(m => m.Tipo).ToArray());
            Assert.Equal("luis", ficha.Movimientos[0].Usuario);

            Assert.Equal(HttpStatusCode.Forbidden, (await almacen.PutAsJsonAsync("/api/inventario/2/precio", new SolicitudPrecio(100, 6))).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await admin.PutAsJsonAsync("/api/inventario/2/precio", new SolicitudPrecio(100, 6))).StatusCode);
            using var c = TestDbContextFactory.CreateContext(_db);
            var p = c.Productos.Single(x => x.ProductoId == 2);
            Assert.Equal((100m, 6m, 32m), (p.PrecioVenta, p.StockMinimo!.Value, p.Stock!.Value));

            var cajero = await ClienteAsync("maria");
            Assert.Equal(HttpStatusCode.Forbidden, (await cajero.GetAsync("/api/inventario/2")).StatusCode);
        }

        [Fact]
        public async Task Devoluciones_NoMasDeLoVendido_YMueveElStock()
        {
            var cajero = await ClienteAsync("maria");
            var r = await cajero.PostAsJsonAsync("/api/ventas", new SolicitudVentaApi([new LineaVentaApi(2, 3)], MontoRecibido: 500));
            var venta = await r.Content.ReadFromJsonAsync<VentaRegistrada>();
            Assert.Equal(HttpStatusCode.Forbidden,
                (await cajero.PostAsJsonAsync("/api/devoluciones", new SolicitudDevolucion(venta!.VentaId, 2, 1, "Devolver", "Dañado"))).StatusCode);

            var almacen = await ClienteAsync("luis");
            Assert.Equal(HttpStatusCode.OK,
                (await almacen.PostAsJsonAsync("/api/devoluciones", new SolicitudDevolucion(venta.VentaId, 2, 2, "Devolver", "Dañado"))).StatusCode);
            var deMas = await almacen.PostAsJsonAsync("/api/devoluciones", new SolicitudDevolucion(venta.VentaId, 2, 2, "Desechar", "Otra vez"));
            Assert.Contains("Solo se pueden devolver 1", (await deMas.Content.ReadFromJsonAsync<Problema>())!.Error);
            Assert.Equal(HttpStatusCode.BadRequest,
                (await almacen.PostAsJsonAsync("/api/devoluciones", new SolicitudDevolucion(venta.VentaId, 1, 1, "Devolver", "No vino"))).StatusCode);
            Assert.Equal(HttpStatusCode.OK,
                (await almacen.PostAsJsonAsync("/api/devoluciones", new SolicitudDevolucion(venta.VentaId, 2, 1, "Desechar", "Vencido"))).StatusCode);

            var factura = await almacen.GetFromJsonAsync<VentaDetalle>($"/api/devoluciones/venta/{venta.VentaId}");
            Assert.Equal(3m, Assert.Single(factura!.Lineas).Devuelto);
            Assert.Equal(2, (await almacen.GetFromJsonAsync<List<DevolucionDto>>("/api/devoluciones"))!.Count);

            using var c = TestDbContextFactory.CreateContext(_db);
            // 10 - 3 vendidos + 2 devueltos al inventario (lo desechado no vuelve).
            Assert.Equal(9m, c.Productos.Single(x => x.ProductoId == 2).Stock);
            Assert.Equal(190m, c.Devoluciones.Single(d => d.Motivo!.StartsWith("[Devolver")).MontoReembolsado);
        }
    
        [Fact]
        public async Task Inventario_CrearProducto_ConCategoriaYProveedorNuevos()
        {
            var almacen = await ClienteAsync("luis");
            var admin = await ClienteAsync("admin");
            var datos = new SolicitudProducto("7460005555", " Leche 1 L ", "Lácteos", "Distribuidora Norte", "Unidad", null, 60, 75, 18, 6, PorRecibir: 24);

            Assert.Equal(HttpStatusCode.BadRequest, (await almacen.PostAsJsonAsync("/api/inventario/productos", datos with { PrecioVenta = 50 })).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await almacen.PostAsJsonAsync("/api/inventario/productos", datos with { TasaItbis = 16 })).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await almacen.PostAsJsonAsync("/api/inventario/productos", datos with { SeVendePor = "Paquete" })).StatusCode);
            var repetido = await almacen.PostAsJsonAsync("/api/inventario/productos", datos with { Codigo = "7460009999" });
            Assert.Contains("inactivo", (await repetido.Content.ReadFromJsonAsync<Problema>())!.Error);

            // Almacén no define lo esperado: el producto empieza sin nada por recibir.
            var r = await almacen.PostAsJsonAsync("/api/inventario/productos", datos);
            Assert.Equal(HttpStatusCode.Created, r.StatusCode);
            var ficha = await r.Content.ReadFromJsonAsync<FichaProducto>();
            Assert.Equal("Leche 1 L", ficha!.Producto.Nombre);
            Assert.Equal(0m, ficha.Producto.Stock);
            Assert.False(ficha.HayPorRecibir);

            var r2 = await admin.PostAsJsonAsync("/api/inventario/productos", datos with { Codigo = "7460005556", Nombre = "Leche 2 L" });
            Assert.Equal(24m, (await r2.Content.ReadFromJsonAsync<FichaProducto>())!.CantidadPorRecibir);

            var catalogos = await almacen.GetFromJsonAsync<Catalogos>("/api/inventario/catalogos");
            Assert.Equal(["Lácteos"], catalogos!.Categorias);
            Assert.Equal(["Distribuidora Norte"], catalogos.Proveedores);

            var cajero = await ClienteAsync("maria");
            Assert.Equal(HttpStatusCode.Forbidden, (await cajero.PostAsJsonAsync("/api/inventario/productos", datos)).StatusCode);
        }
    }
}
