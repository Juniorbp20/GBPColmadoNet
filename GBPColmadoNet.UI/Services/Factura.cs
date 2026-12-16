using GBPColmadoNet.Data.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GBPColmadoNet.UI.Services
{
    /// <summary>Lo que el cajero cobró en el momento (no se guarda en la venta, por eso solo sale al vender).</summary>
    public sealed record PagoFactura(decimal Recibido, decimal Cambio);

    /// <summary>Totales de una venta tal como se cobraron.</summary>
    public sealed record TotalesFactura(decimal Subtotal, decimal Descuento, decimal Itbis, decimal Total, int Articulos);

    /// <summary>
    /// Factura (ticket) de una venta en PDF, la misma al vender y al reimprimir desde el historial.
    /// </summary>
    public static class Factura
    {
        /// <summary>Ancho del papel térmico: 80 mm (área de impresión ~75 mm).</summary>
        public const float AnchoMm = 75;

        /// <summary>
        /// Recalcula los totales desde las líneas igual que VentasService al cobrar:
        /// subtotal sin ITBIS, ITBIS y total redondeados a centavos, y el descuento como la diferencia guardada.
        /// </summary>
        public static TotalesFactura Calcular(Venta venta)
        {
            decimal subtotalExacto = venta.VentasDetalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            decimal itbisExacto = venta.VentasDetalles.Sum(d => d.Cantidad * d.PrecioUnitario * (d.TasaItbis / 100m));
            decimal subtotal = Redondear(subtotalExacto);
            decimal descuento = Math.Max(0, subtotal - venta.TotalNeto);
            decimal total = Redondear(subtotalExacto + itbisExacto) - descuento;
            int articulos = venta.VentasDetalles.Count;
            return new TotalesFactura(subtotal, descuento, venta.TotalItbis, total, articulos);
        }

        public static Document Crear(ConfiguracionesNegocio? config, Venta venta, PagoFactura? pago = null, byte[]? logo = null)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            var t = Calcular(venta);
            var credito = venta.CuentasPorCobrars.FirstOrDefault();

            return Document.Create(container => container.Page(page =>
            {
                page.ContinuousSize(AnchoMm, Unit.Millimetre);
                page.Margin(4, Unit.Millimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily(Fonts.Arial));

                page.Content().Column(col =>
                {
                    col.Spacing(1);

                    // Encabezado del negocio
                    if (logo is { Length: > 0 })
                        col.Item().AlignCenter().Height(40).Image(logo).FitHeight();
                    col.Item().AlignCenter().Text(Texto(config?.NombreComercial, "Mi Negocio")).Bold().FontSize(12);
                    Linea(col, config?.Descripcion, centrada: true, tenue: true);
                    Linea(col, config?.Direccion, centrada: true);
                    Linea(col, config?.CiudadProvincia, centrada: true);
                    Linea(col, Con("Tel: ", config?.Telefono), centrada: true);
                    Linea(col, config?.Correo, centrada: true);
                    Linea(col, Con("RNC: ", config?.Rnc), centrada: true);

                    Separador(col);
                    col.Item().AlignCenter().Text(credito != null ? "FACTURA A CRÉDITO" : "FACTURA DE CONTADO").Bold();
                    Par(col, "Factura #:", venta.VentaId.ToString("D6"));
                    Par(col, "Fecha:", venta.Fecha?.ToString("dd/MM/yyyy hh:mm tt") ?? "");
                    if (venta.Usuario != null) Par(col, "Cajero:", venta.Usuario.Username);
                    Par(col, "Cliente:", venta.Cliente?.Nombre ?? "Consumidor final");
                    if (!string.IsNullOrWhiteSpace(venta.Cliente?.Telefono)) Par(col, "Tel. cliente:", venta.Cliente!.Telefono!);
                    foreach (var (etiqueta, valor) in DatosFiscales(venta))
                        Par(col, etiqueta, valor);

                    Separador(col);

                    // Productos: el nombre en su línea y debajo cantidad x precio, ITBIS e importe.
                    col.Item().Table(tabla =>
                    {
                        tabla.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(3); // Cant. x precio
                            c.RelativeColumn(1.3f); // ITBIS %
                            c.RelativeColumn(2); // Importe
                        });
                        tabla.Header(h =>
                        {
                            h.Cell().Text("Cant. x Precio").Bold();
                            h.Cell().AlignCenter().Text("ITBIS").Bold();
                            h.Cell().AlignRight().Text("Importe").Bold();
                        });
                        foreach (var d in venta.VentasDetalles)
                        {
                            var unidad = UnidadVenta.Abreviatura(d.Producto?.UnidadVenta);
                            int decimales = UnidadVenta.Decimales(d.Producto?.UnidadVenta);
                            tabla.Cell().ColumnSpan(3).PaddingTop(2).Text(d.Producto?.Nombre ?? $"Producto {d.ProductoId}");
                            tabla.Cell().Text($"{d.Cantidad.ToString(decimales == 0 ? "0.##" : "0.00")} {unidad} x {d.PrecioUnitario:N2}");
                            tabla.Cell().AlignCenter().Text(d.TasaItbis > 0 ? $"{d.TasaItbis:0.##}%" : "Exento");
                            tabla.Cell().AlignRight().Text((d.Cantidad * d.PrecioUnitario).ToString("N2"));
                        }
                    });

                    Separador(col);
                    Par(col, $"Subtotal ({t.Articulos} art.):", Dinero(t.Subtotal));
                    if (t.Descuento > 0) Par(col, "Descuento:", "-" + Dinero(t.Descuento));
                    Par(col, "ITBIS:", Dinero(t.Itbis));
                    col.Item().Row(r =>
                    {
                        r.RelativeItem().Text("TOTAL:").Bold().FontSize(12);
                        r.AutoItem().Text(Dinero(t.Total)).Bold().FontSize(12);
                    });

                    Separador(col);
                    if (credito != null)
                    {
                        Par(col, "Forma de pago:", "Crédito");
                        decimal abono = Math.Max(0, t.Total - credito.MontoDeuda);
                        if (abono > 0) Par(col, "Abono inicial:", Dinero(abono));
                        Par(col, "Pendiente a crédito:", Dinero(credito.MontoDeuda));
                    }
                    else
                    {
                        Par(col, "Forma de pago:", "Efectivo");
                        if (pago != null)
                        {
                            Par(col, "Recibido:", Dinero(pago.Recibido));
                            Par(col, "Cambio:", Dinero(pago.Cambio));
                        }
                    }

                    Separador(col);
                    col.Item().AlignCenter().Text(Texto(config?.MensajeTicket, "¡Gracias por su compra!"));
                    if (pago == null)
                        col.Item().AlignCenter().Text($"Reimpresión: {DateTime.Now:dd/MM/yyyy hh:mm tt}").FontSize(7).FontColor(Colors.Grey.Darken1);
                });
            }));
        }

        /// <summary>Las líneas del comprobante fiscal (NCF) que pide la DGII; vacío si la venta no lleva comprobante.</summary>
        public static IReadOnlyList<(string Etiqueta, string Valor)> DatosFiscales(Venta venta)
        {
            if (string.IsNullOrWhiteSpace(venta.Ncf)) return [];
            var lineas = new List<(string, string)>
            {
                ("Comprobante:", TiposNcf.Nombre(venta.Ncf[..3])),
                ("NCF:", venta.Ncf),
            };
            if (venta.NcfVence.HasValue) lineas.Add(("Válido hasta:", venta.NcfVence.Value.ToString("dd/MM/yyyy")));
            if (!string.IsNullOrWhiteSpace(venta.RncCliente)) lineas.Add(("RNC cliente:", venta.RncCliente));
            if (!string.IsNullOrWhiteSpace(venta.RazonSocial)) lineas.Add(("Razón social:", venta.RazonSocial));
            return lineas;
        }

        /// <summary>Genera el PDF en la carpeta temporal y devuelve su ruta.</summary>
        public static string GuardarPdf(ConfiguracionesNegocio? config, Venta venta, PagoFactura? pago = null, byte[]? logo = null)
        {
            string ruta = Path.Combine(Path.GetTempPath(), $"Factura_{venta.VentaId}_{DateTime.Now:yyyyMMddHHmmss}.pdf");
            Crear(config, venta, pago, logo).GeneratePdf(ruta);
            return ruta;
        }

        private static decimal Redondear(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);
        private static string Dinero(decimal v) => $"RD$ {v:N2}";
        private static string Texto(string? v, string siVacio) => string.IsNullOrWhiteSpace(v) ? siVacio : v.Trim();
        private static string? Con(string prefijo, string? v) => string.IsNullOrWhiteSpace(v) ? null : prefijo + v.Trim();

        private static void Linea(ColumnDescriptor col, string? texto, bool centrada = false, bool tenue = false)
        {
            if (string.IsNullOrWhiteSpace(texto)) return;
            var item = centrada ? col.Item().AlignCenter() : col.Item();
            var t = item.Text(texto.Trim());
            if (tenue) t.FontSize(8).FontColor(Colors.Grey.Darken2);
        }

        private static void Par(ColumnDescriptor col, string etiqueta, string valor) =>
            col.Item().Row(r =>
            {
                r.RelativeItem().Text(etiqueta);
                r.AutoItem().AlignRight().Text(valor);
            });

        private static void Separador(ColumnDescriptor col) =>
            col.Item().PaddingVertical(3).LineHorizontal(0.7f).LineColor(Colors.Grey.Medium);
    }
}
