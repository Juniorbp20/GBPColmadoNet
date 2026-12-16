package com.gbpcolmadonet.app.ui

import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.heightIn
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.Button
import androidx.compose.material3.LinearProgressIndicator
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.gbpcolmadonet.app.datos.Actualizador

/** Aviso de versión nueva: descarga el APK de GitHub y abre el instalador de Android. */
@Composable
fun DialogoActualizacion(vm: AppViewModel) {
    val a = vm.actualizacion ?: return
    val contexto = LocalContext.current
    // Apenas termina la descarga se abre el instalador; Android pide al usuario confirmar.
    LaunchedEffect(vm.apkListo) { vm.apkListo?.let { Actualizador.instalar(contexto, it) } }

    val avance = vm.avanceDescarga
    AlertDialog(
        onDismissRequest = { if (avance == null) vm.posponerActualizacion() },
        title = { Text("Nueva versión ${a.version}") },
        text = {
            Column(verticalArrangement = Arrangement.spacedBy(8.dp)) {
                Text("Tiene la ${vm.versionApp}. Se recomienda actualizar; sus datos están en el servidor y no se pierden.")
                if (a.notas.isNotBlank()) {
                    Text(
                        a.notas.replace("**", ""), color = Colores.TextoTenue, fontSize = 13.sp,
                        modifier = Modifier.heightIn(max = 220.dp).verticalScroll(rememberScrollState()),
                    )
                }
                when {
                    avance != null -> {
                        Text("Descargando... ${(avance * 100).toInt()} %", fontWeight = FontWeight.Bold)
                        LinearProgressIndicator(progress = { avance }, modifier = Modifier.fillMaxWidth())
                    }
                    vm.apkListo != null -> Text(
                        "Descargada. Si Android lo pide, permita \"instalar apps desconocidas\" para GBP Colmado y toque Instalar.",
                        fontWeight = FontWeight.Bold,
                    )
                }
            }
        },
        confirmButton = {
            val apk = vm.apkListo
            when {
                avance != null -> {}
                apk != null -> Button(onClick = { Actualizador.instalar(contexto, apk) }) { Text("Instalar") }
                else -> Button(onClick = { vm.descargarActualizacion() }) { Text("Actualizar") }
            }
        },
        dismissButton = {
            if (avance == null) TextButton(onClick = { vm.posponerActualizacion() }) { Text("Más tarde") }
        },
    )
}
