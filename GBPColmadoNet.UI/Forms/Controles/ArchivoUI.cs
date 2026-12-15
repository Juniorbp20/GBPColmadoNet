using System.Diagnostics;
using GBPColmadoNet.UI.Services;

namespace GBPColmadoNet.UI.Forms.Controles
{
    /// <summary>Diálogos comunes para exportar tablas a Excel o texto.</summary>
    public static class ArchivoUI
    {
        public const string FiltroExportar = "Libro de Excel (*.xlsx)|*.xlsx|CSV para Excel (*.csv)|*.csv|Texto separado por tabuladores (*.txt)|*.txt";
        public const string FiltroImportar = "Excel o texto (*.xlsx;*.csv;*.txt)|*.xlsx;*.xlsm;*.csv;*.txt|Libro de Excel (*.xlsx)|*.xlsx;*.xlsm|CSV o texto (*.csv;*.txt)|*.csv;*.txt";

        /// <summary>Pide dónde guardar y escribe la tabla. Ofrece abrir el archivo al terminar.</summary>
        public static void Exportar(IWin32Window dueño, string nombreSugerido, string hoja,
            IReadOnlyList<string> encabezados, IEnumerable<object?[]> filas)
        {
            using var dialogo = new SaveFileDialog
            {
                Title = "Exportar",
                Filter = FiltroExportar,
                FileName = $"{nombreSugerido} {DateTime.Now:yyyy-MM-dd}",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                AddExtension = true,
                OverwritePrompt = true,
            };
            if (dialogo.ShowDialog(dueño) != DialogResult.OK) return;
            try
            {
                InventarioArchivoService.Exportar(dialogo.FileName, hoja, encabezados, filas);
            }
            catch (IOException)
            {
                MessageBox.Show(dueño, "No se pudo guardar: el archivo está abierto en otro programa (por ejemplo, Excel). Ciérrelo e intente de nuevo.",
                    "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show(dueño, "No tiene permiso para guardar en esa carpeta. Elija otra, por ejemplo Documentos.",
                    "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OfrecerAbrir(dueño, dialogo.FileName, "Archivo guardado.");
        }

        public static void OfrecerAbrir(IWin32Window dueño, string ruta, string mensaje)
        {
            if (MessageBox.Show(dueño, $"{mensaje}\n\n{ruta}\n\n¿Desea abrirlo?", "Listo",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes) return;
            try
            {
                Process.Start(new ProcessStartInfo(ruta) { UseShellExecute = true });
            }
            catch (Exception)
            {
                MessageBox.Show(dueño, "No hay un programa para abrir este archivo. Ábralo desde la carpeta.", "Abrir",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>Guarda la plantilla de importación donde elija el usuario.</summary>
        public static void GuardarPlantilla(IWin32Window dueño)
        {
            using var dialogo = new SaveFileDialog
            {
                Title = "Guardar plantilla de inventario",
                Filter = "Libro de Excel (*.xlsx)|*.xlsx",
                FileName = "Plantilla inventario GBPColmado",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                OverwritePrompt = true,
            };
            if (dialogo.ShowDialog(dueño) != DialogResult.OK) return;
            try
            {
                InventarioArchivoService.CrearPlantilla(dialogo.FileName);
            }
            catch (IOException)
            {
                MessageBox.Show(dueño, "No se pudo guardar: el archivo está abierto en Excel. Ciérrelo e intente de nuevo.",
                    "Plantilla", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OfrecerAbrir(dueño, dialogo.FileName, "Plantilla guardada. Llénela en Excel y luego impórtela.");
        }
    }
}
