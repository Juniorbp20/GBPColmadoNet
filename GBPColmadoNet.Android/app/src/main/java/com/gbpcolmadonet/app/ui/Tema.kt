package com.gbpcolmadonet.app.ui

import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.lightColorScheme
import androidx.compose.runtime.Composable
import androidx.compose.ui.graphics.Color

// Los colores del programa de escritorio (Forms/Controles/Tema.cs).
object Colores {
    val Marca = Color(0xFF0D9488)
    val Verde = Color(0xFF16A34A)
    val Rojo = Color(0xFFDC2626)
    val Ambar = Color(0xFFD97706)
    val Fondo = Color(0xFFF1F5F9)
    val Texto = Color(0xFF0F172A)
    val TextoTenue = Color(0xFF64748B)
}

@Composable
fun TemaColmado(contenido: @Composable () -> Unit) {
    MaterialTheme(
        colorScheme = lightColorScheme(
            primary = Colores.Marca,
            onPrimary = Color.White,
            primaryContainer = Color(0xFFCCFBF1),
            onPrimaryContainer = Color(0xFF134E4A),
            secondary = Colores.Marca,
            background = Colores.Fondo,
            surface = Color.White,
            onSurface = Colores.Texto,
            onSurfaceVariant = Colores.TextoTenue,
            error = Colores.Rojo,
        ),
        content = contenido,
    )
}
