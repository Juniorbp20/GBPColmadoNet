using GBPColmadoNet.Data.Models;

namespace GBPColmadoNet.Core.Services
{
    public static class TiposPago
    {
        public const string Efectivo = "Efectivo";
        public const string Credito = "Crédito";
    }

    public sealed record LineaVenta(int ProductoId, decimal Cantidad, decimal PrecioUnitario, decimal TasaItbis)
    {
        public decimal Subtotal => PrecioUnitario * Cantidad;
        public decimal Itbis => Subtotal * (TasaItbis / 100m);
    }

    public sealed class SolicitudVenta
    {
        public int? UsuarioId { get; init; }
        public int? ClienteId { get; init; }
        public string TipoPago { get; init; } = TiposPago.Efectivo;
        public decimal Descuento { get; init; }
        public decimal MontoRecibido { get; init; }
        public IReadOnlyList<LineaVenta> Lineas { get; init; } = [];

        /// <summary>Comprobante fiscal: null = sin comprobante; B02 = consumo; B01 = crédito fiscal (pide RNC y razón social).</summary>
        public string? TipoNcf { get; init; }
        public string? RncCliente { get; init; }
        public string? RazonSocial { get; init; }
    }

    public sealed class ResultadoVenta
    {
        public bool Exito { get; private init; }
        public string? Error { get; private init; }
        public Venta? Venta { get; private init; }
        public decimal TotalPagar { get; private init; }
        public decimal Cambio { get; private init; }

        public static ResultadoVenta Ok(Venta venta, decimal totalPagar, decimal cambio) =>
            new() { Exito = true, Venta = venta, TotalPagar = totalPagar, Cambio = cambio };

        public static ResultadoVenta Fallo(string error) =>
            new() { Exito = false, Error = error };
    }
}
