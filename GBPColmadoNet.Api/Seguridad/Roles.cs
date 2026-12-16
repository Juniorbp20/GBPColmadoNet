namespace GBPColmadoNet.Api.Seguridad
{
    /// <summary>Los mismos roles del programa de escritorio (Usuario.Rol).</summary>
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Cajero = "Cajero";
        public const string Almacen = "Almacen";

        // Políticas de autorización: quién puede usar cada grupo de rutas.
        public const string PuedeVender = "PuedeVender";
        public const string PuedeVerInventario = "PuedeVerInventario";
        public const string SoloAdmin = "SoloAdmin";
    }
}
