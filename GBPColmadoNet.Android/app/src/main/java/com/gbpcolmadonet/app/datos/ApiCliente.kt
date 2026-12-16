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
open class Rechazo(mensaje: String) : Exception(mensaje)

/** 404: no existe, o el programa de la PC es más viejo que la app y no tiene esa función. */
class NoEncontrado(mensaje: String?) : Rechazo(mensaje ?: "El servidor no tiene esta función. Actualice Cuadra POS en la PC.")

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

    // ---------- Inventario ----------

    suspend fun porPedir(): List<Producto> = json.decodeFromString(get(url("api/productos/por-pedir")))

    // ---------- Fiao ----------

    suspend fun deudores(texto: String = ""): List<ClienteConDeuda> =
        json.decodeFromString(get(url("api/fiao").newBuilder().addQueryParameter("buscar", texto).build()))

    suspend fun fiaoCliente(clienteId: Int): FiaoCliente =
        json.decodeFromString(get(url("api/fiao").newBuilder().addPathSegment(clienteId.toString()).build()))

    suspend fun abonar(cuentaId: Int, monto: java.math.BigDecimal): AbonoRegistrado =
        json.decodeFromString(post("api/fiao/abonos", json.encodeToString(SolicitudAbono(cuentaId, monto))))

    // ---------- Historial de ventas ----------

    suspend fun ventasDelDia(fecha: java.time.LocalDate): List<VentaResumen> =
        json.decodeFromString(get(url("api/ventas").newBuilder().addQueryParameter("fecha", fecha.toString()).build()))

    suspend fun venta(ventaId: Int): VentaDetalle =
        json.decodeFromString(get(url("api/ventas").newBuilder().addPathSegment(ventaId.toString()).build()))

    // ---------- Reportes ----------

    suspend fun resumen(desde: java.time.LocalDate, hasta: java.time.LocalDate): ResumenReporte =
        json.decodeFromString(get(periodo("api/reportes/resumen", desde, hasta)))

    suspend fun porDia(desde: java.time.LocalDate, hasta: java.time.LocalDate): List<FilaDia> =
        json.decodeFromString(get(periodo("api/reportes/por-dia", desde, hasta)))

    suspend fun porHora(desde: java.time.LocalDate, hasta: java.time.LocalDate): List<FilaHora> =
        json.decodeFromString(get(periodo("api/reportes/por-hora", desde, hasta)))

    suspend fun masVendidos(desde: java.time.LocalDate, hasta: java.time.LocalDate): List<ProductoVendido> =
        json.decodeFromString(get(periodo("api/reportes/productos", desde, hasta)))

    // ---------- Almacén ----------

    suspend fun porRecibir(): List<Producto> = json.decodeFromString(get(url("api/inventario/por-recibir")))

    suspend fun ficha(productoId: Int): FichaProducto = json.decodeFromString(get(url("api/inventario/$productoId")))

    /** accion: entrada, salida, abrir-paquete o por-recibir. */
    suspend fun moverInventario(productoId: Int, accion: String, cantidad: java.math.BigDecimal, motivo: String? = null) {
        post("api/inventario/$productoId/$accion", json.encodeToString(SolicitudCantidad(cantidad, motivo)))
    }

    suspend fun catalogos(): Catalogos = json.decodeFromString(get(url("api/inventario/catalogos")))

    suspend fun crearProducto(datos: SolicitudProducto): FichaProducto =
        json.decodeFromString(post("api/inventario/productos", json.encodeToString(datos)))

    suspend fun desbloquearConteo(productoId: Int) { post("api/inventario/$productoId/desbloquear", "{}") }

    suspend fun cambiarPrecio(productoId: Int, precio: java.math.BigDecimal, minimo: java.math.BigDecimal?) {
        put("api/inventario/$productoId/precio", json.encodeToString(SolicitudPrecio(precio, minimo)))
    }

    // ---------- Caja ----------

    suspend fun caja(): EstadoCaja = json.decodeFromString(get(url("api/caja")))

    suspend fun abrirCaja(monto: java.math.BigDecimal): EstadoCaja =
        json.decodeFromString(post("api/caja/abrir", json.encodeToString(SolicitudMonto(monto))))

    suspend fun cerrarCaja(monto: java.math.BigDecimal): CajaCerrada =
        json.decodeFromString(post("api/caja/cerrar", json.encodeToString(SolicitudMonto(monto))))

    suspend fun cierres(dias: Int = 7): List<CierreCaja> =
        json.decodeFromString(get(url("api/caja/cierres").newBuilder().addQueryParameter("dias", dias.toString()).build()))

    // ---------- Comprobantes fiscales ----------

    /** Los tipos que se pueden poner al cobrar. Con una API vieja (sin NCF) no hay ninguno. */
    suspend fun tiposNcf(): List<TipoComprobante> = try {
        json.decodeFromString(get(url("api/ncf/disponibles")))
    } catch (_: NoEncontrado) { emptyList() }

    suspend fun comprobantes(): ComprobantesInfo = json.decodeFromString(get(url("api/ncf")))

    suspend fun agregarSecuencia(datos: SolicitudSecuencia) { post("api/ncf", json.encodeToString(datos)) }

    suspend fun activarSecuencia(id: Int, activa: Boolean) {
        post("api/ncf/$id/activa", json.encodeToString(SolicitudActiva(activa)))
    }

    // ---------- Clientes ----------

    suspend fun todosLosClientes(texto: String): List<Cliente> =
        json.decodeFromString(get(url("api/clientes").newBuilder().addQueryParameter("buscar", texto).addQueryParameter("todos", "true").build()))

    suspend fun guardarCliente(clienteId: Int?, datos: SolicitudCliente): Cliente = json.decodeFromString(
        if (clienteId == null) post("api/clientes", json.encodeToString(datos))
        else put("api/clientes/$clienteId", json.encodeToString(datos)))

    // ---------- Devoluciones ----------

    suspend fun devoluciones(): List<DevolucionHecha> = json.decodeFromString(get(url("api/devoluciones")))

    suspend fun facturaParaDevolver(ventaId: Int): VentaDetalle = json.decodeFromString(get(url("api/devoluciones/venta/$ventaId")))

    suspend fun devolver(d: SolicitudDevolucion): DevolucionHecha = json.decodeFromString(post("api/devoluciones", json.encodeToString(d)))

    private fun periodo(ruta: String, desde: java.time.LocalDate, hasta: java.time.LocalDate) =
        url(ruta).newBuilder().addQueryParameter("desde", desde.toString()).addQueryParameter("hasta", hasta.toString()).build()

    private fun url(ruta: String) = base.newBuilder().addPathSegments(ruta).build()

    private suspend fun get(url: HttpUrl) = enviar(Request.Builder().url(url).build())

    private suspend fun post(ruta: String, cuerpo: String, login: Boolean = false) =
        enviar(Request.Builder().url(url(ruta)).post(cuerpo.toRequestBody(JSON)).build(), login = login)

    private suspend fun put(ruta: String, cuerpo: String) =
        enviar(Request.Builder().url(url(ruta)).put(cuerpo.toRequestBody(JSON)).build())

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
                    it.code == 404 -> throw NoEncontrado(motivo(cuerpo))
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
