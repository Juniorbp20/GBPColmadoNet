using GBPColmadoNet.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.UI.Services
{
    /// <param name="Pendientes">Migraciones que faltan por aplicar.</param>
    /// <param name="Existe">Si la base ya tenía migraciones aplicadas (tiene datos que cuidar).</param>
    /// <param name="SinHistorial">
    /// La base tiene tablas pero ninguna migración registrada (se creó a mano o con un script).
    /// Aplicar las migraciones fallaría al intentar crear tablas que ya existen.
    /// </param>
    public sealed record EstadoBaseDatos(IReadOnlyList<string> Pendientes, bool Existe, bool SinHistorial = false)
    {
        public bool AlDia => Pendientes.Count == 0;
    }

    /// <summary>
    /// Prepara la base de datos al abrir el programa: crea la base si no existe y aplica las
    /// migraciones que falten, para no depender de correr "dotnet ef database update" a mano.
    /// </summary>
    public class BaseDatosService(ColmadoContext context)
    {
        public async Task<EstadoBaseDatos> RevisarAsync()
        {
            if (!context.Database.IsRelational())
                return new EstadoBaseDatos([], true);

            var aplicadas = (await context.Database.GetAppliedMigrationsAsync()).ToList();
            var pendientes = (await context.Database.GetPendingMigrationsAsync()).ToList();
            bool sinHistorial = aplicadas.Count == 0 && pendientes.Count > 0 && await TieneTablasAsync();
            return new EstadoBaseDatos(pendientes, aplicadas.Count > 0, sinHistorial);
        }

        /// <summary>True si la base existe y tiene tablas propias (sin contar el historial de migraciones).</summary>
        private async Task<bool> TieneTablasAsync()
        {
            if (!await context.Database.CanConnectAsync()) return false;
            var tablas = await context.Database
                .SqlQueryRaw<int>(
                    "SELECT COUNT(*) AS [Value] FROM INFORMATION_SCHEMA.TABLES " +
                    "WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_NAME <> '__EFMigrationsHistory'")
                .SingleAsync();
            return tablas > 0;
        }

        /// <summary>
        /// Respaldo antes de actualizar una base con datos. La carpeta se lee de la configuración;
        /// si la columna todavía no existe (llega en una migración pendiente) se usa la predeterminada.
        /// </summary>
        public async Task<ResultadoRespaldo> RespaldarAntesDeActualizarAsync()
        {
            var respaldos = new RespaldoService(context);
            string carpeta;
            try { carpeta = await respaldos.ObtenerCarpetaAsync(); }
            catch { carpeta = RespaldoService.CarpetaPredeterminada; }
            return await respaldos.RespaldarAsync(carpeta);
        }

        public async Task ActualizarAsync()
        {
            if (!context.Database.IsRelational()) return;
            await context.Database.MigrateAsync();
        }
    }
}
