package com.gbpcolmadonet.app.logica

import com.gbpcolmadonet.app.datos.Producto
import java.math.BigDecimal
import java.math.RoundingMode

// Mismas cuentas que el programa de escritorio (VentaPorPeso.cs y VentasService.cs).
// El servidor vuelve a calcular todo al cobrar: esto es solo lo que ve el cajero.

private val CIEN = BigDecimal(100)

fun BigDecimal.centavos(): BigDecimal = setScale(2, RoundingMode.HALF_UP)

/** "1,234.50" */
fun BigDecimal.dinero(): String = "%,.2f".format(centavos())

/** "1.5", "0.229", "2": sin ceros de más. */
fun BigDecimal.cantidad(): String = stripTrailingZeros().let { if (it.scale() < 0) it.setScale(0) else it }.toPlainString()

fun abreviatura(unidad: String) = when (unidad) {
    "Paquete" -> "paq"
    "Libra" -> "lb"
    "Onza" -> "oz"
    else -> "und"
}

object VentaPorPeso {
    const val DECIMALES = 3

    /** Lo que paga el cliente por esa cantidad, con ITBIS, a centavos. */
    fun importe(cantidad: BigDecimal, p: Producto): BigDecimal = (cantidad * p.precio * (BigDecimal.ONE + p.tasaItbis.divide(CIEN))).centavos()

    /** Cantidad que corresponde a un monto con ITBIS ("50 pesos de queso"), en milésimas; 0 si no se puede. */
    fun cantidadPorMonto(monto: BigDecimal, p: Producto): BigDecimal {
        val final = p.precio * (BigDecimal.ONE + p.tasaItbis.divide(CIEN))
        if (monto.signum() <= 0 || final.signum() <= 0) return BigDecimal.ZERO
        return monto.divide(final, DECIMALES, RoundingMode.HALF_UP)
    }

    fun rapidas(unidad: String): List<BigDecimal> = when (unidad) {
        "Libra" -> listOf("0.25", "0.5", "0.75", "1", "1.5", "2")
        "Onza" -> listOf("1", "2", "4", "8", "16")
        else -> emptyList()
    }.map(::BigDecimal)

    fun fraccion(c: BigDecimal): String {
        val entero = c.setScale(0, RoundingMode.FLOOR)
        val resto = when ((c - entero).stripTrailingZeros().toPlainString()) {
            "0.25" -> "¼"; "0.5" -> "½"; "0.75" -> "¾"; "0" -> ""
            else -> return c.cantidad()
        }
        return if (entero.signum() == 0) resto else entero.toPlainString() + resto
    }
}

/** Valida la cantidad como el servidor: mayor que 0, y entera si no se vende por peso. */
fun errorCantidad(p: Producto, cantidad: BigDecimal?): String? = when {
    cantidad == null || cantidad.signum() <= 0 -> "Escriba una cantidad mayor que 0."
    !p.porPeso && cantidad.stripTrailingZeros().scale() > 0 -> "\"${p.nombre}\" se vende por ${p.seVendePor.lowercase()}: la cantidad debe ser entera."
    p.porPeso && cantidad.stripTrailingZeros().scale() > VentaPorPeso.DECIMALES -> "Use como máximo 3 decimales."
    else -> null
}

data class LineaCarrito(val producto: Producto, val cantidad: BigDecimal) {
    val subtotal: BigDecimal get() = producto.precio * cantidad
    val itbis: BigDecimal get() = (subtotal * producto.tasaItbis).divide(CIEN)
    val total: BigDecimal get() = (subtotal + itbis).centavos()
}

/** El carrito de la venta. Inmutable: cada cambio devuelve uno nuevo (cómodo para Compose). */
data class Carrito(val lineas: List<LineaCarrito> = emptyList()) {
    val vacio get() = lineas.isEmpty()
    val subtotal: BigDecimal get() = lineas.fold(BigDecimal.ZERO) { a, l -> a + l.subtotal }.centavos()
    val itbis: BigDecimal get() = lineas.fold(BigDecimal.ZERO) { a, l -> a + l.itbis }.centavos()
    /** Igual que el servidor: redondea la suma exacta, no la suma de líneas redondeadas. */
    val total: BigDecimal get() = lineas.fold(BigDecimal.ZERO) { a, l -> a + l.subtotal + l.itbis }.centavos()

    /** Cuánto de ese producto ya hay en el carrito (para no pasarse del stock). */
    fun cantidadDe(productoId: Int): BigDecimal =
        lineas.filter { it.producto.productoId == productoId }.fold(BigDecimal.ZERO) { a, l -> a + l.cantidad }

    /** Agrega; si el producto ya está, suma la cantidad en la misma línea. */
    fun agregar(p: Producto, cantidad: BigDecimal): Carrito {
        val i = lineas.indexOfFirst { it.producto.productoId == p.productoId }
        return if (i < 0) Carrito(lineas + LineaCarrito(p, cantidad))
        else Carrito(lineas.mapIndexed { j, l -> if (j == i) l.copy(cantidad = l.cantidad + cantidad) else l })
    }

    fun quitar(indice: Int) = Carrito(lineas.filterIndexed { i, _ -> i != indice })
}
