using GBPColmadoNet.Data.Models;

namespace GBPColmadoNet.Core.Services
{
    public static class SessionManager
    {
        public static Usuario? CurrentUser { get; private set; }

        public static void Login(Usuario usuario)
        {
            CurrentUser = usuario;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }

        public static bool IsAuthenticated => CurrentUser != null;

        public static bool HasAccess(string[] allowedRoles)
        {
            if (CurrentUser == null) return false;
            return allowedRoles.Contains(CurrentUser.Rol);
        }

        public static string? CurrentRole => CurrentUser?.Rol;

        /// <summary>Solo el administrador define la cantidad de mercancía por recibir.</summary>
        public static bool EsAdmin => CurrentUser?.Rol == "Admin";
    }
}
