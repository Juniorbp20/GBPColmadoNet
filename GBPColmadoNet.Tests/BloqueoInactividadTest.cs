using GBPColmadoNet.Data.Models;
using GBPColmadoNet.UI.Forms;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.Tests
{
    public class BloqueoInactividadTest
    {
        private static readonly DateTime Inicio = new(2026, 12, 15, 10, 0, 0);

        [Theory]
        [InlineData(9, 10, false)]
        [InlineData(10, 10, true)]
        [InlineData(30, 10, true)]
        [InlineData(500, 0, false)] // 0 = no bloquear nunca
        public void Vencido_SegunMinutosSinUso(int minutosPasados, int limite, bool esperado)
        {
            Assert.Equal(esperado, Inactividad.Vencido(Inicio, Inicio.AddMinutes(minutosPasados), limite));
        }

        [Fact]
        public void PuedeDesbloquear_MismoUsuarioOAdmin()
        {
            var cajero = new Usuario { UsuarioId = 1, Rol = "Cajero" };

            Assert.True(BloqueoForm.PuedeDesbloquear(cajero, new Usuario { UsuarioId = 1, Rol = "Cajero" }));
            Assert.True(BloqueoForm.PuedeDesbloquear(cajero, new Usuario { UsuarioId = 7, Rol = "Admin" }));
            Assert.False(BloqueoForm.PuedeDesbloquear(cajero, new Usuario { UsuarioId = 2, Rol = "Cajero" }));
            Assert.False(BloqueoForm.PuedeDesbloquear(cajero, null));
        }
    }
}
