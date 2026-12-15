namespace GBPColmadoNet.UI.Forms.Controles
{
    /// <summary>
    /// Logo del negocio que se elige en Configuración. Se guarda junto al programa como SystemLogo.png
    /// y lo muestran el login y el menú lateral.
    /// </summary>
    public static class LogoNegocio
    {
        public static string Ruta => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SystemLogo.png");

        /// <summary>
        /// Carga el logo como copia en memoria (el archivo no queda bloqueado y se puede cambiar).
        /// Devuelve null si no hay logo o no se puede leer. Quien lo recibe debe liberarlo.
        /// </summary>
        public static Bitmap? Cargar() => Cargar(Ruta);

        public static Bitmap? Cargar(string ruta)
        {
            if (!File.Exists(ruta)) return null;
            try
            {
                using var fs = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var original = Image.FromStream(fs);
                return new Bitmap(original);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Elige el tamaño de letra más grande (entre máximo y mínimo) con el que el texto cabe
        /// completo en la etiqueta, en varias líneas si hace falta.
        /// </summary>
        public static void AjustarFuente(Label etiqueta, float maximo, float minimo)
        {
            var estilo = etiqueta.Font.Style;
            string familia = etiqueta.Font.FontFamily.Name;
            var flags = TextFormatFlags.WordBreak | TextFormatFlags.NoPadding;
            var disponible = new Size(Math.Max(1, etiqueta.Width), int.MaxValue);

            for (float tam = maximo; tam >= minimo; tam -= 0.5f)
            {
                var fuente = new Font(familia, tam, estilo);
                var medida = TextRenderer.MeasureText(etiqueta.Text, fuente, disponible, flags);
                bool cabe = medida.Height <= etiqueta.Height && medida.Width <= etiqueta.Width;
                if (cabe || tam - 0.5f < minimo)
                {
                    // La fuente anterior no se libera: puede ser la heredada del contenedor.
                    etiqueta.Font = fuente;
                    return;
                }
                fuente.Dispose();
            }
        }
    }
}
