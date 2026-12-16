using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using GBPColmadoNet.Core.Services;
using GBPColmadoNet.Data.Models;
using Microsoft.IdentityModel.Tokens;

namespace GBPColmadoNet.Api.Seguridad
{
    /// <summary>Crea los tokens de sesión (JWT) que la app manda en cada petición.</summary>
    public sealed class Tokens
    {
        public const string Emisor = "GBPColmadoNet";
        public SymmetricSecurityKey Clave { get; }
        public TimeSpan Duracion { get; }

        public Tokens(IConfiguration config, ILogger<Tokens> log)
        {
            string? clave = config["Jwt:Clave"];
            if (string.IsNullOrWhiteSpace(clave))
            {
                // Sin clave configurada se inventa una al arrancar: funciona, pero las sesiones
                // se pierden cada vez que el servidor se reinicia.
                clave = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
                log.LogWarning("Jwt:Clave no está configurada: se usa una clave temporal y las sesiones se cerrarán al reiniciar el servidor.");
            }
            else if (Encoding.UTF8.GetByteCount(clave) < 32)
            {
                throw new InvalidOperationException("Jwt:Clave debe tener al menos 32 caracteres.");
            }
            Clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave));
            Duracion = TimeSpan.FromHours(config.GetValue("Jwt:HorasDeSesion", 12));
        }

        public (string Token, DateTime Expira) Crear(Usuario usuario)
        {
            var expira = DateTime.UtcNow.Add(Duracion);
            var token = new JwtSecurityToken(
                issuer: Emisor,
                audience: Emisor,
                claims:
                [
                    new Claim(JwtRegisteredClaimNames.Sub, usuario.UsuarioId.ToString()),
                    new Claim(ClaimTypes.Name, usuario.Username),
                    new Claim(ClaimTypes.Role, usuario.Rol ?? ""),
                ],
                expires: expira,
                signingCredentials: new SigningCredentials(Clave, SecurityAlgorithms.HmacSha256));
            return (new JwtSecurityTokenHandler().WriteToken(token), expira);
        }

        public TokenValidationParameters Validacion() => new()
        {
            ValidIssuer = Emisor,
            ValidAudience = Emisor,
            IssuerSigningKey = Clave,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role,
        };
    }

    /// <summary>El usuario de la petición, sacado del token: es quien queda en el kardex y la bitácora.</summary>
    public sealed class UsuarioDelToken(IHttpContextAccessor http) : IUsuarioActual
    {
        public int? UsuarioId =>
            int.TryParse(http.HttpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                         ?? http.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    }
}
