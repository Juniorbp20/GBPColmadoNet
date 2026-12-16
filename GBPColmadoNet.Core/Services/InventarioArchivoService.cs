using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using GBPColmadoNet.Data.Context;
using GBPColmadoNet.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace GBPColmadoNet.Core.Services
{
    /// <summary>Una fila del archivo, ya leída y revisada. Los campos vacíos quedan en null.</summary>
    public sealed class FilaInventario
    {
        public int Linea { get; init; }
        public string? Codigo { get; set; }
        public string? Nombre { get; set; }
        public string? Categoria { get; set; }
        public string? Proveedor { get; set; }
        public string? UnidadVenta { get; set; }
        public int? UnidadesPorPaquete { get; set; }
        public decimal? PrecioCompra { get; set; }
        public decimal? PrecioVenta { get; set; }
        public decimal? TasaItbis { get; set; }
        public decimal? Stock { get; set; }
        public decimal? StockMinimo { get; set; }

        /// <summary>Producto que ya existe con ese código (null = se crea).</summary>
        public int? ProductoId { get; set; }

        public List<string> Errores { get; } = [];
        public List<string> Avisos { get; } = [];

        public bool Valida => Errores.Count == 0;
        public string Accion => !Valida ? "Con error" : ProductoId == null ? "Nuevo" : "Actualizar";
        public string Observaciones => string.Join(" · ", Errores.Concat(Avisos));
    }

    public sealed record ResultadoImportacion(int Creados, int Actualizados, int CategoriasNuevas, int ProveedoresNuevos);

    /// <summary>
    /// Importa y exporta el inventario en Excel (.xlsx) o texto (.csv / .txt).
    /// Importar crea los productos nuevos (su stock entra como saldo inicial en el historial) y
    /// actualiza los datos de los que ya existen por código, sin tocar su stock: el stock de un
    /// producto existente solo cambia con entradas, salidas y ventas.
    /// </summary>
    public class InventarioArchivoService(ColmadoContext context, IUsuarioActual? usuarioActual = null)
    {
        public const string NotaImportacion = "Importado de archivo";

        /// <summary>Columnas del archivo, en el orden de la plantilla y de la exportación.</summary>
        public static readonly string[] Encabezados =
        [
            "Código", "Nombre", "Categoría", "Proveedor", "Se vende por", "Unidades por paquete",
            "Precio de compra", "Precio de venta", "ITBIS (%)", "Stock", "Stock mínimo",
        ];

        private enum Col { Codigo, Nombre, Categoria, Proveedor, Unidad, UnidadesPaquete, PrecioCompra, PrecioVenta, Itbis, Stock, Minimo }

        // Nombres de columna aceptados (sin tildes, espacios ni signos).
        private static readonly Dictionary<string, Col> Alias = new()
        {
            ["codigo"] = Col.Codigo, ["codigodebarras"] = Col.Codigo, ["codbarras"] = Col.Codigo, ["barras"] = Col.Codigo, ["cod"] = Col.Codigo,
            ["nombre"] = Col.Nombre, ["producto"] = Col.Nombre, ["descripcion"] = Col.Nombre, ["articulo"] = Col.Nombre,
            ["categoria"] = Col.Categoria,
            ["proveedor"] = Col.Proveedor, ["suplidor"] = Col.Proveedor,
            ["sevendepor"] = Col.Unidad, ["unidad"] = Col.Unidad, ["unidaddeventa"] = Col.Unidad, ["unidadventa"] = Col.Unidad,
            ["unidadesporpaquete"] = Col.UnidadesPaquete, ["unidadesxpaquete"] = Col.UnidadesPaquete, ["porpaquete"] = Col.UnidadesPaquete,
            ["preciodecompra"] = Col.PrecioCompra, ["preciocompra"] = Col.PrecioCompra, ["costo"] = Col.PrecioCompra, ["compra"] = Col.PrecioCompra,
            ["preciodeventa"] = Col.PrecioVenta, ["precioventa"] = Col.PrecioVenta, ["precio"] = Col.PrecioVenta, ["venta"] = Col.PrecioVenta,
            ["itbis"] = Col.Itbis, ["tasaitbis"] = Col.Itbis, ["tasadeitbis"] = Col.Itbis, ["impuesto"] = Col.Itbis,
            ["stock"] = Col.Stock, ["existencia"] = Col.Stock, ["cantidad"] = Col.Stock, ["inventario"] = Col.Stock,
            ["stockminimo"] = Col.Minimo, ["minimo"] = Col.Minimo,
        };

        private static readonly decimal[] TasasItbis = [0, 10, 18, 28];

        #region Leer

        /// <summary>Lee el archivo como tabla de texto. Excel por la extensión; lo demás como texto separado.</summary>
        public static List<string[]> LeerTabla(string ruta)
        {
            string ext = Path.GetExtension(ruta).ToLowerInvariant();
            if (ext is ".xlsx" or ".xlsm") return LeerExcel(ruta);
            if (ext == ".xls")
                throw new FormatException("El formato .xls (Excel 97-2003) no se puede leer. En Excel use \"Guardar como\" → \"Libro de Excel (.xlsx)\".");
            // FileShare.ReadWrite: se puede leer aunque el archivo esté abierto en Excel.
            using var fs = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var lector = new StreamReader(fs, DetectarCodificacion(fs), detectEncodingFromByteOrderMarks: true);
            return LeerTexto(lector.ReadToEnd());
        }

        private static Encoding DetectarCodificacion(FileStream fs)
        {
            // Sin BOM: si los bytes no son UTF-8 válido, es la codificación de Windows (Excel "CSV" antiguo).
            var bytes = new byte[fs.Length];
            fs.ReadExactly(bytes);
            fs.Position = 0;
            try
            {
                new UTF8Encoding(false, true).GetString(bytes);
                return Encoding.UTF8;
            }
            catch (DecoderFallbackException)
            {
                return Encoding.Latin1;
            }
        }

        private static List<string[]> LeerExcel(string ruta)
        {
            using var fs = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var libro = new XLWorkbook(fs);
            var hoja = libro.Worksheets.First();
            var usado = hoja.RangeUsed();
            if (usado == null) return [];
            int columnas = usado.LastColumn().ColumnNumber();
            var filas = new List<string[]>();
            for (int r = 1; r <= usado.LastRow().RowNumber(); r++)
            {
                var fila = new string[columnas];
                for (int c = 1; c <= columnas; c++)
                {
                    var celda = hoja.Cell(r, c);
                    // Números como texto invariante (sin depender del formato de la celda).
                    fila[c - 1] = celda.Value.IsNumber
                        ? celda.Value.GetNumber().ToString(CultureInfo.InvariantCulture)
                        : celda.GetFormattedString().Trim();
                }
                filas.Add(fila);
            }
            return filas;
        }

        /// <summary>Texto separado por tabulador, punto y coma, coma o barra (se elige el que más aparece en el encabezado).</summary>
        public static List<string[]> LeerTexto(string texto)
        {
            var lineas = DividirLineas(texto);
            string? encabezado = lineas.FirstOrDefault(l => l.Trim().Length > 0);
            if (encabezado == null) return [];
            char sep = new[] { '\t', ';', ',', '|' }.OrderByDescending(c => encabezado.Count(x => x == c)).First();
            return lineas.Select(l => DividirCampos(l, sep)).ToList();
        }

        // Respeta comillas: un campo entre comillas puede tener saltos de línea o el separador.
        private static List<string> DividirLineas(string texto)
        {
            var lineas = new List<string>();
            var actual = new StringBuilder();
            bool comillas = false;
            for (int i = 0; i < texto.Length; i++)
            {
                char c = texto[i];
                if (c == '"') comillas = !comillas;
                if (!comillas && (c == '\n' || c == '\r'))
                {
                    if (c == '\r' && i + 1 < texto.Length && texto[i + 1] == '\n') i++;
                    lineas.Add(actual.ToString());
                    actual.Clear();
                    continue;
                }
                actual.Append(c);
            }
            if (actual.Length > 0) lineas.Add(actual.ToString());
            return lineas;
        }

        private static string[] DividirCampos(string linea, char sep)
        {
            var campos = new List<string>();
            var actual = new StringBuilder();
            bool comillas = false;
            for (int i = 0; i < linea.Length; i++)
            {
                char c = linea[i];
                if (c == '"')
                {
                    if (comillas && i + 1 < linea.Length && linea[i + 1] == '"') { actual.Append('"'); i++; }
                    else comillas = !comillas;
                }
                else if (c == sep && !comillas)
                {
                    campos.Add(actual.ToString().Trim());
                    actual.Clear();
                }
                else actual.Append(c);
            }
            campos.Add(actual.ToString().Trim());
            return campos.ToArray();
        }

        #endregion

        #region Revisar

        /// <summary>Lee el archivo y revisa cada fila contra la base de datos, sin guardar nada.</summary>
        public async Task<List<FilaInventario>> PrepararAsync(string ruta) => await RevisarAsync(LeerTabla(ruta));

        public async Task<List<FilaInventario>> RevisarAsync(List<string[]> tabla)
        {
            int inicio = tabla.FindIndex(f => f.Any(c => !string.IsNullOrWhiteSpace(c)));
            if (inicio < 0) throw new FormatException("El archivo está vacío.");

            var columnas = new Dictionary<Col, int>();
            var encabezado = tabla[inicio];
            for (int i = 0; i < encabezado.Length; i++)
                if (Alias.TryGetValue(Normalizar(encabezado[i]), out var col) && !columnas.ContainsKey(col))
                    columnas[col] = i;
            var faltan = new[] { Col.Codigo, Col.Nombre, Col.PrecioVenta }.Where(c => !columnas.ContainsKey(c))
                .Select(c => Encabezados[(int)c]).ToList();
            if (faltan.Count > 0)
                throw new FormatException($"Falta la columna {string.Join(", ", faltan)} en la primera fila del archivo.\n\n" +
                                          $"Columnas que se reconocen: {string.Join(", ", Encabezados)}. Use la plantilla como guía.");

            var existentes = await context.Productos.AsNoTracking()
                .Where(p => p.CodigoBarras != null)
                .Select(p => new { p.ProductoId, p.CodigoBarras, p.Stock, p.UnidadVenta, p.UnidadesPorPaquete })
                .ToListAsync();
            var porCodigo = existentes
                .GroupBy(p => p.CodigoBarras!.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

            var filas = new List<FilaInventario>();
            var codigosVistos = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int r = inicio + 1; r < tabla.Count; r++)
            {
                string? Celda(Col c) => columnas.TryGetValue(c, out int i) && i < tabla[r].Length && !string.IsNullOrWhiteSpace(tabla[r][i])
                    ? tabla[r][i].Trim() : null;
                if (Enum.GetValues<Col>().All(c => Celda(c) == null)) continue;

                var f = new FilaInventario
                {
                    Linea = r + 1,
                    Codigo = Celda(Col.Codigo),
                    Nombre = Celda(Col.Nombre),
                    Categoria = Celda(Col.Categoria),
                    Proveedor = Celda(Col.Proveedor),
                };
                RevisarTextos(f);
                RevisarUnidad(f, Celda(Col.Unidad), Celda(Col.UnidadesPaquete));
                f.PrecioCompra = Numero(f, Celda(Col.PrecioCompra), "Precio de compra");
                f.PrecioVenta = Numero(f, Celda(Col.PrecioVenta), "Precio de venta");
                f.TasaItbis = Numero(f, Celda(Col.Itbis), "ITBIS");
                f.Stock = Numero(f, Celda(Col.Stock), "Stock");
                f.StockMinimo = Numero(f, Celda(Col.Minimo), "Stock mínimo");

                if (f.Codigo != null)
                {
                    if (codigosVistos.TryGetValue(f.Codigo, out int otra))
                        f.Errores.Add($"Código repetido (ya está en la línea {otra})");
                    else codigosVistos[f.Codigo] = f.Linea;
                    if (porCodigo.TryGetValue(f.Codigo, out var existe)) f.ProductoId = existe.ProductoId;
                }

                RevisarValores(f);
                if (f.ProductoId is int id && porCodigo[f.Codigo!] is var actual)
                {
                    if (f.Stock is decimal s && s != (actual.Stock ?? 0))
                        f.Avisos.Add($"El stock no cambia (tiene {actual.Stock ?? 0:0.##}): use entradas y salidas");
                    if (f.UnidadVenta == UnidadVenta.Paquete && f.UnidadesPorPaquete == null && actual.UnidadesPorPaquete == null)
                        f.Errores.Add("Falta cuántas unidades trae el paquete");
                    if (f.UnidadVenta != null && f.UnidadVenta != actual.UnidadVenta && (actual.Stock ?? 0) != 0)
                        f.Avisos.Add($"Cambia de {actual.UnidadVenta.ToLower()} a {f.UnidadVenta.ToLower()} con stock: revise el stock");
                }
                else if (f.Valida && f.Stock is decimal sn && !UnidadVenta.CantidadValida(f.UnidadVenta ?? UnidadVenta.Unidad, sn) && sn != 0)
                    f.Errores.Add("El stock debe ser entero (no se vende por peso)");
                filas.Add(f);
            }
            return filas;
        }

        private static void RevisarTextos(FilaInventario f)
        {
            if (f.Codigo == null) f.Errores.Add("Falta el código");
            else if (f.Codigo.Length > 50) f.Errores.Add("Código de más de 50 caracteres");
            if (f.Nombre == null) f.Errores.Add("Falta el nombre");
            else if (f.Nombre.Length > 100) f.Errores.Add("Nombre de más de 100 caracteres");
            if (f.Categoria?.Length > 50) f.Errores.Add("Categoría de más de 50 caracteres");
            if (f.Proveedor?.Length > 100) f.Errores.Add("Proveedor de más de 100 caracteres");
        }

        private static void RevisarUnidad(FilaInventario f, string? unidad, string? unidades)
        {
            if (unidades != null)
            {
                decimal? n = Numero(f, unidades, "Unidades por paquete");
                if (n is decimal v)
                {
                    if (v < 1 || v != Math.Floor(v) || v > 10000) f.Errores.Add("Unidades por paquete debe ser un entero de 1 a 10000");
                    else f.UnidadesPorPaquete = (int)v;
                }
            }
            if (unidad == null) return;

            string n2 = Normalizar(unidad);
            // "Paquete de 12" trae las unidades en el mismo texto.
            var digitos = new string(n2.Where(char.IsDigit).ToArray());
            string letras = new string(n2.Where(char.IsLetter).ToArray());
            if (letras.EndsWith("de")) letras = letras[..^2];
            f.UnidadVenta = letras switch
            {
                "unidad" or "unidades" or "und" or "un" or "u" or "unid" => UnidadVenta.Unidad,
                "paquete" or "paquetes" or "paq" or "pack" => UnidadVenta.Paquete,
                "libra" or "libras" or "lb" or "lbs" => UnidadVenta.Libra,
                "onza" or "onzas" or "oz" => UnidadVenta.Onza,
                _ => null,
            };
            if (f.UnidadVenta == null)
                f.Errores.Add($"\"{unidad}\" no es una unidad: use Unidad, Paquete, Libra u Onza");
            else if (f.UnidadVenta == UnidadVenta.Paquete && f.UnidadesPorPaquete == null && int.TryParse(digitos, out int u) && u >= 1)
                f.UnidadesPorPaquete = u;
        }

        private static void RevisarValores(FilaInventario f)
        {
            bool nuevo = f.ProductoId == null;
            if (f.PrecioVenta == null && !f.Errores.Any(e => e.StartsWith("Precio de venta"))) f.Errores.Add("Falta el precio de venta");
            if (f.PrecioVenta < 0 || f.PrecioCompra < 0) f.Errores.Add("Los precios no pueden ser negativos");
            if (f.PrecioVenta is decimal v && f.PrecioCompra is decimal c && v < c && v >= 0)
                f.Avisos.Add("Se vende más barato de lo que cuesta");

            if (f.TasaItbis is decimal t)
            {
                if (t > 0 && t < 1) t *= 100; // 0.18 → 18 (celda con formato de porcentaje)
                t = Math.Round(t, 2);
                if (!TasasItbis.Contains(t)) f.Errores.Add("ITBIS debe ser 0, 10, 18 o 28");
                else f.TasaItbis = t;
            }
            if (f.Stock < 0) f.Errores.Add("El stock no puede ser negativo");
            if (f.StockMinimo < 0) f.Errores.Add("El stock mínimo no puede ser negativo");

            if (f.UnidadVenta == UnidadVenta.Paquete || (nuevo && f.UnidadVenta == null && f.UnidadesPorPaquete != null))
            {
                if (f.UnidadesPorPaquete == null && nuevo) f.Errores.Add("Falta cuántas unidades trae el paquete");
            }
            else if (f.UnidadVenta != null && f.UnidadesPorPaquete != null)
                f.Avisos.Add("Unidades por paquete se ignora: no se vende por paquete");
        }

        /// <summary>Número escrito como "1,500.50", "1500,5", "RD$ 95" o "18%".</summary>
        public static decimal? Numero(FilaInventario? f, string? texto, string campo)
        {
            if (string.IsNullOrWhiteSpace(texto)) return null;
            if (TryNumero(texto, out decimal valor)) return valor;
            f?.Errores.Add($"{campo}: \"{texto}\" no es un número");
            return null;
        }

        public static bool TryNumero(string texto, out decimal valor)
        {
            string s = texto.Replace("RD$", "", StringComparison.OrdinalIgnoreCase).Replace("$", "").Replace("%", "")
                .Replace(" ", "").Replace(" ", "").Trim();
            int coma = s.LastIndexOf(','), punto = s.LastIndexOf('.');
            if (coma >= 0 && punto >= 0)
                s = coma > punto ? s.Replace(".", "").Replace(',', '.') : s.Replace(",", "");
            else if (coma >= 0)
            {
                // "1,500" (miles) o "2,5" (decimales): miles solo si todos los grupos tienen 3 cifras.
                var partes = s.Split(',');
                bool miles = partes.Length > 1 && partes.Skip(1).All(p => p.Length == 3) && partes[0].Length is >= 1 and <= 3 && partes[0] != "0";
                s = miles ? s.Replace(",", "") : (partes.Length == 2 ? s.Replace(',', '.') : s);
            }
            else if (punto >= 0 && s.Count(x => x == '.') > 1)
                s = s.Replace(".", ""); // "1.500.000"
            return decimal.TryParse(s, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out valor);
        }

        private static string Normalizar(string texto)
        {
            var sb = new StringBuilder();
            foreach (char c in texto.Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))
                    sb.Append(char.ToLowerInvariant(c));
            return sb.ToString();
        }

        #endregion

        #region Importar

        /// <summary>Guarda las filas válidas en una sola operación (si algo falla, no se guarda nada).</summary>
        public async Task<ResultadoImportacion> ImportarAsync(IEnumerable<FilaInventario> filas)
        {
            var validas = filas.Where(f => f.Valida).ToList();
            if (validas.Count == 0) return new ResultadoImportacion(0, 0, 0, 0);

            var categorias = await context.Categorias.ToListAsync();
            var proveedores = await context.Proveedores.ToListAsync();
            int categoriasNuevas = 0, proveedoresNuevos = 0;

            Categoria? CategoriaPara(string? nombre)
            {
                if (nombre == null) return null;
                var c = categorias.FirstOrDefault(x => string.Equals(x.Nombre.Trim(), nombre, StringComparison.CurrentCultureIgnoreCase));
                if (c != null) return c;
                c = new Categoria { Nombre = nombre, FechaRegistro = DateTime.Now };
                categorias.Add(c);
                context.Categorias.Add(c);
                categoriasNuevas++;
                return c;
            }
            Proveedore? ProveedorPara(string? nombre)
            {
                if (nombre == null) return null;
                var p = proveedores.FirstOrDefault(x => string.Equals(x.Nombre.Trim(), nombre, StringComparison.CurrentCultureIgnoreCase));
                if (p != null) return p;
                p = new Proveedore { Nombre = nombre, FechaRegistro = DateTime.Now };
                proveedores.Add(p);
                context.Proveedores.Add(p);
                proveedoresNuevos++;
                return p;
            }

            var ids = validas.Where(f => f.ProductoId != null).Select(f => f.ProductoId!.Value).ToList();
            var productos = await context.Productos.Where(p => ids.Contains(p.ProductoId)).ToDictionaryAsync(p => p.ProductoId);
            int? usuario = (usuarioActual ?? UsuarioDeSesion.Instancia).UsuarioId;
            int creados = 0, actualizados = 0;

            foreach (var f in validas)
            {
                if (f.ProductoId is int id && productos.TryGetValue(id, out var p))
                {
                    // Lo que viene vacío en el archivo no se cambia.
                    p.Nombre = f.Nombre!;
                    if (f.Categoria != null) p.Categoria = CategoriaPara(f.Categoria);
                    if (f.Proveedor != null) p.Proveedor = ProveedorPara(f.Proveedor);
                    if (f.UnidadVenta != null) p.UnidadVenta = f.UnidadVenta;
                    if (p.UnidadVenta == UnidadVenta.Paquete) { if (f.UnidadesPorPaquete != null) p.UnidadesPorPaquete = f.UnidadesPorPaquete; }
                    else { p.UnidadesPorPaquete = null; p.ProductoSueltoId = null; }
                    if (f.PrecioCompra != null) p.PrecioCompra = f.PrecioCompra.Value;
                    p.PrecioVenta = f.PrecioVenta!.Value;
                    if (f.TasaItbis != null) p.TasaItbis = f.TasaItbis;
                    if (f.StockMinimo != null) p.StockMinimo = f.StockMinimo;
                    p.FechaModificacion = DateTime.Now;
                    actualizados++;
                }
                else
                {
                    string unidad = f.UnidadVenta ?? (f.UnidadesPorPaquete != null ? UnidadVenta.Paquete : UnidadVenta.Unidad);
                    var nuevo = new Producto
                    {
                        CodigoBarras = f.Codigo,
                        Nombre = f.Nombre!,
                        Categoria = CategoriaPara(f.Categoria),
                        Proveedor = ProveedorPara(f.Proveedor),
                        UnidadVenta = unidad,
                        UnidadesPorPaquete = unidad == UnidadVenta.Paquete ? f.UnidadesPorPaquete : null,
                        PrecioCompra = f.PrecioCompra ?? 0,
                        PrecioVenta = f.PrecioVenta!.Value,
                        TasaItbis = f.TasaItbis ?? 18,
                        StockMinimo = f.StockMinimo,
                        Stock = 0,
                        Activo = true,
                        FechaRegistro = DateTime.Now,
                    };
                    context.Productos.Add(nuevo);
                    if (f.Stock is decimal s && s > 0)
                        Kardex.Mover(context, nuevo, s, TiposMovimiento.SaldoInicial, usuario, nota: NotaImportacion);
                    creados++;
                }
            }

            if (usuario is int u)
                context.Bitacoras.Add(new Bitacora
                {
                    Fecha = DateTime.Now,
                    UsuarioId = u,
                    Modulo = "Inventario",
                    Accion = "Importar inventario",
                    Descripcion = $"{creados} productos nuevos y {actualizados} actualizados desde un archivo.",
                });

            await context.SaveChangesAsync();
            return new ResultadoImportacion(creados, actualizados, categoriasNuevas, proveedoresNuevos);
        }

        #endregion

        #region Exportar

        /// <summary>Todos los productos (activos e inactivos si se pide) en el formato que lee la importación.</summary>
        public async Task<List<object?[]>> FilasInventarioAsync(bool incluirInactivos = false)
        {
            var productos = await context.Productos.AsNoTracking()
                .Include(p => p.Categoria).Include(p => p.Proveedor)
                .Where(p => incluirInactivos || p.Activo != false)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
            return productos.Select(p => new object?[]
            {
                p.CodigoBarras, p.Nombre, p.Categoria?.Nombre, p.Proveedor?.Nombre, p.UnidadVenta,
                p.UnidadVenta == UnidadVenta.Paquete ? p.UnidadesPorPaquete : null,
                p.PrecioCompra, p.PrecioVenta, p.TasaItbis ?? 0, p.Stock ?? 0, p.StockMinimoEfectivo,
            }).ToList();
        }

        /// <summary>Escribe una tabla en .xlsx o, si la ruta termina en .csv/.txt, en texto separado.</summary>
        public static void Exportar(string ruta, string hoja, IReadOnlyList<string> encabezados, IEnumerable<object?[]> filas)
        {
            string ext = Path.GetExtension(ruta).ToLowerInvariant();
            if (ext is ".csv" or ".txt") { ExportarTexto(ruta, encabezados, filas, ext == ".txt" ? '\t' : SeparadorCsv()); return; }

            using var libro = new XLWorkbook();
            var ws = libro.Worksheets.Add(hoja.Length > 31 ? hoja[..31] : hoja);
            for (int c = 0; c < encabezados.Count; c++) ws.Cell(1, c + 1).Value = encabezados[c];
            int r = 2;
            foreach (var fila in filas)
            {
                for (int c = 0; c < fila.Length; c++)
                {
                    var celda = ws.Cell(r, c + 1);
                    switch (fila[c])
                    {
                        case null: break;
                        case decimal d: celda.Value = d; celda.Style.NumberFormat.Format = d == Math.Floor(d) ? "#,##0" : "#,##0.00"; break;
                        case int i: celda.Value = i; break;
                        case DateTime dt: celda.Value = dt; celda.Style.DateFormat.Format = "dd/MM/yyyy"; break;
                        // Texto siempre como texto: que Excel no convierta códigos como 0074600 en números.
                        default: celda.Value = fila[c]!.ToString(); celda.Style.NumberFormat.Format = "@"; break;
                    }
                }
                r++;
            }
            var titulos = ws.Range(1, 1, 1, encabezados.Count);
            titulos.Style.Font.Bold = true;
            titulos.Style.Fill.BackgroundColor = XLColor.FromArgb(0xE6, 0xF4, 0xF1);
            ws.SheetView.FreezeRows(1);
            if (r > 2) ws.Range(1, 1, r - 1, encabezados.Count).SetAutoFilter();
            ws.Columns(1, encabezados.Count).AdjustToContents(1, Math.Min(r, 500), 8, 45);
            libro.SaveAs(ruta);
        }

        /// <summary>El separador de listas de Windows (el que usa Excel al abrir un .csv con doble clic).</summary>
        private static char SeparadorCsv()
        {
            string s = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
            return s.Length == 1 ? s[0] : ',';
        }

        private static void ExportarTexto(string ruta, IReadOnlyList<string> encabezados, IEnumerable<object?[]> filas, char sep)
        {
            string Campo(object? v)
            {
                string s = v switch
                {
                    null => "",
                    decimal d => d.ToString("0.###", CultureInfo.CurrentCulture),
                    DateTime dt => dt.ToString("dd/MM/yyyy"),
                    _ => v.ToString() ?? "",
                };
                return s.IndexOfAny([sep, '"', '\n', '\r']) >= 0 ? $"\"{s.Replace("\"", "\"\"")}\"" : s;
            }
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(sep, encabezados.Select(Campo)));
            foreach (var fila in filas) sb.AppendLine(string.Join(sep, fila.Select(Campo)));
            // Con BOM: Excel reconoce las tildes.
            File.WriteAllText(ruta, sb.ToString(), new UTF8Encoding(true));
        }

        /// <summary>Plantilla vacía con dos filas de ejemplo y una hoja de instrucciones.</summary>
        public static void CrearPlantilla(string ruta)
        {
            Exportar(ruta, "Inventario", Encabezados,
            [
                ["7460000000017", "Galletas Club Social (paquete)", "Galletas", "Distribuidora Caribe", "Paquete", 12, 90m, 150m, 18m, 6m, 2m],
                ["7460000000024", "Arroz selecto", "Granos", "Distribuidora Caribe", "Libra", null, 28m, 35m, 0m, 100m, 25m],
            ]);
            using var libro = new XLWorkbook(ruta);
            var ws = libro.Worksheets.Add("Instrucciones");
            string[] lineas =
            [
                "Cómo llenar la hoja Inventario",
                "",
                "Obligatorias: Código, Nombre y Precio de venta. Las demás se pueden dejar vacías.",
                "Se vende por: Unidad, Paquete, Libra u Onza (vacío = Unidad). Un paquete necesita Unidades por paquete.",
                "Precios en RD$ por la unidad de venta (por paquete, por libra...).",
                "ITBIS: 0, 10, 18 o 28 (vacío = 18).",
                "Stock: solo se usa en productos nuevos; entra como saldo inicial del historial.",
                "Stock mínimo: vacío = 5.",
                "Categorías y proveedores que no existan se crean solos.",
                "",
                "Si el código ya existe, se actualizan sus datos (las celdas vacías no cambian nada) y su stock queda igual:",
                "el stock de un producto existente solo cambia con entradas, salidas y ventas.",
                "Borre las dos filas de ejemplo antes de importar.",
            ];
            for (int i = 0; i < lineas.Length; i++) ws.Cell(i + 1, 1).Value = lineas[i];
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 13;
            ws.Column(1).Width = 110;
            libro.Save();
        }

        #endregion
    }
}
