using GBPColmadoNet.Data.Models;

namespace GBPColmadoNet.UI.Forms.Controles
{
    /// <summary>Ayudas de pantalla para la unidad de venta de un producto.</summary>
    public static class UnidadUI
    {
        /// <summary>"por unidad", "por paquete de 12", "por libra"…</summary>
        public static string Por(string? unidad, int? unidadesPorPaquete = null) =>
            unidad == UnidadVenta.Paquete && unidadesPorPaquete > 0
                ? $"por paquete de {unidadesPorPaquete}"
                : $"por {(unidad ?? UnidadVenta.Unidad).ToLower()}";

        /// <summary>Decimales y paso del campo de cantidad: 0.25 para peso, 1 para lo demás.</summary>
        public static void AjustarCantidad(NumericUpDown campo, string? unidad)
        {
            bool peso = UnidadVenta.EsPorPeso(unidad);
            campo.DecimalPlaces = UnidadVenta.Decimales(unidad);
            campo.Increment = peso ? 0.25m : 1m;
            if (campo.Minimum > 0) campo.Minimum = peso ? 0.01m : 1m;
            if (!peso) campo.Value = Math.Max(campo.Minimum, decimal.Round(campo.Value));
        }

        /// <summary>Llena "Producto suelto" con los productos que no son paquete (sin el propio producto).</summary>
        public static void CargarSueltos(ComboBox combo, IEnumerable<Producto> productos, int? excluirId, int? seleccionado)
        {
            combo.DisplayMember = nameof(Producto.Nombre);
            combo.ValueMember = nameof(Producto.ProductoId);
            combo.DataSource = productos
                .Where(p => p.UnidadVenta != UnidadVenta.Paquete && p.ProductoId != excluirId)
                .OrderBy(p => p.Nombre)
                .ToList();
            if (seleccionado is int id) combo.SelectedValue = id;
            else { combo.SelectedIndex = -1; combo.Text = ""; }
        }

        /// <summary>El producto suelto elegido; null si no hay o si lo escrito no está en la lista.</summary>
        public static int? SueltoElegido(ComboBox combo) =>
            combo.SelectedItem is Producto p && p.Nombre == combo.Text.Trim() ? p.ProductoId : null;

        /// <summary>Activa "Producto suelto" solo en paquetes y pone la unidad al stock mínimo.</summary>
        public static void AjustarPaqueteYMinimo(string unidad, ComboBox sueltos, Label lblSueltos, NumericUpDown minimo, Label lblMinimo)
        {
            bool paquete = unidad == UnidadVenta.Paquete;
            sueltos.Enabled = paquete;
            lblSueltos.Enabled = paquete;
            if (!paquete) { sueltos.SelectedIndex = -1; sueltos.Text = ""; }
            lblMinimo.Text = $"Stock mínimo ({UnidadVenta.Abreviatura(unidad)})";
            AjustarCantidad(minimo, unidad);
        }

        /// <summary>
        /// Prepara "Se vende por" y "Unidades que trae el paquete" en Nuevo/Modificar producto.
        /// <paramref name="alCambiar"/> se llama con la unidad elegida.
        /// </summary>
        public static void ConfigurarSelector(ComboBox unidad, NumericUpDown porPaquete, Label lblPorPaquete, Action<string> alCambiar)
        {
            unidad.Items.Clear();
            unidad.Items.AddRange(UnidadVenta.Todas);
            unidad.SelectedIndexChanged += (_, _) =>
            {
                string u = unidad.SelectedItem as string ?? UnidadVenta.Unidad;
                bool paquete = u == UnidadVenta.Paquete;
                porPaquete.Enabled = paquete;
                lblPorPaquete.Enabled = paquete;
                if (!paquete) porPaquete.Value = 0;
                else if (porPaquete.Value < 2) porPaquete.Value = 12;
                alCambiar(u);
            };
            unidad.SelectedItem = UnidadVenta.Unidad;
        }
    }
}
