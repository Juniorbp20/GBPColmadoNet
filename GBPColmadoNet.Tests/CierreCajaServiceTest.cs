using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using Microsoft.EntityFrameworkCore;
using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.Tests
{
    public class CierreCajaServiceTest
    {
        [Fact]
        public async Task Buscar_CuandoExisteCierre_RetornaEntidad()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.CierresCajas.Add(CreateCierre(id: 1, montoInicial: 2000m, estado: "Abierta"));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new CierreCajaService(context);

            // Act
            var result = await service.Buscar(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result!.CierreId);
            Assert.Equal(2000m, result.MontoInicial);
            Assert.Empty(context.ChangeTracker.Entries());
        }

        [Fact]
        public async Task Buscar_CuandoNoExisteCierre_RetornaNull()
        {
            // Arrange
            await using var context = TestDbContextFactory.CreateContext(TestDbContextFactory.NewDataBaseName());
            var service = new CierreCajaService(context);

            // Act
            var result = await service.Buscar(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetList_CuandoSeFiltraPorEstado_RetornaCoincidencias()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.CierresCajas.AddRange(
                    CreateCierre(id: 1, estado: "Cerrada"),
                    CreateCierre(id: 2, estado: "Abierta"),
                    CreateCierre(id: 3, estado: "Cerrada")
                );
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new CierreCajaService(context);

            // Act
            var result = await service.GetList(c => c.Estado == "Cerrada"); // Variable real: Estado

            // Assert
            Assert.Equal(2, result.Count);
            Assert.All(result, c => Assert.Equal("Cerrada", c.Estado));
        }

        [Fact]
        public async Task Guardar_CuandoCierreNoExiste_InsertaYRetornaTrue()
        {
            // Arrange
            await using var context = TestDbContextFactory.CreateContext(TestDbContextFactory.NewDataBaseName());
            var service = new CierreCajaService(context);
            var nuevoCierre = CreateCierre(id: 10, montoInicial: 5000m, esperado: 15000m);

            // Act
            var result = await service.Guardar(nuevoCierre);

            // Assert
            Assert.True(result);
            var saved = await context.CierresCajas.FirstOrDefaultAsync(c => c.CierreId == 10);
            Assert.NotNull(saved);
            Assert.Equal(5000m, saved!.MontoInicial);
            Assert.Equal(15000m, saved.MontoFinalEsperado);
        }

        [Fact]
        public async Task Guardar_CuandoCierreExiste_ModificaYRetornaTrue()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.CierresCajas.Add(CreateCierre(id: 20, estado: "Abierta"));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new CierreCajaService(context);

            var updated = CreateCierre(id: 20, estado: "Cerrada");
            updated.FechaCierre = DateTime.Now;

            // Act
            var result = await service.Guardar(updated);

            // Assert
            Assert.True(result);
            var saved = await context.CierresCajas.FirstOrDefaultAsync(c => c.CierreId == 20);
            Assert.NotNull(saved);
            Assert.Equal("Cerrada", saved!.Estado);
            Assert.NotNull(saved.FechaCierre);
        }

        [Fact]
        public async Task Existe_CuandoCierreExiste_RetornaTrue()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.CierresCajas.Add(CreateCierre(id: 5, estado: "Abierta"));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new CierreCajaService(context);

            // Act
            var exists = await service.Existe(5);

            // Assert
            Assert.True(exists);
        }

        [Fact]
        public async Task Eliminar_CuandoExisteCierre_LoBorraYRetornaTrue()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.CierresCajas.Add(CreateCierre(id: 50, estado: "Abierta"));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new CierreCajaService(context);

            // Act
            var result = await service.Eliminar(50);

            // Assert
            Assert.True(result);
            var eliminado = await context.CierresCajas.FindAsync(50);
            Assert.Null(eliminado);
        }

        [Fact]
        public async Task ObtenerCajaAbierta_SoloRetornaLaAbiertaDelUsuario()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                var deOtroUsuario = CreateCierre(id: 3, estado: EstadosCaja.Abierta);
                deOtroUsuario.UsuarioId = 2;
                seedContext.CierresCajas.AddRange(
                    CreateCierre(id: 1, estado: EstadosCaja.Cerrada),
                    CreateCierre(id: 2, estado: EstadosCaja.Abierta),
                    deOtroUsuario);
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new CierreCajaService(context);

            // Act
            var result = await service.ObtenerCajaAbiertaAsync(usuarioId: 1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result!.CierreId);
        }

        [Fact]
        public void EstadoPorDefectoEnBD_CoincideConEstadoAbiertaDelCodigo()
        {
            using var context = TestDbContextFactory.CreateContext(TestDbContextFactory.NewDataBaseName());

            var estado = context.Model.FindEntityType(typeof(CierresCaja))!.FindProperty(nameof(CierresCaja.Estado))!;

            Assert.Equal(EstadosCaja.Abierta, estado.GetDefaultValue());
        }

        [Theory]
        [InlineData("Admin", true)]
        [InlineData("Cajero", true)]
        [InlineData("Almacen", false)]
        [InlineData(null, false)]
        public void UsaCaja_SoloAdminYCajero(string? rol, bool esperado)
        {
            Assert.Equal(esperado, CierreCajaService.UsaCaja(rol));
        }

        [Theory]
        [InlineData("Cajero", "Abierta", false, false)]
        [InlineData("Admin", "Abierta", false, false)]
        [InlineData("Cajero", "Cerrada", true, true)]
        [InlineData("Almacen", "Abierta", true, false)]
        public async Task PuedeSalir_Y_NecesitaAbrirCaja_SegunRolYCaja(string rol, string estado, bool puedeSalir, bool necesitaAbrir)
        {
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.CierresCajas.Add(CreateCierre(id: 1, estado: estado));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new CierreCajaService(context);
            var usuario = new Usuario { UsuarioId = 1, Rol = rol };

            Assert.Equal(puedeSalir, await service.PuedeSalirAsync(usuario));
            Assert.Equal(necesitaAbrir, await service.NecesitaAbrirCajaAsync(usuario));
        }

        [Fact]
        public async Task PuedeSalir_CajaAbiertaDeOtroUsuario_NoBloquea()
        {
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.CierresCajas.Add(CreateCierre(id: 1, estado: "Abierta"));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new CierreCajaService(context);

            Assert.True(await service.PuedeSalirAsync(new Usuario { UsuarioId = 2, Rol = "Cajero" }));
            Assert.True(await service.PuedeSalirAsync(null));
            Assert.False(await service.NecesitaAbrirCajaAsync(null));
        }

        private static CierresCaja CreateCierre(int id, string estado = "Abierta", decimal montoInicial = 1000m, decimal esperado = 1000m)
        {
            return new CierresCaja
            {
                CierreId = id,
                UsuarioId = 1,
                FechaApertura = DateTime.Now,
                MontoInicial = montoInicial,
                MontoFinalEsperado = esperado,
                Estado = estado
            };
        }
    }
}