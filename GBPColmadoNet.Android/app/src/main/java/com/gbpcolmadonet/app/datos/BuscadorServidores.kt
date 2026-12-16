package com.gbpcolmadonet.app.datos

import android.content.Context
import android.net.ConnectivityManager
import android.net.NetworkCapabilities
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.async
import kotlinx.coroutines.awaitAll
import kotlinx.coroutines.coroutineScope
import kotlinx.coroutines.sync.Semaphore
import kotlinx.coroutines.sync.withPermit
import kotlinx.coroutines.withContext
import okhttp3.OkHttpClient
import okhttp3.Request
import java.net.Inet4Address
import java.util.concurrent.TimeUnit
import kotlin.coroutines.CoroutineContext

/** Un servidor de GBPColmadoNet que respondió en la red. */
data class ServidorEncontrado(val direccion: String, val equipo: String, val negocio: String?, val baseDeDatos: Boolean)

/**
 * Busca la API en la red Wi-Fi del teléfono: pregunta a cada dirección de la red local por
 * http://IP:5080/api/estado, de 48 en 48, y avisa de cada servidor apenas responde.
 * No hace falta configurar nada en la PC: el mismo puerto 5080 que ya usa la app.
 */
class BuscadorServidores(private val context: Context) {
    private val http = OkHttpClient.Builder()
        .connectTimeout(700, TimeUnit.MILLISECONDS)
        .readTimeout(2, TimeUnit.SECONDS)
        .callTimeout(3, TimeUnit.SECONDS)
        .build()

    /** La IP del teléfono en el Wi-Fi (o la red activa), y el tamaño de su red. null si no hay red local. */
    fun redLocal(): Pair<String, Int>? {
        val cm = context.getSystemService(ConnectivityManager::class.java) ?: return null
        val red = cm.activeNetwork ?: return null
        val enlace = cm.getLinkProperties(red) ?: return null
        val ipv4 = enlace.linkAddresses.firstOrNull { it.address is Inet4Address && !it.address.isLoopbackAddress } ?: return null
        val ip = ipv4.address.hostAddress ?: return null
        // Solo con datos móviles no hay PC del negocio que buscar (salvo en el emulador, que va por 10.0.2.x).
        val capacidades = cm.getNetworkCapabilities(red)
        val soloMoviles = capacidades != null && capacidades.hasTransport(NetworkCapabilities.TRANSPORT_CELLULAR) &&
            !capacidades.hasTransport(NetworkCapabilities.TRANSPORT_WIFI) && !capacidades.hasTransport(NetworkCapabilities.TRANSPORT_ETHERNET)
        if (soloMoviles && !ip.startsWith("10.0.2.")) return null
        return ip to ipv4.prefixLength
    }

    /** Busca en la red del teléfono. Devuelve cuántas direcciones probó (0 = no hay red local). */
    suspend fun buscar(alEncontrar: (ServidorEncontrado) -> Unit): Int {
        val (ip, prefijo) = redLocal() ?: return 0
        val candidatas = direccionesAProbar(ip, prefijo)
        buscarEn(candidatas, PUERTO, Dispatchers.Main, alEncontrar)
        return candidatas.size
    }

    /** Prueba esas direcciones, de 48 en 48; avisa en [avisarEn] de cada servidor que responde. */
    suspend fun buscarEn(hosts: List<String>, puerto: Int, avisarEn: CoroutineContext, alEncontrar: (ServidorEncontrado) -> Unit) {
        val turno = Semaphore(48)
        coroutineScope {
            hosts.map { host ->
                async(Dispatchers.IO) {
                    turno.withPermit { probar(host, puerto)?.let { withContext(avisarEn) { alEncontrar(it) } } }
                }
            }.awaitAll()
        }
    }

    private fun probar(host: String, puerto: Int): ServidorEncontrado? = try {
        val peticion = Request.Builder().url("http://$host:$puerto/api/estado").build()
        http.newCall(peticion).execute().use { r ->
            if (!r.isSuccessful && r.code != 503) return null
            val estado = ApiCliente.json.decodeFromString<EstadoServidor>(r.body.string())
            if (estado.servidor != "ok") return null
            val direccion = if (puerto == PUERTO) host else "$host:$puerto"
            ServidorEncontrado(direccion, estado.equipo.ifBlank { host }, estado.negocio?.takeIf { it.isNotBlank() }, estado.baseDeDatos)
        }
    } catch (e: Exception) {
        null // No es un servidor de GBPColmadoNet, o no hay nadie en esa dirección.
    }

    companion object {
        const val PUERTO = 5080

        /**
         * Las direcciones de la red del teléfono, sin la suya. Se limita a 254 (una red /24 alrededor
         * del teléfono) aunque la red sea más grande, para que la búsqueda dure segundos.
         * En el emulador de Android se agrega 10.0.2.2, que es la PC donde corre.
         */
        fun direccionesAProbar(ip: String, prefijo: Int): List<String> {
            val p = ip.split('.').mapNotNull { it.toIntOrNull() }
            if (p.size != 4) return emptyList()
            val propia = (p[0] shl 24) or (p[1] shl 16) or (p[2] shl 8) or p[3]
            val bits = prefijo.coerceIn(24, 30)
            val mascara = -1 shl (32 - bits)
            val red = propia and mascara
            val total = 1 shl (32 - bits)
            val lista = (1 until total - 1).map { red + it }.filter { it != propia }
                .map { "${(it ushr 24) and 255}.${(it ushr 16) and 255}.${(it ushr 8) and 255}.${it and 255}" }
            return if (ip.startsWith("10.0.2.")) listOf("10.0.2.2") + lista.filter { it != "10.0.2.2" } else lista
        }
    }
}
