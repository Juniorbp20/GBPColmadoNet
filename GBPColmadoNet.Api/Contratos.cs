namespace GBPColmadoNet.Api
{
    // Lo que entra y sale de la API, en JSON. Separado de las entidades de la base de datos
    // para no exponer campos internos (contraseñas, costos a quien no le toca, etc.).

    /// <summary>Equipo y Negocio: la app los muestra al buscar servidores en la red.</summary>
    public sealed record EstadoServidor(string Servidor, bool BaseDeDatos, string Version, DateTime Hora, string Equipo, string? Negocio);

    public sealed record SolicitudLogin(string Usuario, string Contrasena);
    public sealed record RespuestaLogin(string Token, DateTime Expira, int UsuarioId, string Usuario, string Rol);

    public sealed record ProductoDto(
        int ProductoId, string? Codigo, string Nombre, string? Categoria, string SeVendePor, int? UnidadesPorPaquete,
        decimal Precio, decimal TasaItbis, decimal PrecioFinal, decimal Stock, bool PorPeso,
        decimal StockMinimo = 0, bool PorPedir = false);

    public sealed record ClienteDto(int ClienteId, string Nombre, string? Telefono, bool Activo = true);

    /// <summary>
    /// Una venta desde la app. Solo se mandan producto y cantidad: el precio y el ITBIS los pone
    /// el servidor con los datos actuales del producto.
    /// </summary>
    public sealed record SolicitudVentaApi(
        IReadOnlyList<LineaVentaApi> Lineas, string? TipoPago = null, int? ClienteId = null,
        decimal Descuento = 0, decimal MontoRecibido = 0,
        string? TipoNcf = null, string? RncCliente = null, string? RazonSocial = null);
    public sealed record LineaVentaApi(int ProductoId, decimal Cantidad);
    public sealed record VentaRegistrada(int VentaId, DateTime Fecha, decimal Total, decimal Itbis, decimal Cambio, string? Ncf = null);

    // Fiao (cuentas por cobrar)
    public sealed record ClienteConDeuda(int ClienteId, string Nombre, string? Telefono, decimal Balance, int Cuentas, DateTime? DesdeFecha);
    public sealed record CuentaPendiente(int CuentaId, int? VentaId, DateTime? Fecha, decimal Deuda, decimal Abonado, decimal Balance);
    public sealed record AbonoHecho(int AbonoId, DateTime Fecha, decimal Monto, int? VentaId);
    public sealed record FiaoCliente(int ClienteId, string Nombre, string? Telefono, decimal Balance,
        IReadOnlyList<CuentaPendiente> Cuentas, IReadOnlyList<AbonoHecho> UltimosAbonos);
    public sealed record SolicitudAbono(int CuentaId, decimal Monto);
    public sealed record AbonoRegistrado(int CuentaId, decimal Monto, decimal BalanceCuenta, decimal BalanceCliente);

    // Historial de ventas
    public sealed record VentaResumen(int VentaId, DateTime? Fecha, string Cliente, string? Cajero, decimal Total, bool Credito, int Articulos, string? Ncf = null);
    public sealed record LineaVendida(string Producto, string SeVendePor, decimal Cantidad, decimal Precio, decimal TasaItbis, decimal Importe,
        int? ProductoId = null, decimal Devuelto = 0);
    public sealed record VentaDetalle(int VentaId, DateTime? Fecha, string Cliente, string? Cajero, bool Credito,
        decimal Subtotal, decimal Descuento, decimal Itbis, decimal Total, IReadOnlyList<LineaVendida> Lineas,
        string? Ncf = null, string? TipoComprobante = null, DateTime? NcfVence = null, string? RncCliente = null, string? RazonSocial = null);

    public sealed record Problema(string Error);

    // ---------- Inventario ----------

    /// <summary>Un cambio de stock (kardex).</summary>
    public sealed record MovimientoDto(DateTime Fecha, string Tipo, decimal Cantidad, decimal StockResultante, string? Usuario, string? Nota, int? VentaId);

    /// <summary>
    /// Ficha de un producto para almacén. Lo esperado por recibir solo lo ve el administrador:
    /// almacén cuenta a ciegas para que el conteo sea real.
    /// </summary>
    public sealed record FichaProducto(ProductoDto Producto, decimal? PrecioCompra, string? Proveedor,
        bool HayPorRecibir, decimal? CantidadPorRecibir, int ConteosRestantes, bool ConteoBloqueado, decimal? UltimoConteoFallido,
        string? PaqueteAbreEn, IReadOnlyList<MovimientoDto> Movimientos);

    public sealed record SolicitudCantidad(decimal Cantidad, string? Motivo = null);
    public sealed record SolicitudPrecio(decimal PrecioVenta, decimal? StockMinimo);

    /// <summary>Las categorías y proveedores que ya existen, para elegir al crear un producto.</summary>
    public sealed record Catalogos(IReadOnlyList<string> Categorias, IReadOnlyList<string> Proveedores, IReadOnlyList<decimal> TasasItbis);

    /// <summary>
    /// Producto nuevo, con las reglas de Crear producto del programa. Categoría y proveedor se eligen
    /// por nombre; si no existen se crean. PorRecibir solo lo toma en cuenta el administrador.
    /// </summary>
    public sealed record SolicitudProducto(string Codigo, string Nombre, string Categoria, string Proveedor, string SeVendePor,
        int? UnidadesPorPaquete, decimal PrecioCompra, decimal PrecioVenta, decimal TasaItbis, decimal? StockMinimo, decimal PorRecibir = 0);

    // ---------- Caja ----------

    public sealed record EstadoCaja(bool Abierta, int? CierreId, DateTime? FechaApertura, decimal MontoInicial,
        decimal VentasEfectivo, decimal VentasCredito, decimal Abonos, decimal Esperado);
    public sealed record SolicitudMonto(decimal Monto);
    public sealed record CajaCerrada(int CierreId, decimal Esperado, decimal Entregado, decimal Diferencia);
    /// <summary>Un cuadre ya cerrado, para verlo o mandarlo por WhatsApp.</summary>
    public sealed record CierreDto(int CierreId, string? Cajero, DateTime Apertura, DateTime? Cierre, decimal MontoInicial,
        decimal VentasEfectivo, decimal VentasCredito, decimal Abonos, decimal Esperado, decimal? Entregado, decimal? Diferencia);

    // ---------- Clientes ----------

    public sealed record SolicitudCliente(string Nombre, string? Telefono, bool Activo = true);

    // ---------- Devoluciones ----------

    /// <summary>Accion: Devolver (vuelve al inventario), Cambio (sale otro igual) o Desechar (no toca el stock).</summary>
    public sealed record SolicitudDevolucion(int VentaId, int ProductoId, decimal Cantidad, string Accion, string Motivo);
    public sealed record DevolucionDto(int DevolucionId, int VentaId, string? Producto, decimal Cantidad, decimal Reembolso,
        string? Motivo, string Estado, DateTime Fecha, string? Usuario);

    // ---------- Comprobantes fiscales (NCF) ----------

    public sealed record TipoComprobanteDto(string Tipo, string Nombre);
    public sealed record ComprobantesInfo(IReadOnlyList<TipoComprobanteDto> Tipos,
        IReadOnlyList<GBPColmadoNet.Core.Services.EstadoSecuencia> Secuencias, IReadOnlyList<string> Avisos);
    public sealed record SolicitudSecuencia(string Tipo, long Desde, long Hasta, DateTime? Vence);
    public sealed record SolicitudActiva(bool Activa);
}
