using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.Tests
{
    public class RespaldoServiceTest
    {
        [Fact]
        public void CuentaServicio_SegunInstancia()
        {
            Assert.Equal(@"NT SERVICE\MSSQL$SQLEXPRESS", RespaldoService.CuentaServicio("SQLEXPRESS"));
            Assert.Equal(@"NT SERVICE\MSSQLSERVER", RespaldoService.CuentaServicio(null));
        }

        [Fact]
        public void BorrarAntiguos_ConservaLosMasRecientesDeEstaBase()
        {
            string carpeta = Path.Combine(Path.GetTempPath(), "gbp-respaldos-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(carpeta);
            try
            {
                var inicio = new DateTime(2026, 1, 1);
                for (int i = 0; i < RespaldoService.RespaldosAConservar + 5; i++)
                    File.WriteAllText(Path.Combine(carpeta, $"GBPColmadoDB_{inicio.AddDays(i):yyyy-MM-dd_HHmmss}.bak"), "x");
                File.WriteAllText(Path.Combine(carpeta, "OtraBase_2020-01-01_000000.bak"), "x");
                // Otra base cuyo nombre empieza igual: sus archivos ordenan antes y no deben contar ni borrarse.
                for (int i = 0; i < 3; i++)
                    File.WriteAllText(Path.Combine(carpeta, $"GBPColmadoDB_Pruebas_{inicio.AddDays(i):yyyy-MM-dd_HHmmss}.bak"), "x");
                File.WriteAllText(Path.Combine(carpeta, "GBPColmadoDB_copia manual.bak"), "x");
                File.WriteAllText(Path.Combine(carpeta, "notas.txt"), "x");

                RespaldoService.BorrarAntiguos(carpeta, "GBPColmadoDB");

                var quedan = RespaldoService.Respaldos(carpeta, "GBPColmadoDB").ToList();
                Assert.Equal(RespaldoService.RespaldosAConservar, quedan.Count);
                Assert.Equal($"GBPColmadoDB_{inicio.AddDays(RespaldoService.RespaldosAConservar + 4):yyyy-MM-dd_HHmmss}.bak", quedan[0].Name);
                Assert.DoesNotContain(quedan, f => f.Name.StartsWith($"GBPColmadoDB_{inicio:yyyy-MM-dd}"));
                Assert.True(File.Exists(Path.Combine(carpeta, "OtraBase_2020-01-01_000000.bak")));
                Assert.True(File.Exists(Path.Combine(carpeta, "notas.txt")));
                Assert.Equal(3, Directory.GetFiles(carpeta, "GBPColmadoDB_Pruebas_*.bak").Length);
                Assert.True(File.Exists(Path.Combine(carpeta, "GBPColmadoDB_copia manual.bak")));
            }
            finally
            {
                Directory.Delete(carpeta, true);
            }
        }

        [Fact]
        public void Respaldos_CarpetaQueNoExiste_NoFalla()
        {
            Assert.Empty(RespaldoService.Respaldos(@"Z:\no\existe\" + Guid.NewGuid(), "GBPColmadoDB"));
        }

        [Fact]
        public async Task CambiarCarpeta_GuardaSoloEsaColumna_YLaPredeterminadaComoNull()
        {
            var db = TestDbContextFactory.NewDataBaseName();
            await using (var c = TestDbContextFactory.CreateContext(db))
            {
                c.ConfiguracionesNegocios.Add(new ConfiguracionesNegocio { Id = 1, NombreComercial = "Colmado", Telefono = "809" });
                await c.SaveChangesAsync();
            }

            await using (var c = TestDbContextFactory.CreateContext(db))
            {
                var svc = new RespaldoService(c);
                Assert.Equal(RespaldoService.CarpetaPredeterminada, await svc.ObtenerCarpetaAsync());
                await svc.CambiarCarpetaAsync(@"E:\Respaldos");
                Assert.Equal(@"E:\Respaldos", await svc.ObtenerCarpetaAsync());
                await svc.CambiarCarpetaAsync(RespaldoService.CarpetaPredeterminada);
            }

            await using var verify = TestDbContextFactory.CreateContext(db);
            var config = verify.ConfiguracionesNegocios.Single();
            Assert.Null(config.CarpetaRespaldos);
            Assert.Equal("809", config.Telefono);
        }
    }
}
