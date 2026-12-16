using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GBPColmadoNet.Data.Context;

/// <summary>
/// Lo usa "dotnet ef" (migrations add, database update). Sin esta clase, dotnet ef ejecuta el
/// Main del programa para obtener el contexto: abre el login y se conecta a la base al arrancar.
/// La cadena se puede cambiar con la variable de entorno GBPCOLMADO_CONEXION.
/// </summary>
public class ColmadoContextDesignFactory : IDesignTimeDbContextFactory<ColmadoContext>
{
    private const string Predeterminada =
        @"Server=.\SQLEXPRESS;Database=GBPColmadoDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public ColmadoContext CreateDbContext(string[] args)
    {
        var conexion = Environment.GetEnvironmentVariable("GBPCOLMADO_CONEXION") ?? Predeterminada;
        var opciones = new DbContextOptionsBuilder<ColmadoContext>().UseSqlServer(conexion).Options;
        return new ColmadoContext(opciones);
    }
}
