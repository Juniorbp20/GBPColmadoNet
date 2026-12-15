using System.ComponentModel.DataAnnotations.Schema;

namespace GBPColmadoNet.Data.Models;

/// <summary>Cómo se vende un producto. Cada producto tiene una sola: su precio y su stock van en esa unidad.</summary>
public static class UnidadVenta
{
    public const string Unidad = "Unidad";
    public const string Paquete = "Paquete";
    public const string Libra = "Libra";
    public const string Onza = "Onza";

    public static readonly string[] Todas = { Unidad, Paquete, Libra, Onza };

    /// <summary>Las unidades de peso aceptan cantidades con decimales (1.5 lb); las demás, solo enteras.</summary>
    public static bool EsPorPeso(string? unidad) => unidad is Libra or Onza;

    public static int Decimales(string? unidad) => EsPorPeso(unidad) ? 2 : 0;

    public static string Abreviatura(string? unidad) => unidad switch
    {
        Paquete => "paq",
        Libra => "lb",
        Onza => "oz",
        _ => "und",
    };

    /// <summary>¿La cantidad es válida para esta unidad? (mayor que 0 y entera si no es por peso).</summary>
    public static bool CantidadValida(string? unidad, decimal cantidad) =>
        cantidad > 0 && (EsPorPeso(unidad) || cantidad == decimal.Truncate(cantidad));
}

public partial class Producto
{
    /// <summary>Unidad, Paquete, Libra u Onza (ver <see cref="Models.UnidadVenta"/>).</summary>
    public string UnidadVenta { get; set; } = Models.UnidadVenta.Unidad;

    /// <summary>Cuántas unidades trae el paquete (solo cuando se vende por paquete).</summary>
    public int? UnidadesPorPaquete { get; set; }

    /// <summary>Texto para mostrar: "Unidad", "Paquete de 12", "Libra", "Onza".</summary>
    [NotMapped]
    public string UnidadTexto => UnidadVenta == Models.UnidadVenta.Paquete && UnidadesPorPaquete > 0
        ? $"Paquete de {UnidadesPorPaquete}"
        : UnidadVenta;

    [NotMapped]
    public string UnidadAbreviada => Models.UnidadVenta.Abreviatura(UnidadVenta);

    /// <summary>
    /// En un paquete: el producto que se vende suelto (las galletas sueltas del paquete de 12).
    /// "Abrir paquete" resta un paquete y suma sus unidades a este producto.
    /// </summary>
    public int? ProductoSueltoId { get; set; }

    public virtual Producto? ProductoSuelto { get; set; }

    /// <summary>Stock con el que el producto ya hay que pedirlo (null = <see cref="StockMinimoPredeterminado"/>).</summary>
    public decimal? StockMinimo { get; set; }

    public const decimal StockMinimoPredeterminado = 5m;

    [NotMapped]
    public decimal StockMinimoEfectivo => StockMinimo ?? StockMinimoPredeterminado;
}
