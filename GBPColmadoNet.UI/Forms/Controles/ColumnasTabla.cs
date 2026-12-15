namespace GBPColmadoNet.UI.Forms.Controles
{
    /// <summary>Una columna visible de una tabla enlazada a datos.</summary>
    /// <param name="Propiedad">Nombre de la propiedad (o de la columna) enlazada.</param>
    /// <param name="Titulo">Texto del encabezado.</param>
    /// <param name="Peso">Ancho relativo cuando la tabla llena el espacio.</param>
    /// <param name="Formato">Formato .NET (N2, dd/MM/yyyy…). Los formatos numéricos se alinean a la derecha.</param>
    public sealed record ColumnaTabla(string Propiedad, string Titulo, float Peso = 100, string? Formato = null);

    public static class ColumnasTabla
    {
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<DataGridView, object> ConFormatoSiNo = new();

        /// <summary>
        /// Deja visibles solo las columnas indicadas, en ese orden, con su título, ancho y formato.
        /// Se puede llamar cada vez que cambia el DataSource (p. ej. desde DataBindingComplete).
        /// </summary>
        public static void Configurar(DataGridView tabla, params ColumnaTabla[] columnas)
        {
            // Los valores sí/no (p. ej. Activo) se muestran como "Sí"/"No" en vez de True/False.
            if (!ConFormatoSiNo.TryGetValue(tabla, out _))
            {
                ConFormatoSiNo.Add(tabla, new object());
                tabla.CellFormatting += (_, e) =>
                {
                    if (e.Value is bool b)
                    {
                        e.Value = b ? "Sí" : "No";
                        e.FormattingApplied = true;
                    }
                };
            }

            foreach (DataGridViewColumn col in tabla.Columns)
                col.Visible = false;

            int orden = 0;
            foreach (var c in columnas)
            {
                if (tabla.Columns[c.Propiedad] is not { } col) continue;

                col.Visible = true;
                col.DisplayIndex = orden++;
                col.HeaderText = c.Titulo;
                col.FillWeight = c.Peso;
                col.MinimumWidth = 48;

                if (c.Formato != null)
                {
                    col.DefaultCellStyle.Format = c.Formato;
                    if (EsNumerico(c.Formato))
                    {
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }
            }
        }

        /// <summary>Muestra en la etiqueta cuántas filas tiene la tabla cada vez que cambian sus datos.</summary>
        public static void MostrarConteo(DataGridView tabla, Label etiqueta, string singular, string plural)
        {
            void Actualizar() => etiqueta.Text = tabla.Rows.Count == 1 ? $"1 {singular}" : $"{tabla.Rows.Count:N0} {plural}";
            tabla.DataBindingComplete += (_, _) => Actualizar();
            tabla.RowsRemoved += (_, _) => Actualizar();
            Actualizar();
        }

        /// <summary>Doble clic (o Enter) en una fila ejecuta la acción, normalmente "Modificar".</summary>
        public static void AlActivarFila(DataGridView tabla, Action accion)
        {
            tabla.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) accion(); };
            tabla.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter || tabla.CurrentRow == null) return;
                e.SuppressKeyPress = true;
                accion();
            };
        }

        // "N2", "C", "P1"... o personalizados de números como "0.###" o "#,##0.00".
        private static bool EsNumerico(string formato) =>
            formato.Length > 0 && (("NnCcFfPp".Contains(formato[0]) && (formato.Length == 1 || char.IsDigit(formato[1]))) ||
                                   formato.All(c => c is '0' or '#' or '.' or ','));
    }
}
