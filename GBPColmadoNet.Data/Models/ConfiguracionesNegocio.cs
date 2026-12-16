using System;
using System.Collections.Generic;

namespace GBPColmadoNet.Data.Models;

public partial class ConfiguracionesNegocio
{
    public int Id { get; set; }

    public string NombreComercial { get; set; } = null!;

    public string? Rnc { get; set; }

    public string? Direccion { get; set; }

    public string? CiudadProvincia { get; set; }

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public string? Descripcion { get; set; }

    public decimal MargenGananciaDefecto { get; set; }

    public decimal ItbisDefecto { get; set; }

    public string? MensajeTicket { get; set; }

    public string? ImpresoraPredeterminada { get; set; }

    /// <summary>Carpeta de los respaldos de la base de datos (null = la predeterminada).</summary>
    public string? CarpetaRespaldos { get; set; }

    /// <summary>Minutos sin usar el sistema antes de bloquearlo con la contraseña (0 = no bloquear).</summary>
    public int MinutosBloqueo { get; set; } = 10;
}
