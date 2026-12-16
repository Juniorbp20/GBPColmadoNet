using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Core.Services
{
    /// <summary>Estado de una secuencia para mostrarlo (cuántos quedan, si vence pronto).</summary>
    public sealed record EstadoSecuencia(int SecuenciaNcfId, string Tipo, long Desde, long Hasta, long Siguiente, long Restantes,
        DateTime? Vence, bool Activa, bool Usable, string? Aviso);

    /// <summary>Comprobantes fiscales (NCF): las secuencias que autoriza la DGII y sus avisos.</summary>
    public class NcfService(ColmadoContext context)
    {
        /// <summary>Con menos de esto se avisa que la secuencia se está acabando.</summary>
        public const int PocosRestantes = 50;
        /// <summary>Con menos días que esto se avisa que la secuencia vence.</summary>
        public const int DiasAvisoVence = 30;

        public async Task<List<EstadoSecuencia>> ListarAsync()
        {
            var hoy = DateTime.Today;
            return (await context.SecuenciasNcf.AsNoTracking().OrderBy(s => s.Tipo).ThenByDescending(s => s.SecuenciaNcfId).ToListAsync())
                .Select(s => Estado(s, hoy)).ToList();
        }

        /// <summary>Los tipos que hoy se pueden emitir (hay una secuencia activa, con números y sin vencer).</summary>
        public async Task<List<string>> TiposDisponiblesAsync()
        {
            var hoy = DateTime.Today;
            var lista = await context.SecuenciasNcf.AsNoTracking().Where(s => s.Activa).ToListAsync();
            return lista.Where(s => s.Usable(hoy)).Select(s => s.Tipo).Distinct().OrderBy(t => t).ToList();
        }

        /// <summary>Avisos para el panel: secuencias que se acaban o vencen pronto.</summary>
        public async Task<List<string>> AvisosAsync() =>
            (await ListarAsync()).Where(s => s.Activa && s.Aviso != null).Select(s => $"{s.Tipo}: {s.Aviso}").ToList();

        /// <summary>Registra un rango nuevo. Devuelve el error para mostrar, o null si se guardó.</summary>
        public async Task<string?> AgregarAsync(string tipo, long desde, long hasta, DateTime? vence)
        {
            if (!TiposNcf.Todos.Contains(tipo)) return "Elija el tipo de comprobante (B01 o B02).";
            if (desde < 1 || hasta < desde) return "El rango no es válido: \"desde\" debe ser 1 o más y \"hasta\" no puede ser menor.";
            if (hasta > 99_999_999) return "El número no puede pasar de 8 dígitos (99999999).";
            if (vence.HasValue && vence.Value.Date < DateTime.Today) return "La fecha de vencimiento ya pasó.";
            bool choca = await context.SecuenciasNcf.AnyAsync(s => s.Tipo == tipo && s.Desde <= hasta && desde <= s.Hasta);
            if (choca) return $"Ese rango de {tipo} se cruza con uno ya registrado.";
            if (await context.Ventas.AnyAsync(v => v.Ncf != null && string.Compare(v.Ncf, TiposNcf.Formatear(tipo, desde)) >= 0
                                                 && string.Compare(v.Ncf, TiposNcf.Formatear(tipo, hasta)) <= 0))
                return $"Ya hay ventas con números de ese rango de {tipo}.";

            context.SecuenciasNcf.Add(new SecuenciaNcf
            {
                Tipo = tipo, Desde = desde, Hasta = hasta, Siguiente = desde, Vence = vence?.Date, Activa = true, FechaRegistro = DateTime.Now,
            });
            await context.SaveChangesAsync();
            return null;
        }

        public async Task<bool> CambiarActivaAsync(int id, bool activa)
        {
            var s = await context.SecuenciasNcf.FirstOrDefaultAsync(x => x.SecuenciaNcfId == id);
            if (s == null) return false;
            s.Activa = activa;
            await context.SaveChangesAsync();
            return true;
        }

        public static EstadoSecuencia Estado(SecuenciaNcf s, DateTime hoy)
        {
            string? aviso = null;
            if (s.Restantes == 0) aviso = "agotada. Pida una secuencia nueva a la DGII.";
            else if (s.Vencida(hoy)) aviso = $"venció el {s.Vence:dd/MM/yyyy}.";
            else if (s.Restantes < PocosRestantes) aviso = $"quedan solo {s.Restantes} comprobantes.";
            else if (s.Vence.HasValue && (s.Vence.Value.Date - hoy.Date).TotalDays <= DiasAvisoVence)
                aviso = $"vence el {s.Vence:dd/MM/yyyy}.";
            return new EstadoSecuencia(s.SecuenciaNcfId, s.Tipo, s.Desde, s.Hasta, s.Siguiente, s.Restantes, s.Vence, s.Activa, s.Usable(hoy), aviso);
        }

        /// <summary>
        /// Toma el próximo número del tipo pedido sobre el contexto de la venta (se guarda con ella).
        /// Usa la secuencia activa más vieja que todavía tenga números y no esté vencida.
        /// </summary>
        internal static async Task<SecuenciaNcf?> ParaUsarAsync(ColmadoContext context, string tipo, DateTime hoy)
        {
            var activas = await context.SecuenciasNcf.Where(s => s.Tipo == tipo && s.Activa && s.Siguiente <= s.Hasta)
                .OrderBy(s => s.SecuenciaNcfId).ToListAsync();
            return activas.FirstOrDefault(s => !s.Vencida(hoy));
        }
    }
}
