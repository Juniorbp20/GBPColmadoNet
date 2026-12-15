using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Tests
{
    [Collection("Sesion")] // usa SessionManager (estático)
    public class ConteoLimitadoTest
    {
        private static async Task<string> SeedAsync()
        {
            var db = TestDbContextFactory.NewDataBaseName();
            await using var c = TestDbContextFactory.CreateContext(db);
            c.Productos.Add(new Producto { ProductoId = 1, Nombre = "Arroz", PrecioVenta = 50, Stock = 5, Activo = true, CantidadPorRecibir = 24 });
            c.Usuarios.Add(new Usuario { UsuarioId = 7, Username = "almacen", PasswordHash = "x", Rol = "Almacen", Activo = true });
            await c.SaveChangesAsync();
            return db;
        }

        private static async Task<Producto> LeerAsync(string db)
        {
            await using var c = TestDbContextFactory.CreateContext(db);
            return (await c.Productos.FindAsync(1))!;
        }

        [Fact]
        public async Task TresConteosMalos_BloqueanAunqueElCuartoSeaCorrecto()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);
            var service = new ProductoService(context);

            Assert.Equal(ResultadoEntrada.CantidadNoCoincide, await service.RegistrarEntradaAsync(1, 23));
            Assert.Equal(2, await service.ConteosRestantesAsync(1));
            Assert.Equal(ResultadoEntrada.CantidadNoCoincide, await service.RegistrarEntradaAsync(1, 25));
            Assert.Equal(ResultadoEntrada.ConteoBloqueado, await service.RegistrarEntradaAsync(1, 22));
            Assert.Equal(ResultadoEntrada.ConteoBloqueado, await service.RegistrarEntradaAsync(1, 24));

            var p = await LeerAsync(db);
            Assert.Equal(5m, p.Stock);
            Assert.Equal(24m, p.CantidadPorRecibir);
            Assert.Equal(3, p.ConteosFallidos);
            Assert.Equal(22m, p.UltimoConteoFallido);
        }

        [Fact]
        public async Task Desbloquear_PermiteContarDeNuevo()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);
            var service = new ProductoService(context);
            for (int i = 0; i < ProductoService.MaxConteosFallidos; i++) await service.RegistrarEntradaAsync(1, 1);

            Assert.True(await service.DesbloquearConteoAsync(1));
            Assert.Equal(ResultadoEntrada.Registrada, await service.RegistrarEntradaAsync(1, 24));

            var p = await LeerAsync(db);
            Assert.Equal(29m, p.Stock);
            Assert.Equal(0, p.ConteosFallidos);
            Assert.Null(p.UltimoConteoFallido);
        }

        [Fact]
        public async Task CambiarLaCantidadEsperada_ReiniciaLosConteos()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);
            var service = new ProductoService(context);
            for (int i = 0; i < ProductoService.MaxConteosFallidos; i++) await service.RegistrarEntradaAsync(1, 1);

            await service.DefinirPorRecibirAsync(1, 20);

            Assert.Equal(0, (await LeerAsync(db)).ConteosFallidos);
            Assert.Equal(ResultadoEntrada.Registrada, await service.RegistrarEntradaAsync(1, 20));
        }

        [Fact]
        public async Task EntradaCorrectaTrasFallos_LoAnotaEnElHistorial()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);
            var service = new ProductoService(context);
            await service.RegistrarEntradaAsync(1, 23);
            Assert.Equal(ResultadoEntrada.Registrada, await service.RegistrarEntradaAsync(1, 24));

            await using var verify = TestDbContextFactory.CreateContext(db);
            var m = await verify.MovimientosInventario.SingleAsync();
            Assert.Contains("1 conteo", m.Nota);
            Assert.Equal(0, (await verify.Productos.FindAsync(1))!.ConteosFallidos);
        }

        [Fact]
        public async Task ConteoFallido_QuedaEnLaBitacoraConElUsuario()
        {
            var db = await SeedAsync();
            SessionManager.Login(new Usuario { UsuarioId = 7, Username = "almacen", Rol = "Almacen" });
            try
            {
                await using var context = TestDbContextFactory.CreateContext(db);
                await new ProductoService(context).RegistrarEntradaAsync(1, 23);

                await using var verify = TestDbContextFactory.CreateContext(db);
                var b = await verify.Bitacoras.SingleAsync();
                Assert.Equal(7, b.UsuarioId);
                Assert.Equal("Conteo fallido", b.Accion);
                Assert.Contains("contó 23", b.Descripcion);
                Assert.Contains("esperaba 24", b.Descripcion);
            }
            finally
            {
                SessionManager.Logout();
            }
        }
    }
}

namespace GBPColmadoNet.Tests
{
    /// <summary>Pruebas que inician sesión: corren solas porque SessionManager es estático.</summary>
    [CollectionDefinition("Sesion", DisableParallelization = true)]
    public class SesionCollection { }
}
