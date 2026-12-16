using System;
using System.Collections.Generic;

namespace GBPColmadoNet.Data.Models;

public partial class Venta
{
    public int VentaId { get; set; }

    public DateTime? Fecha { get; set; }

    public int? UsuarioId { get; set; }

    public int? ClienteId { get; set; }

    public decimal TotalNeto { get; set; }

    public decimal TotalItbis { get; set; }

    /// <summary>Número de comprobante fiscal (B0200000001), o null si la venta no lleva comprobante.</summary>
    public string? Ncf { get; set; }

    /// <summary>Vencimiento de la secuencia del NCF, para imprimirlo en la factura.</summary>
    public DateTime? NcfVence { get; set; }

    /// <summary>RNC o cédula del comprador (solo en crédito fiscal, B01).</summary>
    public string? RncCliente { get; set; }

    /// <summary>Nombre o razón social del comprador (solo en crédito fiscal, B01).</summary>
    public string? RazonSocial { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual ICollection<CuentasPorCobrar> CuentasPorCobrars { get; set; } = new List<CuentasPorCobrar>();

    public virtual Usuario? Usuario { get; set; }

    public virtual ICollection<VentasDetalle> VentasDetalles { get; set; } = new List<VentasDetalle>();

    public string DisplayVenta => $"#{VentaId} - {(Cliente != null ? Cliente.Nombre : "Consumidor Final")} - {Fecha:dd/MM/yyyy}";
}
