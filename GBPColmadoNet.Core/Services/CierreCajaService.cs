using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Aplicada1.Core;
using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Core.Services
{
    /// <summary>Valores de CierresCaja.Estado. Deben coincidir con el valor por defecto de la BD.</summary>
    public static class EstadosCaja
    {
        public const string Abierta = "Abierta";
        public const string Cerrada = "Cerrada";
    }

    public class CierreCajaService(ColmadoContext context
    ) : IService<CierresCaja, int>
    {
        public async Task<bool> Guardar(CierresCaja entidad)
        {
            if (!await Existe(entidad.CierreId))
                return await Insertar(entidad);
            else
                return await Modificar(entidad);
        }

        private async Task<bool> Insertar(CierresCaja entidad)
        {
            context.CierresCajas.Add(entidad);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Existe(int id)
        {
            return await context.CierresCajas.AnyAsync(a => a.CierreId == id);
        }

        public async Task<bool> Modificar(Data.Models.CierresCaja entidad)
        {
            context.CierresCajas.Update(entidad);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<CierresCaja?> Buscar(int id)
        {
            return await context.CierresCajas
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CierreId == id);
        }

        public async Task<bool> Eliminar(int id)
        {
            var cierreCaja = await context
                .CierresCajas
                .FindAsync(id);

            if (cierreCaja == null)
                return false;

            context.CierresCajas.Remove(cierreCaja);
            var cantidad = await context.SaveChangesAsync();

            return cantidad > 0;
        }

        public async Task<List<CierresCaja>> GetList(Expression<Func<CierresCaja, bool>> criterio)
        {
            return await context.CierresCajas
                .AsNoTracking()
                .Where(criterio)
                .ToListAsync();
        }

        public async Task<CierresCaja?> ObtenerCajaAbiertaAsync(int usuarioId)
        {
            return await context.CierresCajas
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.Estado == EstadosCaja.Abierta);
        }

        /// <summary>Admin y Cajero trabajan con caja: necesitan abrirla para vender y cuadrarla para salir.</summary>
        public static bool UsaCaja(string? rol) => rol is "Admin" or "Cajero";

        /// <summary>
        /// True si el usuario puede cerrar sesión o el sistema: no usa caja o no tiene una caja abierta.
        /// </summary>
        public async Task<bool> PuedeSalirAsync(Usuario? usuario)
        {
            if (usuario == null || !UsaCaja(usuario.Rol)) return true;
            return await ObtenerCajaAbiertaAsync(usuario.UsuarioId) == null;
        }

        /// <summary>
        /// True si al entrar hay que mostrar la apertura de caja: usa caja y no tiene una abierta.
        /// </summary>
        public async Task<bool> NecesitaAbrirCajaAsync(Usuario? usuario)
        {
            if (usuario == null || !UsaCaja(usuario.Rol)) return false;
            return await ObtenerCajaAbiertaAsync(usuario.UsuarioId) == null;
        }

        public async Task<bool> CerrarCajaAsync(CierresCaja cierre)
        {
            cierre.Estado = EstadosCaja.Cerrada;
            cierre.FechaCierre = DateTime.Now;
            context.CierresCajas.Update(cierre);
            return await context.SaveChangesAsync() > 0;
        }
    }
}
