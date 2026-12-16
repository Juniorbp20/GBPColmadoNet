package com.gbpcolmadonet.app.ui

import android.content.Context
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.heightIn
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.Card
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.google.mlkit.vision.codescanner.GmsBarcodeScanning
import java.math.BigDecimal

/** Lee un monto escrito por el usuario ("1,500.50" o "150,5"); null si no es un número. */
fun leerMonto(texto: String): BigDecimal? {
    val t = texto.trim().replace(" ", "")
    if (t.isEmpty()) return null
    // Con punto y coma a la vez, la coma es de miles; sola, es decimal.
    val normal = if (t.contains('.') && t.contains(',')) t.replace(",", "") else t.replace(',', '.')
    return normal.toBigDecimalOrNull()
}

/** Abre el lector de códigos de Google (no pide permiso de cámara). */
fun escanear(contexto: Context, alLeer: (String) -> Unit, alFallar: (String) -> Unit) {
    GmsBarcodeScanning.getClient(contexto).startScan()
        .addOnSuccessListener { c -> c.rawValue?.let(alLeer) }
        .addOnFailureListener { alFallar("No se pudo abrir la cámara: ${it.message}") }
}

/** Campo de búsqueda con botón opcional de escanear. */
@Composable
fun Buscador(texto: String, alCambiar: (String) -> Unit, sugerencia: String, vm: AppViewModel, alEscanear: ((String) -> Unit)? = null) {
    val contexto = LocalContext.current
    Row(Modifier.fillMaxWidth().padding(horizontal = 12.dp, vertical = 8.dp), verticalAlignment = Alignment.CenterVertically) {
        OutlinedTextField(
            value = texto, onValueChange = alCambiar, placeholder = { Text(sugerencia) },
            singleLine = true, modifier = Modifier.weight(1f),
        )
        if (alEscanear != null) {
            Spacer(Modifier.width(8.dp))
            OutlinedButton(onClick = { escanear(contexto, alEscanear) { vm.error = it } }, modifier = Modifier.heightIn(min = 56.dp)) {
                Text("Escanear")
            }
        }
    }
}

@Composable
fun Aviso(texto: String) = Text(texto, color = Colores.TextoTenue, modifier = Modifier.fillMaxWidth().padding(24.dp))

@Composable
fun Tarjeta(titulo: String, valor: String, detalle: String, color: Color, modifier: Modifier) {
    Card(shape = RoundedCornerShape(12.dp), modifier = modifier) {
        Column(Modifier.padding(14.dp)) {
            Text(titulo, color = Colores.TextoTenue, fontSize = 13.sp)
            Text(valor, fontSize = 20.sp, fontWeight = FontWeight.Bold, color = color)
            Text(detalle, color = Colores.TextoTenue, fontSize = 12.sp)
        }
    }
}

/** Fila de "etiqueta ........ valor" para totales. */
@Composable
fun Renglon(etiqueta: String, valor: String, fuerte: Boolean = false, color: Color = Colores.Texto) {
    Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween) {
        Text(etiqueta, fontWeight = if (fuerte) FontWeight.Bold else FontWeight.Normal, fontSize = if (fuerte) 17.sp else 14.sp)
        Text(valor, fontWeight = if (fuerte) FontWeight.Bold else FontWeight.Normal, fontSize = if (fuerte) 17.sp else 14.sp, color = color)
    }
}

/** Abre el menú de Android para mandar un texto por WhatsApp, SMS, correo… */
fun compartirTexto(contexto: Context, texto: String) {
    val envio = android.content.Intent(android.content.Intent.ACTION_SEND).setType("text/plain")
        .putExtra(android.content.Intent.EXTRA_TEXT, texto)
    contexto.startActivity(android.content.Intent.createChooser(envio, "Compartir"))
}

/** Abre un enlace (por ejemplo wa.me); si no hay app para abrirlo, devuelve false. */
fun abrirEnlace(contexto: Context, url: String): Boolean = try {
    contexto.startActivity(android.content.Intent(android.content.Intent.ACTION_VIEW, android.net.Uri.parse(url)))
    true
} catch (_: android.content.ActivityNotFoundException) {
    false
}
