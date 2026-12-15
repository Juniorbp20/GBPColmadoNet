using Aplicada1.Core;
using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GBPColmadoNet.UI.Services
{
    public enum ResultadoAbrirPaquete { Abierto, ProductoNoEncontrado, NoEsPaquete, SinProductoSuelto, CantidadInvalida, StockInsuficiente }

    public enum ResultadoSalida { Registrada, ProductoNoEncontrado, CantidadInvalida, StockInsuficiente }

    public enum ResultadoEntrada
    {
        Registrada,
        ProductoNoEncontrado,
        SinMercanciaPorRecibir,
        CantidadNoCoincide,
        /// <summary>Se acabaron los conteos permitidos: el administrador debe desbloquear la entrada.</summary>
        ConteoBloqueado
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

        /// <summary>Conteos que no coinciden antes de bloquear la entrada de un producto.</summary>
        public const int MaxConteosFallidos = 3;

        /// <summary>
        /// Registra la llegada de mercancía. Solo entra si el producto tiene una cantidad por recibir
        /// y lo contado coincide exactamente con ella; entonces se suma al stock y lo pendiente vuelve a 0.
        /// Cada conteo que no coincide se anota; al llegar a <see cref="MaxConteosFallidos"/> la entrada
        /// queda bloqueada hasta que el administrador la desbloquee (así no se puede adivinar el número).
        /// </summary>
        public async Task<ResultadoEntrada> RegistrarEntradaAsync(int productoId, decimal cantidadContada)
        {
            var producto = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == productoId);
            if (producto == null) return ResultadoEntrada.ProductoNoEncontrado;
            if (producto.CantidadPorRecibir <= 0) return ResultadoEntrada.SinMercanciaPorRecibir;
            if (producto.ConteosFallidos >= MaxConteosFallidos) return ResultadoEntrada.ConteoBloqueado;

            if (cantidadContada != producto.CantidadPorRecibir)
            {
                producto.ConteosFallidos++;
                producto.UltimoConteoFallido = cantidadContada;
                if (SessionManager.CurrentUser?.UsuarioId is int usuarioId)
                {
                    context.Bitacoras.Add(new Bitacora
                    {
                        Fecha = DateTime.Now,
                        UsuarioId = usuarioId,
                        Modulo = "Inventario",
                        Accion = "Conteo fallido",
                        Descripcion = $"{producto.Nombre}: contó {cantidadContada:0.###}, se esperaba {producto.CantidadPorRecibir:0.###} " +
                                      $"(intento {producto.ConteosFallidos} de {MaxConteosFallidos}).",
                    });
                }
                await context.SaveChangesAsync();
                return producto.ConteosFallidos >= MaxConteosFallidos ? ResultadoEntrada.ConteoBloqueado : ResultadoEntrada.CantidadNoCoincide;
            }

            Kardex.Mover(context, producto, cantidadContada, TiposMovimiento.Entrada, SessionManager.CurrentUser?.UsuarioId,
                nota: producto.ConteosFallidos > 0 ? $"Tras {producto.ConteosFallidos} conteo(s) fallido(s)" : null);
            producto.CantidadPorRecibir = 0;
            producto.FechaPorRecibir = null;
            producto.ConteosFallidos = 0;
            producto.UltimoConteoFallido = null;
            await context.SaveChangesAsync();
            return ResultadoEntrada.Registrada;
        }

        /// <summary>Conteos que le quedan a almacén antes de que se bloquee la entrada del producto.</summary>
        public async Task<int> ConteosRestantesAsync(int productoId)
        {
            int fallidos = await context.Productos.Where(p => p.ProductoId == productoId).Select(p => p.ConteosFallidos).FirstOrDefaultAsync();
            return Math.Max(0, MaxConteosFallidos - fallidos);
        }

        /// <summary>El administrador permite contar de nuevo (borra los conteos fallidos sin cambiar lo esperado).</summary>
        public async Task<bool> DesbloquearConteoAsync(int productoId)
        {
            var producto = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == productoId);
            if (producto == null) return false;
            producto.ConteosFallidos = 0;
            producto.UltimoConteoFallido = null;
            await context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Saca mercancía del inventario (dañada, vencida, consumo…). Lee el stock real de la base de datos,
        /// no el de la pantalla, y deja el movimiento en el historial con el motivo.
        /// </summary>
        public async Task<ResultadoSalida> RegistrarSalidaAsync(int productoId, decimal cantidad, string? motivo = null)
        {
            var producto = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == productoId);
            if (producto == null) return ResultadoSalida.ProductoNoEncontrado;
            if (!UnidadVenta.CantidadValida(producto.UnidadVenta, cantidad)) return ResultadoSalida.CantidadInvalida;
            if (cantidad > (producto.Stock ?? 0)) return ResultadoSalida.StockInsuficiente;

            Kardex.Mover(context, producto, -cantidad, TiposMovimiento.Salida, SessionManager.CurrentUser?.UsuarioId, nota: motivo);
            await context.SaveChangesAsync();
            return ResultadoSalida.Registrada;
        }

        /// <summary>
        /// Mueve el stock por una devolución: <paramref name="alInventario"/> true devuelve la mercancía
        /// (suma); false la entrega como cambio por un artículo nuevo (resta).
        /// </summary>
        public async Task<bool> MoverPorDevolucionAsync(int productoId, decimal cantidad, bool alInventario, int? ventaId, string? motivo)
        {
            if (cantidad <= 0) throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser mayor que 0.");
            var producto = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == productoId);
            if (producto == null) return false;

            var movimiento = Kardex.Mover(context, producto, alInventario ? cantidad : -cantidad,
                alInventario ? TiposMovimiento.Devolucion : TiposMovimiento.Cambio,
                SessionManager.CurrentUser?.UsuarioId, nota: motivo);
            movimiento.VentaId = ventaId;
            await context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Abre paquetes para vender suelto: resta los paquetes y suma sus unidades al producto suelto
        /// vinculado, en un solo guardado y con los dos movimientos en el historial.
        /// </summary>
        public async Task<ResultadoAbrirPaquete> AbrirPaqueteAsync(int paqueteId, decimal paquetes)
        {
            var paquete = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == paqueteId);
            if (paquete == null) return ResultadoAbrirPaquete.ProductoNoEncontrado;
            if (paquete.UnidadVenta != UnidadVenta.Paquete || (paquete.UnidadesPorPaquete ?? 0) < 1) return ResultadoAbrirPaquete.NoEsPaquete;
            if (paquete.ProductoSueltoId is not int sueltoId) return ResultadoAbrirPaquete.SinProductoSuelto;
            if (!UnidadVenta.CantidadValida(UnidadVenta.Paquete, paquetes)) return ResultadoAbrirPaquete.CantidadInvalida;
            if (paquetes > (paquete.Stock ?? 0)) return ResultadoAbrirPaquete.StockInsuficiente;

            var suelto = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == sueltoId);
            if (suelto == null) return ResultadoAbrirPaquete.SinProductoSuelto;

            decimal unidades = paquetes * paquete.UnidadesPorPaquete!.Value;
            int? usuario = SessionManager.CurrentUser?.UsuarioId;
            Kardex.Mover(context, paquete, -paquetes, TiposMovimiento.PaqueteAbierto, usuario,
                nota: $"Pasa a {suelto.Nombre}: +{unidades:0.##}");
            Kardex.Mover(context, suelto, unidades, TiposMovimiento.PaqueteAbierto, usuario,
                nota: $"De {paquetes:0.##} {paquete.Nombre}");
            await context.SaveChangesAsync();
            return ResultadoAbrirPaquete.Abierto;
        }

        /// <summary>Paquete activo con stock que se abre en este producto suelto (null si no hay).</summary>
        public async Task<Producto?> PaqueteParaAsync(int sueltoId)
        {
            return await context.Productos.AsNoTracking()
                .Where(p => p.ProductoSueltoId == sueltoId && p.Activo != false && p.UnidadVenta == UnidadVenta.Paquete
                            && p.UnidadesPorPaquete > 0 && p.Stock > 0)
                .OrderByDescending(p => p.Stock)
                .FirstOrDefaultAsync();
        }

        /// <summary>Productos activos en su stock mínimo o por debajo: lo que hay que pedir.</summary>
        public async Task<List<Producto>> GetPorPedirAsync()
        {
            return await context.Productos.AsNoTracking()
                .Include(p => p.Proveedor)
                .Where(p => p.Activo != false && (p.Stock ?? 0) <= (p.StockMinimo ?? Producto.StockMinimoPredeterminado))
                .OrderBy(p => p.Proveedor != null ? p.Proveedor.Nombre : "")
                .ThenBy(p => p.Nombre)
                .ToListAsync();
        }

        /// <summary>
        /// Cuánto pedir para llegar al doble del mínimo (al menos 1). Entero si no se vende por peso.
        /// </summary>
        public static decimal CantidadSugerida(Producto p)
        {
            decimal objetivo = Math.Max(2 * p.StockMinimoEfectivo, 1);
            decimal falta = Math.Max(objetivo - Math.Max(p.Stock ?? 0, 0), 1);
            return UnidadVenta.EsPorPeso(p.UnidadVenta) ? Math.Round(falta, 2) : Math.Ceiling(falta);
        }

        /// <summary>Historial de stock, del más reciente al más viejo.</summary>
        public async Task<List<MovimientoInventario>> GetMovimientosAsync(int? productoId, string? texto, DateTime desde, DateTime hasta, int maximo = 2000)
        {
            texto = string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
            return await context.MovimientosInventario
                .AsNoTracking()
                .Include(m => m.Producto)
                .Include(m => m.Usuario)
                .Where(m => (productoId == null || m.ProductoId == productoId) && m.Fecha >= desde && m.Fecha < hasta)
                .Where(m => texto == null || m.Producto.Nombre.Contains(texto) || m.Producto.CodigoBarras == texto)
                .OrderByDescending(m => m.Fecha).ThenByDescending(m => m.MovimientoId)
                .Take(maximo)
                .ToListAsync();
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
            // El administrador confirmó la cantidad (aunque sea la misma): almacén puede contar de nuevo.
            producto.ConteosFallidos = 0;
            producto.UltimoConteoFallido = null;
            producto.FechaModificacion = DateTime.Now;
            await context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Activa o desactiva un producto cambiando solo ese dato. Guardar el producto completo leído en la
        /// lista podía devolver el stock a un valor viejo o borrar los conteos fallidos de una entrada bloqueada.
        /// </summary>
        public async Task<bool> CambiarActivoAsync(int productoId, bool activo)
        {
            var producto = await context.Productos.FirstOrDefaultAsync(p => p.ProductoId == productoId);
            if (producto == null) return false;
            producto.Activo = activo;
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
            producto.ProductoSueltoId = datos.UnidadVenta == UnidadVenta.Paquete && datos.ProductoSueltoId != datos.ProductoId
                ? datos.ProductoSueltoId : null;
            producto.StockMinimo = datos.StockMinimo;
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
            // Una cantidad nueva es otra entrada: los conteos empiezan de cero.
            producto.ConteosFallidos = 0;
            producto.UltimoConteoFallido = null;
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
