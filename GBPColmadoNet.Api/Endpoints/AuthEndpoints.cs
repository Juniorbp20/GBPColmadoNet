using GBPColmadoNet.Api.Seguridad;
using GBPColmadoNet.Core.Services;

namespace GBPColmadoNet.Api.Endpoints
{
    public static class AuthEndpoints
    {
        public const string LimiteLogin = "login";

        public static void MapAuth(this IEndpointRouteBuilder app)
        {
            // POST /api/auth/login: usuario y contraseña del programa → token para las demás rutas.
            app.MapPost("/api/auth/login", async (SolicitudLogin datos, UsuarioServices usuarios, Tokens tokens) =>
            {
                if (string.IsNullOrWhiteSpace(datos.Usuario) || string.IsNullOrEmpty(datos.Contrasena))
                    return Results.BadRequest(new Problema("Escriba el usuario y la contraseña."));

                var usuario = await usuarios.AutenticarAsync(datos.Usuario.Trim(), datos.Contrasena);
                if (usuario == null)
                    return Results.Json(new Problema("Usuario o contraseña incorrectos."), statusCode: StatusCodes.Status401Unauthorized);

                var (token, expira) = tokens.Crear(usuario);
                return Results.Ok(new RespuestaLogin(token, expira, usuario.UsuarioId, usuario.Username, usuario.Rol ?? ""));
            })
            .AllowAnonymous()
            .RequireRateLimiting(LimiteLogin);
        }
    }
}
