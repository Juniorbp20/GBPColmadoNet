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
        decimal Precio, decimal TasaItbis, decimal PrecioFinal, decimal Stock, bool PorPeso);

    public sealed record ClienteDto(int ClienteId, string Nombre, string? Telefono);

    /// <summary>
    /// Una venta desde la app. Solo se mandan producto y cantidad: el precio y el ITBIS los pone
    /// el servidor con los datos actuales del producto.
    /// </summary>
    public sealed record SolicitudVentaApi(
        IReadOnlyList<LineaVentaApi> Lineas, string? TipoPago = null, int? ClienteId = null,
        decimal Descuento = 0, decimal MontoRecibido = 0);
    public sealed record LineaVentaApi(int ProductoId, decimal Cantidad);
    public sealed record VentaRegistrada(int VentaId, DateTime Fecha, decimal Total, decimal Itbis, decimal Cambio);

    public sealed record Problema(string Error);
}
