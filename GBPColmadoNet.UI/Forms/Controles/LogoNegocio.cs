namespace GBPColmadoNet.UI.Forms.Controles
{
    /// <summary>
    /// Logo del negocio que se elige en Configuración. Lo muestran el login y el menú lateral.
    /// Se guarda en C:\GBPColmado (junto a los respaldos) y no junto al programa: ahí se perdía al
    /// reinstalar y Windows no deja escribir si el programa está en "Archivos de programa".
    /// </summary>
    public static class LogoNegocio
    {
        public const string CarpetaDatos = @"C:\GBPColmado";
        public const string NombreArchivo = "SystemLogo.png";

        public static string Ruta => Path.Combine(CarpetaDatos, NombreArchivo);

        /// <summary>Donde lo guardaban las versiones anteriores.</summary>
        public static string RutaAnterior => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, NombreArchivo);

        /// <summary>
        /// Carga el logo como copia en memoria (el archivo no queda bloqueado y se puede cambiar).
        /// Si solo existe en el lugar anterior, lo pasa al nuevo. Null si no hay logo o no se puede leer.
        /// Quien lo recibe debe liberarlo.
        /// </summary>
        public static Bitmap? Cargar()
        {
            MoverDesdeRutaAnterior(RutaAnterior, Ruta);
            return Cargar(Ruta) ?? Cargar(RutaAnterior);
        }

        /// <summary>Copia el logo elegido a su lugar. Lanza excepción si no se puede escribir.</summary>
        public static void Guardar(string origen) => Guardar(origen, Ruta);

        public static void Guardar(string origen, string destino)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(destino)!);
            File.Copy(origen, destino, true);
        }

        /// <summary>Copia el logo del lugar anterior al nuevo, si hace falta. Sin errores: si falla, se sigue leyendo del anterior.</summary>
        public static void MoverDesdeRutaAnterior(string anterior, string nueva)
        {
            if (File.Exists(nueva) || !File.Exists(anterior)) return;
            try { Guardar(anterior, nueva); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }

        /// <summary>El logo como bytes (para la factura en PDF). Null si no hay logo o no se puede leer.</summary>
        public static byte[]? LeerBytes()
        {
            foreach (var ruta in new[] { Ruta, RutaAnterior })
            {
                if (!File.Exists(ruta)) continue;
                try { return File.ReadAllBytes(ruta); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
            }
            return null;
        }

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
        /// <summary>Ancho de una palabra en una línea, con el margen interno que deja el Label al dibujarla.</summary>
        public static int AnchoPalabra(string palabra, Font fuente) =>
            TextRenderer.MeasureText(palabra, fuente, Size.Empty, TextFormatFlags.SingleLine).Width;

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
                // Cada palabra debe caber entera en una línea: si no, WordBreak la parte por la mitad
                // ("GBPColmadoNe" / "t") en vez de achicar la letra.
                bool cabe = medida.Height <= etiqueta.Height && medida.Width <= etiqueta.Width &&
                    etiqueta.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
                        .All(palabra => AnchoPalabra(palabra, fuente) <= etiqueta.ClientSize.Width - etiqueta.Padding.Horizontal);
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
