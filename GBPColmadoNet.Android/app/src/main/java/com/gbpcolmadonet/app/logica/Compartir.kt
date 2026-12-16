package com.gbpcolmadonet.app.logica

import com.gbpcolmadonet.app.datos.CierreCaja
import com.gbpcolmadonet.app.datos.VentaDetalle
import java.math.BigDecimal

/** La factura en texto, para mandarla por WhatsApp o cualquier app (igual a la impresa, en corto). */
fun textoFactura(negocio: String?, v: VentaDetalle): String = buildString {
    appendLine("*${negocio?.takeIf { it.isNotBlank() } ?: "Cuadra POS"}*")
    appendLine("Factura No. ${v.ventaId.toString().padStart(6, '0')} · ${if (v.credito) "CRÉDITO" else "CONTADO"}")
    appendLine(fechaHora(v.fecha))
    if (v.cliente != "Consumidor final") appendLine("Cliente: ${v.cliente}")
    if (!v.ncf.isNullOrBlank()) {
        appendLine("${v.tipoComprobante ?: "Comprobante fiscal"}")
        appendLine("NCF: ${v.ncf}")
        fechaApi(v.ncfVence)?.let { appendLine("Válido hasta: ${it.toLocalDate().corta()}") }
        if (!v.rncCliente.isNullOrBlank()) appendLine("RNC cliente: ${v.rncCliente}")
        if (!v.razonSocial.isNullOrBlank()) appendLine("Razón social: ${v.razonSocial}")
    }
    appendLine()
    v.lineas.forEach { l ->
        appendLine(l.producto)
        appendLine("  ${l.cantidad.cantidad()} ${abreviatura(l.seVendePor)} x ${l.precio.dinero()} = ${l.importe.dinero()}")
    }
    appendLine()
    appendLine("Subtotal: ${v.subtotal.dinero()}")
    if (v.descuento.signum() > 0) appendLine("Descuento: -${v.descuento.dinero()}")
    appendLine("ITBIS: ${v.itbis.dinero()}")
    appendLine("*TOTAL: RD$ ${v.total.dinero()}*")
    appendLine()
    append("¡Gracias por su compra!")
}

/** El cuadre de caja en texto, para mandárselo al dueño por WhatsApp. */
fun textoCuadre(negocio: String?, c: CierreCaja): String = buildString {
    appendLine("*Cuadre de caja · ${negocio?.takeIf { it.isNotBlank() } ?: "Cuadra POS"}*")
    c.cajero?.let { appendLine("Cajero: $it") }
    appendLine("Abrió: ${fechaHora(c.apertura)}")
    if (c.cierre != null) appendLine("Cerró: ${fechaHora(c.cierre)}")
    appendLine()
    appendLine("Fondo inicial: RD$ ${c.montoInicial.dinero()}")
    appendLine("Ventas en efectivo: RD$ ${c.ventasEfectivo.dinero()}")
    appendLine("Abonos de fiao: RD$ ${c.abonos.dinero()}")
    appendLine("Ventas a crédito: RD$ ${c.ventasCredito.dinero()} (no entra efectivo)")
    appendLine()
    appendLine("Debía haber: RD$ ${c.esperado.dinero()}")
    c.entregado?.let { appendLine("Entregó: RD$ ${it.dinero()}") }
    val d = c.diferencia ?: return@buildString
    append(when {
        d.signum() == 0 -> "*Cuadró exacto* ✅"
        d.signum() > 0 -> "*Sobrante: RD$ ${d.dinero()}*"
        else -> "*Faltante: RD$ ${d.negate().dinero()}* ⚠️"
    })
}

/** Mensaje amable para recordar lo que debe un cliente. */
fun recordatorioFiao(negocio: String?, cliente: String, balance: BigDecimal): String {
    val nombre = cliente.trim().substringBefore(' ')
    val donde = negocio?.takeIf { it.isNotBlank() }?.let { " en $it" } ?: ""
    return "Hola $nombre, le saludamos$donde. Le recordamos que tiene un balance pendiente de RD$ ${balance.dinero()}. " +
        "Puede pasar a abonar cuando guste. ¡Gracias!"
}

/**
 * Enlace de WhatsApp a un teléfono dominicano: "809-555-1234" → https://wa.me/18095551234?text=...
 * null si el número no sirve.
 */
fun enlaceWhatsApp(telefono: String?, texto: String): String? {
    val digitos = telefono?.filter(Char::isDigit) ?: return null
    val numero = when {
        digitos.length == 10 -> "1$digitos"        // 809/829/849 sin el 1
        digitos.length == 11 && digitos.startsWith("1") -> digitos
        digitos.length in 12..15 -> digitos         // ya trae el código de otro país
        else -> return null
    }
    return "https://wa.me/$numero?text=" + java.net.URLEncoder.encode(texto, "UTF-8").replace("+", "%20")
}
