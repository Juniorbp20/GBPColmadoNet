namespace GBPColmadoNet.Core.Services
{
    /// <summary>
    /// Desglose de un precio de venta: ITBIS, total que paga el cliente y ganancia.
    /// Lo usan Entrada, Salida y Crear producto para que las tres pantallas calculen igual.
    /// </summary>
    public readonly record struct DesglosePrecio(decimal Itbis, decimal PrecioFinal, decimal Ganancia, decimal MargenPorcentaje);

    public static class CalculoPrecio
    {
        /// <param name="precioCompra">Costo del producto.</param>
        /// <param name="precioVenta">Precio de venta sin ITBIS.</param>
        /// <param name="tasaItbis">Tasa en porciento (18 = 18%).</param>
        public static DesglosePrecio Calcular(decimal precioCompra, decimal precioVenta, decimal tasaItbis)
        {
            decimal itbis = precioVenta * (tasaItbis / 100);
            decimal ganancia = precioVenta - precioCompra;
            decimal margen = precioCompra > 0 ? (ganancia / precioCompra) * 100 : 0;
            return new DesglosePrecio(itbis, precioVenta + itbis, ganancia, margen);
        }
    }
}
