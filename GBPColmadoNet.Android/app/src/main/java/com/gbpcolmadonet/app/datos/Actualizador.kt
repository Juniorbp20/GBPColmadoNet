package com.gbpcolmadonet.app.datos

import android.content.Context
import android.content.Intent
import android.net.Uri
import android.provider.Settings
import androidx.core.content.FileProvider
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.ensureActive
import kotlinx.coroutines.withContext
import kotlinx.serialization.SerialName
import kotlinx.serialization.Serializable
import kotlinx.serialization.json.Json
import okhttp3.OkHttpClient
import okhttp3.Request
import java.io.File
import java.util.concurrent.TimeUnit
import kotlin.coroutines.coroutineContext

/** Una versión de la app publicada en GitHub más nueva que la instalada. */
data class Actualizacion(val version: String, val notas: String, val urlApk: String, val tamano: Long)

/**
 * Busca en los Releases de GitHub (etiquetas android-v*) si hay una versión más nueva de la app,
 * la descarga y abre el instalador de Android. Android siempre pide al usuario confirmar la instalación.
 */
class Actualizador(
    private val context: Context,
    private val urlReleases: String = URL_RELEASES,
) {
    private val http = OkHttpClient.Builder()
        .connectTimeout(10, TimeUnit.SECONDS)
        .readTimeout(30, TimeUnit.SECONDS)
        .build()

    /** La versión instalada (versionName del APK). */
    val versionActual: String by lazy {
        context.packageManager.getPackageInfo(context.packageName, 0).versionName ?: "0"
    }

    /** null si no hay nada nuevo. Lanza excepción si no hay internet o GitHub no responde. */
    suspend fun buscar(): Actualizacion? = withContext(Dispatchers.IO) {
        val pedido = Request.Builder().url(urlReleases).header("Accept", "application/vnd.github+json").build()
        http.newCall(pedido).execute().use { r ->
            if (!r.isSuccessful) error("GitHub respondió ${r.code}")
            elegir(r.body.string(), versionActual)
        }
    }

    /** Descarga el APK a la caché de la app, avisando el avance (0..1). */
    suspend fun descargar(a: Actualizacion, avance: (Float) -> Unit): File = withContext(Dispatchers.IO) {
        val carpeta = File(context.cacheDir, "actualizacion").apply { deleteRecursively(); mkdirs() }
        val destino = File(carpeta, "GBPColmado-${a.version}.apk")
        http.newCall(Request.Builder().url(a.urlApk).build()).execute().use { r ->
            if (!r.isSuccessful) error("No se pudo descargar la actualización (${r.code}).")
            val total = r.body.contentLength().takeIf { it > 0 } ?: a.tamano
            r.body.byteStream().use { entrada ->
                destino.outputStream().use { salida ->
                    val bufer = ByteArray(64 * 1024)
                    var leidos = 0L
                    while (true) {
                        coroutineContext.ensureActive()
                        val n = entrada.read(bufer)
                        if (n < 0) break
                        salida.write(bufer, 0, n)
                        leidos += n
                        if (total > 0) avance((leidos.toFloat() / total).coerceAtMost(1f))
                    }
                }
            }
        }
        destino
    }

    companion object {
        const val URL_RELEASES = "https://api.github.com/repos/Juniorbp20/GBPColmadoNet/releases?per_page=30"
        private const val PREFIJO = "android-v"
        private val json = Json { ignoreUnknownKeys = true }

        /** De la lista de Releases, la versión Android publicada más nueva, si supera a [actual]. */
        fun elegir(respuesta: String, actual: String): Actualizacion? =
            json.decodeFromString<List<ReleaseGitHub>>(respuesta)
                .asSequence()
                .filter { !it.draft && !it.prerelease && it.tag.startsWith(PREFIJO) }
                .mapNotNull { r ->
                    val apk = r.assets.firstOrNull { it.name.endsWith(".apk", ignoreCase = true) } ?: return@mapNotNull null
                    Actualizacion(r.tag.removePrefix(PREFIJO), r.body.orEmpty().trim(), apk.url, apk.size)
                }
                .filter { esMasNueva(it.version, actual) }
                .maxWithOrNull { a, b -> comparar(a.version, b.version) }

        /** "1.2.0" > "1.1.10" > "1.1.9"; se ignora lo que no sea número ("1.1.1-beta" cuenta como 1.1.1). */
        fun esMasNueva(candidata: String, actual: String): Boolean = comparar(candidata, actual) > 0

        private fun comparar(a: String, b: String): Int {
            val x = partes(a); val y = partes(b)
            for (i in 0 until maxOf(x.size, y.size)) {
                val d = x.getOrElse(i) { 0 }.compareTo(y.getOrElse(i) { 0 })
                if (d != 0) return d
            }
            return 0
        }

        private fun partes(v: String) = v.trim().removePrefix("v").split('.')
            .map { p -> p.takeWhile { it.isDigit() }.toIntOrNull() ?: 0 }

        /** Abre el instalador de Android con el APK descargado (si falta, primero el permiso de "apps desconocidas"). */
        fun instalar(context: Context, apk: File) {
            if (!context.packageManager.canRequestPackageInstalls()) {
                context.startActivity(
                    Intent(Settings.ACTION_MANAGE_UNKNOWN_APP_SOURCES, Uri.parse("package:${context.packageName}"))
                        .addFlags(Intent.FLAG_ACTIVITY_NEW_TASK)
                )
                return
            }
            val uri = FileProvider.getUriForFile(context, "${context.packageName}.archivos", apk)
            context.startActivity(
                Intent(Intent.ACTION_VIEW).setDataAndType(uri, "application/vnd.android.package-archive")
                    .addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION or Intent.FLAG_ACTIVITY_NEW_TASK)
            )
        }
    }
}

@Serializable
private data class ReleaseGitHub(
    @SerialName("tag_name") val tag: String,
    val draft: Boolean = false,
    val prerelease: Boolean = false,
    val body: String? = null,
    val assets: List<ArchivoGitHub> = emptyList(),
)

@Serializable
private data class ArchivoGitHub(
    val name: String,
    @SerialName("browser_download_url") val url: String,
    val size: Long = 0,
)
