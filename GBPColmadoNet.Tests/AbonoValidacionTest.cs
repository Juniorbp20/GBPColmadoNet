using GBPColmadoNet.Data.Models;
using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Tests
{
    public class AbonoValidacionTest
    {
        private static async Task<string> SeedAsync(decimal deuda = 500m, decimal abonado = 0m, string estado = "Pendiente")
        {
            var db = TestDbContextFactory.NewDataBaseName();
            await using var c = TestDbContextFactory.CreateContext(db);
            c.Clientes.Add(new Cliente { ClienteId = 1, Nombre = "Cliente", Activo = true });
            c.CuentasPorCobrars.Add(new CuentasPorCobrar
            {
                Id = 1, ClienteId = 1, MontoDeuda = deuda, MontoAbonado = abonado,
                BalancePendiente = deuda - abonado, FechaRegistro = DateTime.Now, Estado = estado
            });
            await c.SaveChangesAsync();
            return db;
        }

        private static async Task<(CuentasPorCobrar cuenta, int abonos)> LeerAsync(string db)
        {
            await using var c = TestDbContextFactory.CreateContext(db);
            return (await c.CuentasPorCobrars.SingleAsync(), await c.Abonos.CountAsync());
        }

        [Fact]
        public async Task AbonoParcial_BajaElBalance()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);

            Assert.Equal(ResultadoAbono.Registrado, await new CuentasPorCobrarService(context).RegistrarAbonoAsync(1, 200m, 1));

            var (cuenta, abonos) = await LeerAsync(db);
            Assert.Equal(300m, cuenta.BalancePendiente);
            Assert.Equal("Pendiente", cuenta.Estado);
            Assert.Equal(1, abonos);
        }

        [Fact]
        public async Task AbonoExacto_SaldaLaCuenta()
        {
            var db = await SeedAsync(abonado: 300m);
            await using var context = TestDbContextFactory.CreateContext(db);

            Assert.Equal(ResultadoAbono.Registrado, await new CuentasPorCobrarService(context).RegistrarAbonoAsync(1, 200m, 1));

            var (cuenta, _) = await LeerAsync(db);
            Assert.Equal(0m, cuenta.BalancePendiente);
            Assert.Equal(500m, cuenta.MontoAbonado);
            Assert.Equal("Pagada", cuenta.Estado);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-50)]
        [InlineData(0.004)] // se redondea a 0.00
        public async Task MontoCeroONegativo_NoRegistraNada(double monto)
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);

            Assert.Equal(ResultadoAbono.MontoInvalido, await new CuentasPorCobrarService(context).RegistrarAbonoAsync(1, (decimal)monto, 1));

            var (cuenta, abonos) = await LeerAsync(db);
            Assert.Equal(500m, cuenta.BalancePendiente);
            Assert.Equal(0, abonos);
        }

        [Fact]
        public async Task AbonoMayorQueLaDeuda_NoRegistraNada()
        {
            var db = await SeedAsync(abonado: 400m);
            await using var context = TestDbContextFactory.CreateContext(db);

            Assert.Equal(ResultadoAbono.MontoMayorQueBalance, await new CuentasPorCobrarService(context).RegistrarAbonoAsync(1, 100.01m, 1));

            var (cuenta, abonos) = await LeerAsync(db);
            Assert.Equal(400m, cuenta.MontoAbonado);
            Assert.Equal(0, abonos);
        }

        [Fact]
        public async Task CuentaPagada_NoAceptaAbonos()
        {
            var db = await SeedAsync(abonado: 500m, estado: "Pagada");
            await using var context = TestDbContextFactory.CreateContext(db);

            Assert.Equal(ResultadoAbono.CuentaCerrada, await new CuentasPorCobrarService(context).RegistrarAbonoAsync(1, 10m, 1));
            Assert.Equal(0, (await LeerAsync(db)).abonos);
        }

        [Fact]
        public async Task CuentaInexistente()
        {
            var db = await SeedAsync();
            await using var context = TestDbContextFactory.CreateContext(db);

            Assert.Equal(ResultadoAbono.CuentaNoEncontrada, await new CuentasPorCobrarService(context).RegistrarAbonoAsync(99, 10m, 1));
        }
    }
}
