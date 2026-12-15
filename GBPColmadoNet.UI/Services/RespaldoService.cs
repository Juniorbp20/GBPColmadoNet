using System.Security.AccessControl;
using System.Security.Principal;
using GBPColmadoNet.Data.Context;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.UI.Services
{
    public sealed record ResultadoRespaldo(bool Exito, string? Archivo, string? Error)
    {
        public static ResultadoRespaldo Ok(string archivo) => new(true, archivo, null);
        public static ResultadoRespaldo Fallo(string error) => new(false, null, error);
    }

    /// <summary>
    /// Copias de seguridad de la base de datos (.bak de SQL Server).
    /// El archivo lo escribe el servicio de SQL Server, no la app: por eso la carpeta se crea y se le da
    /// permiso a la cuenta del servicio. Así el respaldo queda donde el usuario lo puede ver y copiar
    /// (la carpeta interna de SQL Server no la puede abrir un usuario normal).
    /// </summary>
    public class RespaldoService(ColmadoContext context)
    {
        public const string CarpetaPredeterminada = @"C:\GBPColmado\Respaldos";

        /// <summary>Respaldos que se conservan; los más viejos se borran.</summary>
        public const int RespaldosAConservar = 30;

        public async Task<string> ObtenerCarpetaAsync()
        {
            string? carpeta = await context.ConfiguracionesNegocios.AsNoTracking()
                .Select(c => c.CarpetaRespaldos).FirstOrDefaultAsync();
            return string.IsNullOrWhiteSpace(carpeta) ? CarpetaPredeterminada : carpeta;
        }

        /// <summary>Guarda la carpeta (solo esa columna, para no pisar el resto de la configuración).</summary>
        public async Task CambiarCarpetaAsync(string? carpeta)
        {
            carpeta = string.IsNullOrWhiteSpace(carpeta) || carpeta == CarpetaPredeterminada ? null : carpeta.Trim();
            var config = await context.ConfiguracionesNegocios.FirstOrDefaultAsync()
                ?? throw new InvalidOperationException("Guarde primero los datos del negocio en Configuración.");
            config.CarpetaRespaldos = carpeta;
            await context.SaveChangesAsync();
        }

        /// <summary>El respaldo más reciente de la carpeta (null si no hay o no se puede leer).</summary>
        public async Task<FileInfo?> UltimoRespaldoAsync()
        {
            string carpeta = await ObtenerCarpetaAsync();
            string bd = NombreBaseDatos();
            return Respaldos(carpeta, bd).FirstOrDefault();
        }

        private string NombreBaseDatos() =>
            context.Database.IsRelational() ? context.Database.GetDbConnection().Database : "GBPColmadoDB";

        /// <param name="carpetaDestino">Carpeta donde guardar; null usa la de la configuración.</param>
        public async Task<ResultadoRespaldo> RespaldarAsync(string? carpetaDestino = null)
        {
            if (!context.Database.IsRelational())
                return ResultadoRespaldo.Fallo("Esta base de datos no admite respaldos.");

            string carpeta = carpetaDestino ?? await ObtenerCarpetaAsync();
            string bd = NombreBaseDatos();

            var servidor = await context.Database
                .SqlQueryRaw<InfoServidor>("SELECT CAST(SERVERPROPERTY('MachineName') AS nvarchar(128)) AS Maquina, " +
                                           "CAST(SERVERPROPERTY('InstanceName') AS nvarchar(128)) AS Instancia")
                .SingleAsync();
            if (!string.Equals(servidor.Maquina, Environment.MachineName, StringComparison.OrdinalIgnoreCase))
                return ResultadoRespaldo.Fallo($"La base de datos está en otro equipo ({servidor.Maquina}). " +
                                               "Haga el respaldo desde ese equipo.");

            try
            {
                PrepararCarpeta(carpeta, CuentaServicio(servidor.Instancia));
            }
            catch (Exception ex)
            {
                return ResultadoRespaldo.Fallo($"No se pudo crear la carpeta \"{carpeta}\": {ex.Message}");
            }

            string archivo = Path.Combine(carpeta, $"{bd}_{DateTime.Now:yyyy-MM-dd_HHmmss}.bak");
            var tiempoAnterior = context.Database.GetCommandTimeout();
            context.Database.SetCommandTimeout(TimeSpan.FromMinutes(10));
            try
            {
                // COPY_ONLY: no altera la cadena de respaldos que el servidor pudiera tener.
                // Nombre de la base y ruta van como parámetros (BACKUP los acepta como variables).
                await context.Database.ExecuteSqlRawAsync(
                    "BACKUP DATABASE @p0 TO DISK = @p1 WITH COPY_ONLY, INIT, CHECKSUM", bd, archivo);
            }
            catch (SqlException ex) when (ex.Number is 3201 or 3013 && ex.Message.Contains("5("))
            {
                return ResultadoRespaldo.Fallo($"SQL Server no tiene permiso para escribir en \"{carpeta}\". " +
                    $"Elija otra carpeta o dele permiso de escritura a la cuenta \"{CuentaServicio(servidor.Instancia)}\".");
            }
            catch (SqlException ex)
            {
                return ResultadoRespaldo.Fallo(ex.Message);
            }
            finally
            {
                context.Database.SetCommandTimeout(tiempoAnterior);
            }

            BorrarAntiguos(carpeta, bd);
            CopiarLogo(GBPColmadoNet.UI.Forms.Controles.LogoNegocio.Ruta, carpeta);
            return ResultadoRespaldo.Ok(archivo);
        }

        private sealed class InfoServidor
        {
            public string? Maquina { get; set; }
            public string? Instancia { get; set; }
        }

        /// <summary>Cuenta virtual con la que corre el servicio de SQL Server en su configuración normal.</summary>
        public static string CuentaServicio(string? instancia) =>
            string.IsNullOrEmpty(instancia) ? @"NT SERVICE\MSSQLSERVER" : $@"NT SERVICE\MSSQL${instancia}";

        private static void PrepararCarpeta(string carpeta, string cuentaServicio)
        {
            var dir = Directory.CreateDirectory(carpeta);
            try
            {
                var acl = dir.GetAccessControl();
                acl.AddAccessRule(new FileSystemAccessRule(new NTAccount(cuentaServicio), FileSystemRights.Modify,
                    InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
                dir.SetAccessControl(acl);
            }
            catch (Exception ex) when (ex is IdentityNotMappedException or UnauthorizedAccessException or InvalidOperationException
                                          or PrivilegeNotHeldException or PlatformNotSupportedException)
            {
                // Cuenta distinta (LocalDB, servicio con otra cuenta) o carpeta de otro usuario:
                // se intenta igual; si SQL Server no puede escribir, el BACKUP lo dirá.
            }
        }

        public static IEnumerable<FileInfo> Respaldos(string carpeta, string bd)
        {
            try
            {
                // Solo los de esta base con el nombre exacto que pone la app ("GBPColmadoDB_2026-12-15_161208.bak"):
                // "{bd}_*.bak" también tomaría los de otra base llamada, por ejemplo, "GBPColmadoDB_Pruebas".
                var nombre = new System.Text.RegularExpressions.Regex(
                    "^" + System.Text.RegularExpressions.Regex.Escape(bd) + @"_\d{4}-\d{2}-\d{2}_\d{6}\.bak$",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                var dir = new DirectoryInfo(carpeta);
                return dir.Exists
                    ? dir.GetFiles($"{bd}_*.bak").Where(f => nombre.IsMatch(f.Name)).OrderByDescending(f => f.Name).ToList()
                    : [];
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return [];
            }
        }

        /// <summary>
        /// El logo no está en la base de datos: se copia junto a los respaldos (siempre el más reciente)
        /// para no perderlo si se reinstala el equipo. Sin errores: el respaldo de la base ya está hecho.
        /// </summary>
        public static void CopiarLogo(string logo, string carpeta)
        {
            if (!File.Exists(logo)) return;
            try { File.Copy(logo, Path.Combine(carpeta, Path.GetFileName(logo)), true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }

        public static void BorrarAntiguos(string carpeta, string bd)
        {
            foreach (var viejo in Respaldos(carpeta, bd).Skip(RespaldosAConservar))
            {
                try { viejo.Delete(); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
        }
    }
}
