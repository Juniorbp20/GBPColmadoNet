package com.gbpcolmadonet.app.logica

import com.gbpcolmadonet.app.datos.FilaDia
import com.gbpcolmadonet.app.datos.FilaHora
import java.math.BigDecimal

/** Una barra de la gráfica: su etiqueta corta en el eje, la larga al tocarla, y el valor. */
data class Barra(val eje: String, val detalle: String, val valor: BigDecimal, val ventas: Int)

private val DIAS = listOf("lu", "ma", "mi", "ju", "vi", "sá", "do")

/** Ventas por día: con pocas barras se pone el día de la semana; con muchas, el número del día. */
fun barrasPorDia(filas: List<FilaDia>): List<Barra> = filas.mapNotNull { f ->
    val d = runCatching { java.time.LocalDate.parse(f.dia.take(10)) }.getOrNull() ?: return@mapNotNull null
    val eje = if (filas.size <= 7) DIAS[d.dayOfWeek.value - 1] else d.dayOfMonth.toString()
    Barra(eje, "${d.corta()} · ${f.ventas} ventas", f.vendido, f.ventas)
}

/** "8a", "12p", "3p" */
fun horaCorta(h: Int): String = when {
    h == 0 -> "12a"
    h < 12 -> "${h}a"
    h == 12 -> "12p"
    else -> "${h - 12}p"
}

/**
 * Ventas por hora, solo de la primera a la última hora con ventas (un colmado no vende a las 3 de la mañana),
 * con al menos 8 horas para que la gráfica no quede de dos barras.
 */
fun barrasPorHora(filas: List<FilaHora>): List<Barra> {
    val conVentas = filas.filter { it.ventas > 0 }.map { it.hora }
    if (conVentas.isEmpty()) return emptyList()
    var desde = conVentas.min()
    var hasta = conVentas.max()
    while (hasta - desde < 7) { if (desde > 0) desde-- ; if (hasta - desde < 7 && hasta < 23) hasta++ }
    val porHora = filas.associateBy { it.hora }
    return (desde..hasta).map { h ->
        val f = porHora[h]
        Barra(horaCorta(h), "${horaCorta(h)} a ${horaCorta((h + 1) % 24)} · ${f?.ventas ?: 0} ventas", f?.vendido ?: BigDecimal.ZERO, f?.ventas ?: 0)
    }
}
