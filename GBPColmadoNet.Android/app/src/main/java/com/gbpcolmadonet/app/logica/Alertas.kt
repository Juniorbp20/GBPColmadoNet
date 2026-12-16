package com.gbpcolmadonet.app.logica

import com.gbpcolmadonet.app.datos.Producto

/** Lo que hay que reponer, para avisar al abrir la app. */
data class AlertaStock(val agotados: Int, val porPedir: Int) {
    val total get() = agotados + porPedir

    /** "3 productos agotados y 5 por pedir." */
    val texto: String get() = listOfNotNull(
        agotados.takeIf { it > 0 }?.let { if (it == 1) "1 producto agotado" else "$it productos agotados" },
        porPedir.takeIf { it > 0 }?.let { if (it == 1) "1 por pedir" else "$it por pedir" },
    ).joinToString(" y ").replaceFirstChar { it.uppercase() } + "."
}

/** null si no hace falta avisar. Agotado = sin existencia; por pedir = en su mínimo o debajo, pero con algo. */
fun alertaStock(porPedir: List<Producto>): AlertaStock? {
    val agotados = porPedir.count { it.stock.signum() <= 0 }
    val resto = porPedir.size - agotados
    return if (agotados + resto == 0) null else AlertaStock(agotados, resto)
}
