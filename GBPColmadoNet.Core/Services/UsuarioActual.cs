namespace GBPColmadoNet.Core.Services
{
    /// <summary>
    /// Quién está haciendo la operación, para el kardex y la bitácora.
    /// En la aplicación de Windows es el usuario de la sesión (<see cref="SessionManager"/>);
    /// en la API es el usuario del token de cada petición.
    /// </summary>
    public interface IUsuarioActual
    {
        int? UsuarioId { get; }
    }

    /// <summary>El usuario de la sesión de la aplicación de Windows (una sola persona a la vez).</summary>
    public sealed class UsuarioDeSesion : IUsuarioActual
    {
        public static readonly UsuarioDeSesion Instancia = new();
        public int? UsuarioId => SessionManager.CurrentUser?.UsuarioId;
    }
}
