using GBPColmadoNet.Data.Models;

namespace GBPColmadoNet.Core.Services
{
    /// <summary>
    /// Cálculos para vender por peso: cuánto cobrar por una cantidad y cuánta cantidad dar por un monto
    /// ("deme 50 pesos de queso"). El precio que paga el cliente incluye el ITBIS.
    /// </summary>
    public static class VentaPorPeso
    {
        /// <summary>Decimales de la cantidad al vender por peso (milésimas de libra u onza).</summary>
        public const int DecimalesVenta = 3;

        public static decimal PrecioFinal(decimal precio, decimal tasaItbis) => precio * (1 + tasaItbis / 100m);

        /// <summary>Lo que paga el cliente por esa cantidad (con ITBIS), a centavos.</summary>
        public static decimal Importe(decimal cantidad, decimal precio, decimal tasaItbis) =>
            Math.Round(cantidad * PrecioFinal(precio, tasaItbis), 2, MidpointRounding.AwayFromZero);

        /// <summary>Cantidad que corresponde a un monto con ITBIS, redondeada a milésimas (0 si no se puede).</summary>
        public static decimal CantidadPorMonto(decimal monto, decimal precio, decimal tasaItbis)
        {
            decimal final = PrecioFinal(precio, tasaItbis);
            if (monto <= 0 || final <= 0) return 0;
            return Math.Round(monto / final, DecimalesVenta, MidpointRounding.AwayFromZero);
        }

        /// <summary>Cantidades de los botones rápidos según la unidad (vacío si no se vende por peso).</summary>
        public static decimal[] Rapidas(string? unidad) => unidad switch
        {
            UnidadVenta.Libra => [0.25m, 0.5m, 0.75m, 1m, 1.5m, 2m],
            UnidadVenta.Onza => [1m, 2m, 4m, 8m, 16m],
            _ => [],
        };

        /// <summary>"¼", "½", "1½"... para los botones; el número tal cual si no es una fracción común.</summary>
        public static string Fraccion(decimal cantidad)
        {
            decimal entero = Math.Floor(cantidad);
            string resto = (cantidad - entero) switch
            {
                0.25m => "¼",
                0.5m => "½",
                0.75m => "¾",
                0m => "",
                _ => null!,
            };
            if (resto == null) return cantidad.ToString("0.###");
            return entero == 0 ? resto : $"{entero:0}{resto}";
        }
    }
}
