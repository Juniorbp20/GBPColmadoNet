using Aplicada1.Core;
using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GBPColmadoNet.Core.Services
{
    public class UsuarioServices(ColmadoContext context
    ) : IService<Usuario, int>
    {
        public async Task<bool> Guardar(Usuario entidad)
        {
            if (!await Existe(entidad.UsuarioId))
                return await Insertar(entidad);
            else
                return await Modificar(entidad);
        }

        private async Task<bool> Insertar(Usuario entidad)
        {
            context.Usuarios.Add(entidad);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Existe(int id)
        {
            return await context.Usuarios.AnyAsync(a => a.UsuarioId == id);
        }

        public async Task<bool> Modificar(Data.Models.Usuario entidad)
        {
            context.Usuarios.Update(entidad);
            return await context.SaveChangesAsync() > 0;
        }
        
        public async Task<Usuario?> Buscar(int id)
        {
            return await context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.UsuarioId == id);
        }

        public async Task<bool> Eliminar(int id)
        {
            var usuario = await context
                .Usuarios
                .FindAsync(id);

            if (usuario == null)
                return false;

            context.Usuarios.Remove(usuario);
            var cantidad = await context.SaveChangesAsync();

            return cantidad > 0;
        }

        public async Task<List<Usuario>> GetList(Expression<Func<Usuario, bool>> criterio)
        {
            return await context.Usuarios
                .AsNoTracking()
                .Where(criterio)
                .ToListAsync();
        }

        public async Task<Usuario?> AutenticarAsync(string username, string password)
        {
            var usuario = await context.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username && u.Activo != false);

            if (usuario == null)
                return null;

            // Solo se aceptan contraseñas guardadas con BCrypt. Las que estaban en texto
            // plano se convierten al iniciar la aplicación (MigrarContrasenasEnTextoPlanoAsync).
            if (string.IsNullOrEmpty(password) || !EsHashBCrypt(usuario.PasswordHash))
                return null;

            try
            {
                return BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash) ? usuario : null;
            }
            catch (BCrypt.Net.SaltParseException)
            {
                return null;
            }
        }

        /// <summary>
        /// Convierte a hash BCrypt las contraseñas que aún estén guardadas en texto plano.
        /// Las vacías se dejan como están: no son un hash válido, así que nunca permiten entrar.
        /// Devuelve cuántos usuarios se actualizaron.
        /// </summary>
        public async Task<int> MigrarContrasenasEnTextoPlanoAsync()
        {
            var usuarios = await context.Usuarios.ToListAsync();
            var pendientes = usuarios
                .Where(u => !string.IsNullOrEmpty(u.PasswordHash) && !EsHashBCrypt(u.PasswordHash))
                .ToList();

            try
            {
                foreach (var usuario in pendientes)
                    usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(usuario.PasswordHash);

                if (pendientes.Count > 0)
                    await context.SaveChangesAsync();
            }
            finally
            {
                context.ChangeTracker.Clear();
            }

            return pendientes.Count;
        }

        public static bool EsHashBCrypt(string? valor) =>
            valor is { Length: 60 } &&
            (valor.StartsWith("$2a$", StringComparison.Ordinal) ||
             valor.StartsWith("$2b$", StringComparison.Ordinal) ||
             valor.StartsWith("$2x$", StringComparison.Ordinal) ||
             valor.StartsWith("$2y$", StringComparison.Ordinal));
    }
}
