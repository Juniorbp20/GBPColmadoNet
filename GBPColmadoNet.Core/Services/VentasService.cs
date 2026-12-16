using Aplicada1.Core;
using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GBPColmadoNet.Core.Services
{
    public class VentasService(ColmadoContext context
    ) : IService<Venta, int>
    {
        public async Task<bool> Guardar(Venta entidad)
        {
            if (!await Existe(entidad.VentaId))
                return await Insertar(entidad);
            else
                return await Modificar(entidad);
        }

        private async Task<bool> Insertar(Venta entidad)
        {
            context.Ventas.Add(entidad);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Existe(int id)
        {
            return await context.Ventas.AnyAsync(a => a.VentaId == id);
        }

        public async Task<bool> Modificar(Data.Models.Venta entiad)
        {
            context.Ventas.Update(entiad);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<Venta?> Buscar(int id)
        {
            return await context.Ventas
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.VentaId == id);
        }

        public async Task<bool> Eliminar(int id)
        {
            var venta = await context
                .Ventas
                .FindAsync(id);

            if (venta == null)
                return false;

            context.Ventas.Remove(venta);
            var cantidad = await context.SaveChangesAsync();

            return cantidad > 0;
        }

        public async Task<List<Venta>> GetList(Expression<Func<Venta, bool>> criterio)
        {
            return await context.Ventas
                .AsNoTracking()
                .Where(criterio)
                .ToListAsync();
        }

        /// <summary>
        /// Valida y registra una venta completa: descuenta inventario, crea la venta
        /// y, si es a crédito, su cuenta por cobrar. Todo se guarda en un único
        /// SaveChanges, por lo que se aplica todo o nada.
        /// </summary>
        public async Task<ResultadoVenta> ProcesarVentaAsync(SolicitudVenta solicitud)
        {
            if (solicitud.Lineas.Count == 0)
                return ResultadoVenta.Fallo("La venta no tiene productos.");

            if (solicitud.Lineas.Any(l => l.Cantidad <= 0))
                return ResultadoVenta.Fallo("Todas las cantidades deben ser mayores que cero.");

            if (solicitud.Lineas.Any(l => l.PrecioUnitario < 0 || l.TasaItbis < 0))
                return ResultadoVenta.Fallo("Hay productos con precio o ITBIS inválido.");

            if (solicitud.Descuento < 0)
                return ResultadoVenta.Fallo("El descuento no puede ser negativo.");

            if (solicitud.MontoRecibido < 0)
                return ResultadoVenta.Fallo("El monto recibido no puede ser negativo.");

            string? rncCliente = null;
            if (solicitud.TipoNcf != null)
            {
                if (!TiposNcf.Todos.Contains(solicitud.TipoNcf))
                    return ResultadoVenta.Fallo($"Tipo de comprobante no válido: {solicitud.TipoNcf}.");
                if (solicitud.TipoNcf == TiposNcf.CreditoFiscal)
                {
                    rncCliente = TiposNcf.RncValido(solicitud.RncCliente);
                    if (rncCliente == null)
                        return ResultadoVenta.Fallo("Para crédito fiscal escriba el RNC (9 dígitos) o la cédula (11 dígitos) del comprador.");
                    if (string.IsNullOrWhiteSpace(solicitud.RazonSocial))
                        return ResultadoVenta.Fallo("Para crédito fiscal escriba el nombre o razón social del comprador.");
                }
            }

            bool esCredito = solicitud.TipoPago == TiposPago.Credito;
            if (!esCredito && solicitud.TipoPago != TiposPago.Efectivo)
                return ResultadoVenta.Fallo($"Tipo de pago no válido: {solicitud.TipoPago}.");

            decimal subtotalExacto = solicitud.Lineas.Sum(l => l.Subtotal);
            decimal itbisExacto = solicitud.Lineas.Sum(l => l.Itbis);

            // Redondear a centavos igual que el total que ve el cajero en pantalla (N2).
            decimal subtotal = Redondear(subtotalExacto);
            decimal itbis = Redondear(itbisExacto);
            decimal totalBruto = Redondear(subtotalExacto + itbisExacto);

            if (solicitud.Descuento > totalBruto)
                return ResultadoVenta.Fallo("El descuento no puede ser mayor que el total de la venta.");

            decimal totalPagar = totalBruto - solicitud.Descuento;

            if (esCredito)
            {
                if (solicitud.ClienteId is not int clienteId)
                    return ResultadoVenta.Fallo("Debe seleccionar un cliente para vender a crédito.");

                var cliente = await context.Clientes.AsNoTracking()
                    .FirstOrDefaultAsync(c => c.ClienteId == clienteId);
                if (cliente == null || cliente.Activo == false)
                    return ResultadoVenta.Fallo("El cliente seleccionado no existe o está inactivo.");

                if (solicitud.MontoRecibido >= totalPagar)
                    return ResultadoVenta.Fallo("El monto recibido cubre el total; registre la venta en efectivo.");
            }
            else if (solicitud.MontoRecibido < totalPagar)
            {
                return ResultadoVenta.Fallo("Pago insuficiente. El dinero recibido no cubre el total de la venta en efectivo.");
            }

            // Validar y descontar inventario sobre entidades rastreadas.
            var cantidadesPorProducto = solicitud.Lineas
                .GroupBy(l => l.ProductoId)
                .ToDictionary(g => g.Key, g => g.Sum(l => l.Cantidad));

            // Partir de un contexto limpio para leer el stock actual de la BD
            // y no arrastrar entidades de operaciones anteriores.
            context.ChangeTracker.Clear();

            var ids = cantidadesPorProducto.Keys.ToList();
            var productos = await context.Productos
                .Where(p => ids.Contains(p.ProductoId))
                .ToDictionaryAsync(p => p.ProductoId);

            foreach (var (productoId, cantidad) in cantidadesPorProducto)
            {
                if (!productos.TryGetValue(productoId, out var producto) || producto.Activo == false)
                    return ResultadoVenta.Fallo($"El producto con ID {productoId} no existe o está inactivo.");

                if (!UnidadVenta.CantidadValida(producto.UnidadVenta, cantidad))
                    return ResultadoVenta.Fallo(
                        $"\"{producto.Nombre}\" se vende por {producto.UnidadVenta.ToLower()}: la cantidad debe ser entera.");

                decimal disponible = producto.Stock ?? 0;
                if (disponible < cantidad)
                    return ResultadoVenta.Fallo(
                        $"Stock insuficiente para \"{producto.Nombre}\". Disponible: {disponible:N2}, solicitado: {cantidad:N2}.");
            }

            var ahora = DateTime.Now;
            var venta = new Venta
            {
                Fecha = ahora,
                UsuarioId = solicitud.UsuarioId,
                ClienteId = solicitud.ClienteId,
                TotalNeto = subtotal - solicitud.Descuento,
                TotalItbis = itbis
            };

            foreach (var linea in solicitud.Lineas)
            {
                venta.VentasDetalles.Add(new VentasDetalle
                {
                    ProductoId = linea.ProductoId,
                    Cantidad = linea.Cantidad,
                    PrecioUnitario = linea.PrecioUnitario,
                    TasaItbis = linea.TasaItbis
                });
            }

            // Descontar el stock dejando cada movimiento en el historial, ligado a esta venta.
            foreach (var (productoId, cantidad) in cantidadesPorProducto)
                Kardex.Mover(context, productos[productoId], -cantidad, TiposMovimiento.Venta, solicitud.UsuarioId, venta);

            if (solicitud.TipoNcf is string tipoNcf)
            {
                var secuencia = await NcfService.ParaUsarAsync(context, tipoNcf, ahora);
                if (secuencia == null)
                {
                    context.ChangeTracker.Clear(); // el stock ya descontado en memoria no se guarda
                    return ResultadoVenta.Fallo($"No hay comprobantes {tipoNcf} disponibles (secuencia agotada, vencida o sin registrar). " +
                                                "Regístrela en Configuración → Comprobantes fiscales.");
                }
                venta.Ncf = TiposNcf.Formatear(tipoNcf, secuencia.Siguiente);
                venta.NcfVence = secuencia.Vence;
                secuencia.Siguiente++;
                if (tipoNcf == TiposNcf.CreditoFiscal)
                {
                    venta.RncCliente = rncCliente;
                    venta.RazonSocial = solicitud.RazonSocial!.Trim();
                }
            }

            decimal cambio = 0;
            if (esCredito)
            {
                decimal deuda = totalPagar - solicitud.MontoRecibido;
                venta.CuentasPorCobrars.Add(new CuentasPorCobrar
                {
                    ClienteId = solicitud.ClienteId!.Value,
                    MontoDeuda = deuda,
                    BalancePendiente = deuda,
                    MontoAbonado = 0,
                    FechaRegistro = ahora,
                    Estado = "Pendiente"
                });
            }
            else
            {
                cambio = solicitud.MontoRecibido - totalPagar;
            }

            try
            {
                context.Ventas.Add(venta);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Otra caja tomó el mismo número de comprobante en ese instante: no se guardó nada.
                return ResultadoVenta.Fallo("Otra caja usó el mismo comprobante al mismo tiempo. Presione cobrar de nuevo.");
            }
            finally
            {
                // El contexto vive lo mismo que el formulario: no dejar entidades
                // rastreadas (con stock viejo o cambios fallidos) para la próxima venta.
                context.ChangeTracker.Clear();
            }

            return ResultadoVenta.Ok(venta, totalPagar, cambio);
        }

        private static decimal Redondear(decimal valor) =>
            Math.Round(valor, 2, MidpointRounding.AwayFromZero);

        public async Task<List<Venta>> GetListWithDetails(Expression<Func<Venta, bool>> criterio)
        {
            return await context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .Include(v => v.CuentasPorCobrars)
                .Include(v => v.VentasDetalles)
                    .ThenInclude(vd => vd.Producto)
                .AsNoTracking()
                .Where(criterio)
                .ToListAsync();
        }
    }
}
