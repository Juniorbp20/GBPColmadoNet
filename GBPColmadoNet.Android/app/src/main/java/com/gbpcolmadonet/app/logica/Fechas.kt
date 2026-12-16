package com.gbpcolmadonet.app.logica

import java.time.LocalDate
import java.time.LocalDateTime
import java.time.format.DateTimeFormatter
import java.util.Locale

// La API manda las fechas como "2026-12-16T15:04:05.123" (a veces con zona: "-04:00").
// Se usa la hora tal como la guardó la PC del negocio.

private val ES = Locale.forLanguageTag("es-DO")
private val FECHA = DateTimeFormatter.ofPattern("dd/MM/yyyy", ES)
private val HORA = DateTimeFormatter.ofPattern("h:mm a", ES)

fun fechaApi(texto: String?): LocalDateTime? =
    texto?.takeIf { it.length >= 19 }?.let { runCatching { LocalDateTime.parse(it.substring(0, 19)) }.getOrNull() }

/** "16/12/2026" */
fun LocalDate.corta(): String = format(FECHA)

/** "16/12/2026 3:04 p. m." o "" si no hay fecha. */
fun fechaHora(texto: String?): String = fechaApi(texto)?.let { "${it.toLocalDate().corta()} ${it.format(HORA)}" } ?: ""

/** "3:04 p. m." */
fun hora(texto: String?): String = fechaApi(texto)?.format(HORA) ?: ""

/** Hoy, "Hace 3 días", "Hace 2 meses": cuánto lleva una deuda. */
fun antiguedad(texto: String?, hoy: LocalDate = LocalDate.now()): String {
    val f = fechaApi(texto)?.toLocalDate() ?: return ""
    val dias = java.time.temporal.ChronoUnit.DAYS.between(f, hoy)
    return when {
        dias <= 0 -> "Hoy"
        dias == 1L -> "Ayer"
        dias < 30 -> "Hace $dias días"
        dias < 60 -> "Hace 1 mes"
        else -> "Hace ${dias / 30} meses"
    }
}

/** Períodos de los reportes del administrador. */
enum class Periodo(val titulo: String) {
    HOY("Hoy"), SIETE_DIAS("7 días"), MES("Este mes");

    fun desde(hoy: LocalDate = LocalDate.now()): LocalDate = when (this) {
        HOY -> hoy
        SIETE_DIAS -> hoy.minusDays(6)
        MES -> hoy.withDayOfMonth(1)
    }
}
