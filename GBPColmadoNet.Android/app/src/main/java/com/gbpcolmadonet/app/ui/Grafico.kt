package com.gbpcolmadonet.app.ui

import androidx.compose.foundation.Canvas
import androidx.compose.foundation.gestures.detectTapGestures
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.Card
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.geometry.CornerRadius
import androidx.compose.ui.geometry.Offset
import androidx.compose.ui.geometry.Size
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.Path
import androidx.compose.ui.geometry.RoundRect
import androidx.compose.ui.input.pointer.pointerInput
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.gbpcolmadonet.app.logica.Barra
import com.gbpcolmadonet.app.logica.dinero

private val Rejilla = Color(0xFFE2E8F0)

/**
 * Gráfica de barras de una sola serie (lo vendido). Un solo color, barras finas con la punta redondeada
 * sobre la línea base; al tocar una barra se ve su detalle arriba (la mejor barra se muestra sin tocar).
 */
@Composable
fun GraficoBarras(titulo: String, barras: List<Barra>, vacio: String, mejor: String) {
    var elegida by remember(barras) { mutableStateOf<Int?>(null) }
    Card(shape = RoundedCornerShape(12.dp), modifier = Modifier.fillMaxWidth()) {
        Column(Modifier.padding(16.dp)) {
            Text(titulo, fontWeight = FontWeight.Bold)
            if (barras.isEmpty() || barras.all { it.valor.signum() == 0 }) {
                Text(vacio, color = Colores.TextoTenue, modifier = Modifier.padding(vertical = 8.dp))
                return@Column
            }
            val maximo = barras.maxOf { it.valor }
            val iMax = barras.indexOfFirst { it.valor == maximo }
            val i = elegida ?: iMax
            val b = barras[i]
            // El detalle va en los colores del texto; el color de la serie es solo para las barras.
            Text("${if (elegida == null) "$mejor: " else ""}RD$ ${b.valor.dinero()}", fontWeight = FontWeight.Bold, fontSize = 18.sp,
                color = Colores.Texto, modifier = Modifier.padding(top = 4.dp))
            Text(b.detalle + if (elegida == null) " · toque una barra para ver otra" else "", color = Colores.TextoTenue, fontSize = 12.sp)

            val tope = maximo.toFloat()
            Canvas(
                Modifier.fillMaxWidth().height(140.dp).padding(top = 10.dp)
                    // Toda la columna de la barra cuenta para tocarla, no solo la barra.
                    .pointerInput(barras) {
                        detectTapGestures { p ->
                            val n = (p.x / (size.width.toFloat() / barras.size)).toInt().coerceIn(0, barras.lastIndex)
                            elegida = if (elegida == n) null else n
                        }
                    },
            ) {
                val columna = size.width / barras.size
                val ancho = (columna - 2.dp.toPx()).coerceAtMost(28.dp.toPx()).coerceAtLeast(1f)
                val radio = 4.dp.toPx().coerceAtMost(ancho / 2)
                // Rejilla discreta: la mitad y el tope; la base un poco más marcada.
                listOf(0.5f, 1f).forEach { f ->
                    val y = size.height * (1 - f)
                    drawLine(Rejilla, Offset(0f, y), Offset(size.width, y), strokeWidth = 1.dp.toPx())
                }
                barras.forEachIndexed { k, barra ->
                    val alto = if (tope <= 0f) 0f else size.height * barra.valor.toFloat() / tope
                    if (alto <= 0f) return@forEachIndexed
                    val x = k * columna + (columna - ancho) / 2
                    val color = if (elegida == null || elegida == k) Colores.Marca else Colores.Marca.copy(alpha = 0.45f)
                    // Solo la punta redondeada; la base queda recta sobre la línea.
                    val r = radio.coerceAtMost(alto)
                    val path = Path().apply {
                        addRoundRect(RoundRect(x, size.height - alto, x + ancho, size.height,
                            topLeftCornerRadius = CornerRadius(r, r), topRightCornerRadius = CornerRadius(r, r),
                            bottomLeftCornerRadius = CornerRadius.Zero, bottomRightCornerRadius = CornerRadius.Zero))
                    }
                    drawPath(path, color)
                }
                drawLine(Colores.TextoTenue.copy(alpha = 0.6f), Offset(0f, size.height), Offset(size.width, size.height), strokeWidth = 1.dp.toPx())
            }
            // Etiquetas del eje: con muchas barras, una de cada tantas.
            val paso = when { barras.size <= 12 -> 1; barras.size <= 18 -> 2; else -> 5 }
            Row(Modifier.fillMaxWidth().padding(top = 4.dp)) {
                barras.forEachIndexed { k, barra ->
                    Text(if (k % paso == 0 || k == i) barra.eje else "", Modifier.weight(1f), textAlign = TextAlign.Center,
                        fontSize = 10.sp, maxLines = 1, softWrap = false,
                        color = if (k == i) Colores.Texto else Colores.TextoTenue,
                        fontWeight = if (k == i) FontWeight.Bold else FontWeight.Normal)
                }
            }
        }
    }
}
