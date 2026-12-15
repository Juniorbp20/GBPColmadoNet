using System;
using System.Collections.Generic;

namespace GBPColmadoNet.Data.Models;

public partial class Producto
{
    public int ProductoId { get; set; }

    public string? CodigoBarras { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal PrecioCompra { get; set; }

    public decimal PrecioVenta { get; set; }

    public decimal? Stock { get; set; }

    /// <summary>
    /// Cantidad que el administrador espera recibir (definida al crear o modificar el producto).
    /// No es stock: entra al inventario solo con una Entrada de mercancía por esta cantidad exacta.
    /// 0 = no hay mercancía pendiente.
    /// </summary>
    public decimal CantidadPorRecibir { get; set; }

    /// <summary>Cuándo se definió la cantidad por recibir (null si no hay nada pendiente).</summary>
    public DateTime? FechaPorRecibir { get; set; }

    /// <summary>
    /// Conteos de la entrada actual que no coincidieron. Al llegar al límite la entrada se bloquea
    /// hasta que el administrador la desbloquee o cambie la cantidad esperada.
    /// </summary>
    public int ConteosFallidos { get; set; }

    /// <summary>Último conteo que no coincidió (solo lo ve el administrador).</summary>
    public decimal? UltimoConteoFallido { get; set; }

    public decimal? TasaItbis { get; set; }

    public int? CategoriaId { get; set; }

    public int? ProveedorId { get; set; }

    public bool? Activo { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual Categoria? Categoria { get; set; }

    public virtual ICollection<ComprasDetalle> ComprasDetalles { get; set; } = new List<ComprasDetalle>();

    public virtual Proveedore? Proveedor { get; set; }

    public virtual ICollection<VentasDetalle> VentasDetalles { get; set; } = new List<VentasDetalle>();
}
