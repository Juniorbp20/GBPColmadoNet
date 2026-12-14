using System;
using System.Threading.Tasks;
using Xunit;
using Microsoft.EntityFrameworkCore;
using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.Tests
{
    public class UsuarioServicesTest
    {
        [Fact]
        public async Task Guardar_CuandoUsuarioNoExiste_InsertaYRetornaTrue()
        {
            // Arrange
            await using var context = TestDbContextFactory.CreateContext(TestDbContextFactory.NewDataBaseName());
            var service = new UsuarioServices(context);
            var nuevoUsuario = CreateUsuario(id: 10, username: "admin_sys");

            // Act
            var result = await service.Guardar(nuevoUsuario);

            // Assert
            Assert.True(result);

            var saved = await context.Usuarios.FirstOrDefaultAsync(u => u.UsuarioId == 10);
            Assert.NotNull(saved);
            Assert.Equal("admin_sys", saved!.Username);
        }

        [Fact]
        public async Task Guardar_CuandoUsuarioExiste_ModificaYRetornaTrue()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();

            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.Usuarios.Add(CreateUsuario(id: 20, username: "caja_1"));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new UsuarioServices(context);

            var updated = CreateUsuario(id: 20, username: "caja_principal");

            // Act
            var result = await service.Guardar(updated);

            // Assert
            Assert.True(result);

            var saved = await context.Usuarios.FirstOrDefaultAsync(u => u.UsuarioId == 20);
            Assert.NotNull(saved);
            Assert.Equal("caja_principal", saved!.Username);
        }

        [Fact]
        public async Task Buscar_CuandoExisteUsuario_RetornaEntidad()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.Usuarios.Add(CreateUsuario(id: 1, username: "bonifacio_dev"));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new UsuarioServices(context);

            // Act
            var result = await service.Buscar(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result!.UsuarioId);
            Assert.Equal("bonifacio_dev", result.Username);
            Assert.Empty(context.ChangeTracker.Entries());
        }

        [Fact]
        public async Task Buscar_CuandoNoExisteUsuario_RetornaNull()
        {
            // Arrange
            await using var context = TestDbContextFactory.CreateContext(TestDbContextFactory.NewDataBaseName());
            var service = new UsuarioServices(context);

            // Act
            var result = await service.Buscar(99);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetList_CuandoSeFiltraPorRol_RetornaCoincidencias()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.Usuarios.AddRange(
                    CreateUsuario(id: 1, username: "admin", rol: "Admin"),
                    CreateUsuario(id: 2, username: "cajero1", rol: "Cajero"),
                    CreateUsuario(id: 3, username: "cajero2", rol: "Cajero")
                );
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new UsuarioServices(context);

            // Act
            var result = await service.GetList(u => u.Rol == "Cajero");

            // Assert
            Assert.Equal(2, result.Count);
            Assert.All(result, u => Assert.Equal("Cajero", u.Rol));
        }

        [Fact]
        public async Task Eliminar_CuandoExisteUsuario_LoBorraYRetornaTrue()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.Usuarios.Add(CreateUsuario(id: 1, username: "usuario_a_eliminar"));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new UsuarioServices(context);

            // Act
            var result = await service.Eliminar(1);

            // Assert
            Assert.True(result);
            var eliminado = await context.Usuarios.FindAsync(1);
            Assert.Null(eliminado);
        }

        [Fact]
        public async Task Autenticar_ConCredencialesCorrectas_RetornaUsuario()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            var passwordPlainText = "MiClaveSecreta";
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(passwordPlainText);

            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.Usuarios.Add(CreateUsuario(id: 1, username: "test_user", passwordHash: passwordHash));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new UsuarioServices(context);

            // Act
            var result = await service.AutenticarAsync("test_user", passwordPlainText);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("test_user", result!.Username);
        }

        [Fact]
        public async Task Autenticar_ConCredencialesIncorrectas_RetornaNull()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            var passwordPlainText = "MiClaveSecreta";
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(passwordPlainText);

            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.Usuarios.Add(CreateUsuario(id: 1, username: "test_user", passwordHash: passwordHash));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new UsuarioServices(context);

            // Act
            var result = await service.AutenticarAsync("test_user", "ClaveEquivocada");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task Autenticar_ConContrasenaEnTextoPlanoEnBD_RetornaNull()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.Usuarios.Add(CreateUsuario(id: 1, username: "legacy", passwordHash: "12345"));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new UsuarioServices(context);

            // Act
            var result = await service.AutenticarAsync("legacy", "12345");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task Autenticar_ConUsuarioInactivo_RetornaNull()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                var usuario = CreateUsuario(id: 1, username: "inactivo", passwordHash: BCrypt.Net.BCrypt.HashPassword("clave"));
                usuario.Activo = false;
                seedContext.Usuarios.Add(usuario);
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new UsuarioServices(context);

            // Act
            var result = await service.AutenticarAsync("inactivo", "clave");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task MigrarContrasenas_ConvierteTextoPlanoAHashYPermiteEntrar()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            var hashExistente = BCrypt.Net.BCrypt.HashPassword("yaSegura");
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.Usuarios.AddRange(
                    CreateUsuario(id: 1, username: "legacy", passwordHash: "12345"),
                    CreateUsuario(id: 2, username: "moderno", passwordHash: hashExistente),
                    CreateUsuario(id: 3, username: "vacio", passwordHash: ""));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new UsuarioServices(context);

            // Act
            var migrados = await service.MigrarContrasenasEnTextoPlanoAsync();

            // Assert
            Assert.Equal(1, migrados);

            await using var verify = TestDbContextFactory.CreateContext(dbName);
            var legacy = await verify.Usuarios.SingleAsync(u => u.UsuarioId == 1);
            Assert.True(UsuarioServices.EsHashBCrypt(legacy.PasswordHash));
            Assert.True(BCrypt.Net.BCrypt.Verify("12345", legacy.PasswordHash));
            Assert.Equal(hashExistente, (await verify.Usuarios.SingleAsync(u => u.UsuarioId == 2)).PasswordHash);
            Assert.Equal("", (await verify.Usuarios.SingleAsync(u => u.UsuarioId == 3)).PasswordHash);

            Assert.NotNull(await service.AutenticarAsync("legacy", "12345"));
            Assert.Null(await service.AutenticarAsync("vacio", ""));
        }

        [Fact]
        public async Task MigrarContrasenas_SegundaEjecucion_NoCambiaNada()
        {
            // Arrange
            var dbName = TestDbContextFactory.NewDataBaseName();
            await using (var seedContext = TestDbContextFactory.CreateContext(dbName))
            {
                seedContext.Usuarios.Add(CreateUsuario(id: 1, username: "legacy", passwordHash: "12345"));
                await seedContext.SaveChangesAsync();
            }

            await using var context = TestDbContextFactory.CreateContext(dbName);
            var service = new UsuarioServices(context);
            await service.MigrarContrasenasEnTextoPlanoAsync();
            var hashTrasPrimera = (await service.Buscar(1))!.PasswordHash;

            // Act
            var migrados = await service.MigrarContrasenasEnTextoPlanoAsync();

            // Assert
            Assert.Equal(0, migrados);
            Assert.Equal(hashTrasPrimera, (await service.Buscar(1))!.PasswordHash);
        }

        [Theory]
        [InlineData(null, false)]
        [InlineData("", false)]
        [InlineData("12345", false)]
        [InlineData("$2a$11$tooShort", false)]
        public void EsHashBCrypt_ConValoresNoHash_RetornaFalse(string? valor, bool esperado)
        {
            Assert.Equal(esperado, UsuarioServices.EsHashBCrypt(valor));
        }

        [Fact]
        public void EsHashBCrypt_ConHashReal_RetornaTrue()
        {
            Assert.True(UsuarioServices.EsHashBCrypt(BCrypt.Net.BCrypt.HashPassword("x")));
        }

        private static Usuario CreateUsuario(
            int id,
            string username,
            string rol = "Admin",
            string? passwordHash = null)
        {
            return new Usuario
            {
                UsuarioId = id,
                Username = username,
                PasswordHash = passwordHash ?? "12345",
                Rol = rol,
                FechaRegistro = DateTime.Now
            };
        }
    }
}
