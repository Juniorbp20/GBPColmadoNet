using GBPColmadoNet.Api.Seguridad;
using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Api.Endpoints
{
    /// <summary>Clientes: los ven y registran los tres roles, como en el programa.</summary>
    public static class ClientesEndpoints
    {
        public static void MapClientes(this IEndpointRouteBuilder app)
        {
            var g = app.MapGroup("/api/clientes").RequireAuthorization();

            // GET /api/clientes?buscar=maria&todos=true : sin "todos", solo los activos (para fiar).
            g.MapGet("", async (string? buscar, bool? todos, ColmadoContext db) =>
            {
                var q = db.Clientes.AsNoTracking();
                if (todos != true) q = q.Where(c => c.Activo != false);
                if (!string.IsNullOrWhiteSpace(buscar))
                {
                    string t = buscar.Trim();
                    q = q.Where(c => c.Nombre.Contains(t) || (c.Telefono != null && c.Telefono.Contains(t)));
                }
                return await q.OrderBy(c => c.Nombre).Take(todos == true ? 200 : 50)
                    .Select(c => new ClienteDto(c.ClienteId, c.Nombre, c.Telefono, c.Activo != false)).ToListAsync();
            });

            g.MapPost("", async (SolicitudCliente datos, ColmadoContext db) =>
            {
                if (Error(datos) is string error) return Results.BadRequest(new Problema(error));
                string nombre = datos.Nombre.Trim();
                if (await db.Clientes.AnyAsync(c => c.Nombre == nombre))
                    return Results.BadRequest(new Problema($"Ya existe un cliente llamado \"{nombre}\"."));
                var c = new Cliente { Nombre = nombre, Telefono = Telefono(datos), Activo = true, FechaRegistro = DateTime.Now };
                db.Clientes.Add(c);
                await db.SaveChangesAsync();
                return Results.Created($"/api/clientes/{c.ClienteId}", new ClienteDto(c.ClienteId, c.Nombre, c.Telefono));
            });

            g.MapPut("/{id:int}", async (int id, SolicitudCliente datos, ColmadoContext db) =>
            {
                if (Error(datos) is string error) return Results.BadRequest(new Problema(error));
                var c = await db.Clientes.FirstOrDefaultAsync(x => x.ClienteId == id);
                if (c == null) return Results.NotFound(new Problema("El cliente no existe."));
                string nombre = datos.Nombre.Trim();
                if (await db.Clientes.AnyAsync(x => x.ClienteId != id && x.Nombre == nombre))
                    return Results.BadRequest(new Problema($"Ya existe un cliente llamado \"{nombre}\"."));
                c.Nombre = nombre;
                c.Telefono = Telefono(datos);
                c.Activo = datos.Activo;
                c.FechaModificacion = DateTime.Now;
                await db.SaveChangesAsync();
                return Results.Ok(new ClienteDto(c.ClienteId, c.Nombre, c.Telefono, c.Activo != false));
            });
        }

        private static string? Error(SolicitudCliente d) =>
            string.IsNullOrWhiteSpace(d.Nombre) ? "Escriba el nombre del cliente." :
            d.Nombre.Trim().Length > 100 ? "El nombre es demasiado largo." :
            d.Telefono?.Trim().Length > 20 ? "El teléfono es demasiado largo." : null;

        private static string? Telefono(SolicitudCliente d) => string.IsNullOrWhiteSpace(d.Telefono) ? null : d.Telefono.Trim();
    }
}
