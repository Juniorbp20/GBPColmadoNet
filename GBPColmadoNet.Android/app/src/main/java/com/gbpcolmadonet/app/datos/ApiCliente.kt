package com.gbpcolmadonet.app.datos

import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext
import kotlinx.serialization.json.Json
import okhttp3.HttpUrl
import okhttp3.HttpUrl.Companion.toHttpUrlOrNull
import okhttp3.MediaType.Companion.toMediaType
import okhttp3.OkHttpClient
import okhttp3.Request
import okhttp3.RequestBody.Companion.toRequestBody
import java.io.IOException
import java.util.concurrent.TimeUnit

/** Sin servidor, o el servidor sin base de datos: la app no puede seguir. */
class SinConexion(mensaje: String) : Exception(mensaje)

/** La sesión venció o el token no sirve: hay que iniciar sesión de nuevo. */
class SesionVencida : Exception("La sesión venció. Inicie sesión de nuevo.")

/** La API rechazó la operación (stock insuficiente, pago corto, sin permiso...). */
class Rechazo(mensaje: String) : Exception(mensaje)

/** Habla con GBPColmadoNet.Api. La app no guarda datos: todo viene del servidor. */
class ApiCliente(val base: HttpUrl) {
    var token: String? = null

    private val http = OkHttpClient.Builder()
        .connectTimeout(5, TimeUnit.SECONDS)
        .readTimeout(15, TimeUnit.SECONDS)
        .build()

    suspend fun estado(): EstadoServidor {
        val r = enviar(Request.Builder().url(url("api/estado")).build(), permitir503 = true)
        val estado = json.decodeFromString<EstadoServidor>(r)
        if (!estado.baseDeDatos) throw SinConexion("El servidor responde, pero no llega a la base de datos.")
        return estado
    }

    suspend fun login(usuario: String, contrasena: String): Sesion {
        val s = json.decodeFromString<Sesion>(post("api/auth/login", json.encodeToString(SolicitudLogin(usuario, contrasena)), login = true))
        token = s.token
        return s
    }

    suspend fun buscarProductos(texto: String): List<Producto> =
        json.decodeFromString(get(url("api/productos").newBuilder().addQueryParameter("buscar", texto).build()))

    /** null si no hay un producto activo con ese código. */
    suspend fun productoPorCodigo(codigo: String): Producto? = try {
        json.decodeFromString<Producto>(get(url("api/productos/codigo").newBuilder().addPathSegment(codigo.trim()).build()))
    } catch (e: NoEncontrado) {
        null
    }

    suspend fun clientes(texto: String = ""): List<Cliente> =
        json.decodeFromString(get(url("api/clientes").newBuilder().addQueryParameter("buscar", texto).build()))

    suspend fun vender(solicitud: SolicitudVenta): VentaRegistrada =
        json.decodeFromString(post("api/ventas", json.encodeToString(solicitud)))

    suspend fun panel(): Panel = json.decodeFromString(get(url("api/panel")))

    private class NoEncontrado : Exception()

    private fun url(ruta: String) = base.newBuilder().addPathSegments(ruta).build()

    private suspend fun get(url: HttpUrl) = enviar(Request.Builder().url(url).build())

    private suspend fun post(ruta: String, cuerpo: String, login: Boolean = false) =
        enviar(Request.Builder().url(url(ruta)).post(cuerpo.toRequestBody(JSON)).build(), login = login)

    private suspend fun enviar(peticion: Request, permitir503: Boolean = false, login: Boolean = false): String =
        withContext(Dispatchers.IO) {
            val conToken = token?.let { peticion.newBuilder().header("Authorization", "Bearer $it").build() } ?: peticion
            val respuesta = try {
                http.newCall(conToken).execute()
            } catch (e: IOException) {
                throw SinConexion("No se pudo conectar con el servidor ${base.host}:${base.port}.")
            }
            respuesta.use {
                val cuerpo = it.body.string()
                when {
                    it.isSuccessful || (permitir503 && it.code == 503) -> cuerpo
                    it.code == 401 && !login -> throw SesionVencida()
                    it.code == 403 -> throw Rechazo("Su usuario no tiene permiso para esto.")
                    it.code == 404 -> throw NoEncontrado()
                    it.code == 429 -> throw Rechazo("Demasiados intentos. Espere un minuto.")
                    it.code >= 500 -> throw SinConexion("El servidor tuvo un error (${it.code}).")
                    else -> throw Rechazo(motivo(cuerpo) ?: "El servidor rechazó la operación (${it.code}).")
                }
            }
        }

    private fun motivo(cuerpo: String) = runCatching { json.decodeFromString<Problema>(cuerpo).error }.getOrNull()

    companion object {
        val json = Json { ignoreUnknownKeys = true; explicitNulls = false; encodeDefaults = true }
        private val JSON = "application/json; charset=utf-8".toMediaType()

        /**
         * Convierte lo que escribe la persona ("192.168.1.10:5080", "https://colmado.com") en una dirección.
         * Sin esquema se asume http (red local); sin puerto, el 5080 de la API.
         */
        fun direccion(texto: String): HttpUrl? {
            var t = texto.trim().trimEnd('/')
            if (t.isEmpty()) return null
            if (!t.startsWith("http://") && !t.startsWith("https://")) {
                t = "http://$t"
                if (!Regex(":\\d+$").containsMatchIn(t.substringAfter("://").substringBefore('/'))) {
                    t = t.replaceFirst(Regex("^(http://[^/]+)"), "$1:5080")
                }
            }
            return "$t/".toHttpUrlOrNull()
        }
    }
}
