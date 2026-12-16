using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;

namespace GBPColmadoNet.Core.Services
{
    /// <summary>
    /// Único lugar donde cambia el stock: actualiza el producto y deja el movimiento en el historial.
    /// No guarda: el movimiento se guarda con el mismo SaveChanges que el resto de la operación
    /// (todo o nada).
    /// </summary>
    public static class Kardex
    {
        /// <param name="cantidad">Positiva si entra mercancía, negativa si sale.</param>
        public static MovimientoInventario Mover(ColmadoContext context, Producto producto, decimal cantidad,
            string tipo, int? usuarioId, Venta? venta = null, string? nota = null)
        {
            decimal antes = producto.Stock ?? 0;
            producto.Stock = antes + cantidad;
            producto.FechaModificacion = DateTime.Now;

            var movimiento = new MovimientoInventario
            {
                Producto = producto,
                ProductoId = producto.ProductoId,
                Fecha = DateTime.Now,
                Tipo = tipo,
                Cantidad = cantidad,
                StockAnterior = antes,
                StockResultante = antes + cantidad,
                UsuarioId = usuarioId,
                Venta = venta,
                VentaId = venta?.VentaId > 0 ? venta.VentaId : null,
                Nota = nota is { Length: > 200 } ? nota[..200] : nota,
            };
            context.MovimientosInventario.Add(movimiento);
            return movimiento;
        }
    }
}
