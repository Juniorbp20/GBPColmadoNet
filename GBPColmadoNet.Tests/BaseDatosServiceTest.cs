using GBPColmadoNet.Tests.Infraestructura;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.Tests
{
    public class BaseDatosServiceTest
    {
        [Fact]
        public async Task Revisar_BaseSinMigraciones_QuedaAlDia()
        {
            // InMemory no usa migraciones: no hay nada que aplicar ni respaldar.
            using var contexto = TestDbContextFactory.CreateContext(TestDbContextFactory.NewDataBaseName());
            var servicio = new BaseDatosService(contexto);

            var estado = await servicio.RevisarAsync();
            await servicio.ActualizarAsync();

            Assert.True(estado.AlDia);
            Assert.Empty(estado.Pendientes);
        }

        [Fact]
        public void EstadoBaseDatos_ConPendientes_NoEstaAlDia()
        {
            var estado = new EstadoBaseDatos(["20261215202958_AgregarPaqueteSueltoYStockMinimo"], true);
            Assert.False(estado.AlDia);
            Assert.False(estado.SinHistorial);
        }

        [Fact]
        public async Task Revisar_InMemory_NoMarcaSinHistorial()
        {
            using var contexto = TestDbContextFactory.CreateContext(TestDbContextFactory.NewDataBaseName());
            var estado = await new BaseDatosService(contexto).RevisarAsync();
            Assert.False(estado.SinHistorial);
        }
    }
}
