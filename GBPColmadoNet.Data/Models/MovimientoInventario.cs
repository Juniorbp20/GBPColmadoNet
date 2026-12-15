namespace GBPColmadoNet.Data.Models;

/// <summary>
/// Un cambio de stock de un producto (kardex): qué pasó, cuánto, quién y cómo quedó.
/// Cantidad es positiva cuando entra mercancía y negativa cuando sale.
/// </summary>
public class MovimientoInventario
{
    public int MovimientoId { get; set; }
    public int ProductoId { get; set; }
    public DateTime Fecha { get; set; }

    /// <summary>Venta, Entrada, Salida, Devolución, Cambio o Saldo inicial (ver <see cref="TiposMovimiento"/>).</summary>
    public string Tipo { get; set; } = null!;

    public decimal Cantidad { get; set; }
    public decimal StockAnterior { get; set; }
    public decimal StockResultante { get; set; }
    public int? UsuarioId { get; set; }

    /// <summary>Venta que originó el movimiento (en ventas y devoluciones).</summary>
    public int? VentaId { get; set; }

    public string? Nota { get; set; }

    public virtual Producto Producto { get; set; } = null!;
    public virtual Usuario? Usuario { get; set; }
    public virtual Venta? Venta { get; set; }
}

public static class TiposMovimiento
{
    public const string SaldoInicial = "Saldo inicial";
    public const string Venta = "Venta";
    public const string Entrada = "Entrada";
    public const string Salida = "Salida";
    public const string Devolucion = "Devolución";
    public const string Cambio = "Cambio";
    public const string PaqueteAbierto = "Paquete abierto";
}
