namespace GBPColmadoNet.Data.Models;

/// <summary>
/// Un rango de comprobantes fiscales (NCF) autorizado por la DGII, por ejemplo B02 del 1 al 500.
/// Cada venta con comprobante toma el número <see cref="Siguiente"/> y lo sube en 1.
/// </summary>
public class SecuenciaNcf
{
    public int SecuenciaNcfId { get; set; }
    /// <summary>B01 (crédito fiscal) o B02 (consumo). Ver <see cref="TiposNcf"/>.</summary>
    public string Tipo { get; set; } = null!;
    public long Desde { get; set; }
    public long Hasta { get; set; }
    /// <summary>El próximo número a usar. Es token de concurrencia: dos cajas no pueden tomar el mismo.</summary>
    public long Siguiente { get; set; }
    /// <summary>Fecha de vencimiento que dio la DGII (null = no vence).</summary>
    public DateTime? Vence { get; set; }
    public bool Activa { get; set; } = true;
    public DateTime FechaRegistro { get; set; }

    public long Restantes => Math.Max(0, Hasta - Siguiente + 1);
    public bool Vencida(DateTime hoy) => Vence.HasValue && Vence.Value.Date < hoy.Date;
    public bool Usable(DateTime hoy) => Activa && Restantes > 0 && !Vencida(hoy);
}

public static class TiposNcf
{
    public const string CreditoFiscal = "B01";
    public const string Consumo = "B02";
    public static readonly string[] Todos = { CreditoFiscal, Consumo };

    public static string Nombre(string? tipo) => tipo switch
    {
        CreditoFiscal => "Factura de crédito fiscal",
        Consumo => "Factura de consumo",
        _ => "Factura",
    };

    /// <summary>B02 + 00000001 → "B0200000001" (11 caracteres, como pide la DGII).</summary>
    public static string Formatear(string tipo, long numero) => tipo + numero.ToString("D8");

    /// <summary>Un RNC tiene 9 dígitos y una cédula 11. Devuelve solo los dígitos, o null si no sirve.</summary>
    public static string? RncValido(string? texto)
    {
        var digitos = new string((texto ?? "").Where(char.IsDigit).ToArray());
        return digitos.Length is 9 or 11 ? digitos : null;
    }
}
