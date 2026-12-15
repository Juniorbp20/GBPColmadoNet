using Aplicada1.Core;
using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GBPColmadoNet.UI.Services
{
    public enum ResultadoEntrada
    {
        Registrada,
        ProductoNoEncontrado,
        SinMercanciaPorRecibir,
        CantidadNoCoincide
    }

    public class ProductoService(ColmadoContext context)
    : IService<Producto, int>
    {
        public async Task<bool> Guardar(Producto entidad)
        {
            if (!await Existe(entidad.ProductoId))
                return await Insertar(entidad);
            else
                return await Modificar(entidad);
        }

        private async Task<bool> Insertar(Producto entidad)
        {
            context.Productos.Add(entidad);
            return await context.SaveChangesAsync() > 0;
        }

        public Task<Producto?> Buscar(int id)
        {
            return context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductoId == id);
        }

        public async Task<bool> Eliminar(int id)
        {
            var producto = await context
                .Productos
                .FindAsync(id);

            if (producto == null)
                return false;

            context.Productos.Remove(producto);
            var cantidad = await context.SaveChangesAsync();

            return cantidad > 0;
        }

        public async Task<List<Producto>> GetList(Expression<Func<Producto, bool>> criterio)
        {
            return await context.Productos
                .AsNoTracking()
                .Where(criterio)
                .ToListAsync();
        }

        public async Task<List<Producto>> GetListWithDetails(Expression<Func<Producto, bool>> criterio)
        {
            return await context.Productos
                .Include(p => p.Proveedor)
                .Include(p => p.Categoria)
                .AsNoTracking()
                .Where(criterio)
                .ToListAsync();
        }

        public async Task<bool> Existe(int id)
        {
            return await context.Productos.AnyAsync(a => a.ProductoId == id);
        }

        /// <summary>
        /// Registra la llegada de mercancía. Solo entra si el producto tiene una cantidad por recibir
        /// y lo contado coincide exactamente con ella; entonces se suma al stock y lo pendiente vuelve a 0.
        /// </summary>
        public async Task<ResultadoEntrada> RegistrarEntradaAsync(int productoId, decimal cantidadContada)
        {
            var producto = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == productoId);
            if (producto == null) return ResultadoEntrada.ProductoNoEncontrado;
            if (producto.CantidadPorRecibir <= 0) return ResultadoEntrada.SinMercanciaPorRecibir;
            if (cantidadContada != producto.CantidadPorRecibir) return ResultadoEntrada.CantidadNoCoincide;

            producto.Stock = (producto.Stock ?? 0) + cantidadContada;
            producto.CantidadPorRecibir = 0;
            producto.FechaPorRecibir = null;
            producto.FechaModificacion = DateTime.Now;
            await context.SaveChangesAsync();
            return ResultadoEntrada.Registrada;
        }

        /// <summary>Define (o cancela con 0) la cantidad que se espera recibir de un producto.</summary>
        public async Task<bool> DefinirPorRecibirAsync(int productoId, decimal cantidad)
        {
            if (cantidad < 0) throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad por recibir no puede ser negativa.");
            var producto = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == productoId);
            if (producto == null) return false;
            if (cantidad > 0 && !UnidadVenta.CantidadValida(producto.UnidadVenta, cantidad))
                throw new ArgumentException($"\"{producto.Nombre}\" se vende por {producto.UnidadVenta.ToLower()}: la cantidad debe ser entera.", nameof(cantidad));

            AsignarPorRecibir(producto, cantidad);
            producto.FechaModificacion = DateTime.Now;
            await context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Guarda los datos del producto sin tocar el stock (el stock solo cambia con entradas, salidas,
        /// ventas y devoluciones). Así un formulario abierto con datos viejos no pisa el stock actual.
        /// </summary>
        /// <param name="cantidadPorRecibir">Nueva cantidad por recibir; null para no cambiarla (usuarios que no son Admin).</param>
        public async Task<bool> ModificarDatosAsync(Producto datos, decimal? cantidadPorRecibir)
        {
            if (cantidadPorRecibir < 0) throw new ArgumentOutOfRangeException(nameof(cantidadPorRecibir), "La cantidad por recibir no puede ser negativa.");
            var producto = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == datos.ProductoId);
            if (producto == null) return false;

            producto.CodigoBarras = datos.CodigoBarras;
            producto.Nombre = datos.Nombre;
            producto.PrecioCompra = datos.PrecioCompra;
            producto.PrecioVenta = datos.PrecioVenta;
            producto.TasaItbis = datos.TasaItbis;
            producto.CategoriaId = datos.CategoriaId;
            producto.ProveedorId = datos.ProveedorId;
            producto.Activo = datos.Activo;
            producto.UnidadVenta = datos.UnidadVenta;
            producto.UnidadesPorPaquete = datos.UnidadVenta == UnidadVenta.Paquete ? datos.UnidadesPorPaquete : null;
            if (cantidadPorRecibir.HasValue) AsignarPorRecibir(producto, cantidadPorRecibir.Value);
            producto.FechaModificacion = DateTime.Now;
            await context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Revisa la unidad de venta de un producto. Devuelve el error para mostrar, o null si está bien.
        /// Un paquete debe decir cuántas unidades trae (2 o más).
        /// </summary>
        public static string? ErrorUnidad(string? unidad, int? unidadesPorPaquete)
        {
            if (unidad == null || !UnidadVenta.Todas.Contains(unidad))
                return "Elija cómo se vende el producto.";
            if (unidad == UnidadVenta.Paquete && (unidadesPorPaquete ?? 0) < 2)
                return "Indique cuántas unidades trae el paquete (2 o más).";
            return null;
        }

        private static void AsignarPorRecibir(Producto producto, decimal cantidad)
        {
            if (cantidad == producto.CantidadPorRecibir) return;
            producto.CantidadPorRecibir = cantidad;
            producto.FechaPorRecibir = cantidad > 0 ? DateTime.Now : null;
        }

        public async Task<bool> Modificar(Data.Models.Producto entidad)
        {
            var tracked = context.Productos.Local.FirstOrDefault(e => e.ProductoId == entidad.ProductoId);
            if (tracked != null)
            {
                context.Entry(tracked).State = EntityState.Detached;
            }

            context.Productos.Update(entidad);
            return await context.SaveChangesAsync() > 0;
        }
    }
}
