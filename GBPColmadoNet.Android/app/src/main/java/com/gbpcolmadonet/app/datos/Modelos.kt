package com.gbpcolmadonet.app.datos

import kotlinx.serialization.KSerializer
import kotlinx.serialization.Serializable
import kotlinx.serialization.descriptors.PrimitiveKind
import kotlinx.serialization.descriptors.PrimitiveSerialDescriptor
import kotlinx.serialization.encoding.Decoder
import kotlinx.serialization.encoding.Encoder
import kotlinx.serialization.json.JsonDecoder
import kotlinx.serialization.json.JsonEncoder
import kotlinx.serialization.json.JsonUnquotedLiteral
import kotlinx.serialization.json.jsonPrimitive
import java.math.BigDecimal

// Los mismos datos que GBPColmadoNet.Api/Contratos.cs, en JSON con nombres en camelCase.

/** Dinero y cantidades como BigDecimal: sin los errores de redondeo de Double. */
typealias Decimal = @Serializable(with = DecimalSerializer::class) BigDecimal

object DecimalSerializer : KSerializer<BigDecimal> {
    override val descriptor = PrimitiveSerialDescriptor("Decimal", PrimitiveKind.STRING)
    override fun deserialize(decoder: Decoder): BigDecimal =
        if (decoder is JsonDecoder) BigDecimal(decoder.decodeJsonElement().jsonPrimitive.content)
        else BigDecimal(decoder.decodeString())
    override fun serialize(encoder: Encoder, value: BigDecimal) {
        if (encoder is JsonEncoder) encoder.encodeJsonElement(JsonUnquotedLiteral(value.toPlainString()))
        else encoder.encodeString(value.toPlainString())
    }
}

@Serializable
data class EstadoServidor(
    val servidor: String, val baseDeDatos: Boolean, val version: String,
    // Las API anteriores no los mandan.
    val equipo: String = "", val negocio: String? = null,
)

@Serializable
data class SolicitudLogin(val usuario: String, val contrasena: String)

@Serializable
data class Sesion(val token: String, val expira: String, val usuarioId: Int, val usuario: String, val rol: String) {
    val esAdmin get() = rol == "Admin"
    val puedeVender get() = rol == "Admin" || rol == "Cajero"
    val puedeVerInventario get() = rol == "Admin" || rol == "Almacen"
}

@Serializable
data class Producto(
    val productoId: Int,
    val codigo: String? = null,
    val nombre: String,
    val categoria: String? = null,
    val seVendePor: String,
    val unidadesPorPaquete: Int? = null,
    val precio: Decimal,
    val tasaItbis: Decimal,
    val precioFinal: Decimal,
    val stock: Decimal,
    val porPeso: Boolean,
    // Las API anteriores a la 1.3.0 no los mandan.
    val stockMinimo: Decimal = BigDecimal.ZERO,
    val porPedir: Boolean = false,
)

@Serializable
data class Cliente(val clienteId: Int, val nombre: String, val telefono: String? = null, val activo: Boolean = true)

@Serializable
data class LineaVenta(val productoId: Int, val cantidad: Decimal)

@Serializable
data class SolicitudVenta(
    val lineas: List<LineaVenta>,
    val tipoPago: String,
    val clienteId: Int? = null,
    val descuento: Decimal = BigDecimal.ZERO,
    val montoRecibido: Decimal = BigDecimal.ZERO,
    /** "B02", "B01" o null (sin comprobante fiscal). */
    val tipoNcf: String? = null,
    val rncCliente: String? = null,
    val razonSocial: String? = null,
)

@Serializable
data class VentaRegistrada(val ventaId: Int, val fecha: String, val total: Decimal, val itbis: Decimal, val cambio: Decimal, val ncf: String? = null)

@Serializable
data class ProductoCritico(val nombre: String, val stock: Decimal, val minimo: Decimal, val unidad: String)

@Serializable
data class Panel(
    val productosActivos: Int = 0,
    val stockCritico: Int = 0,
    val ventasHoy: Decimal = BigDecimal.ZERO,
    val cantidadVentasHoy: Int = 0,
    val gananciaHoy: Decimal = BigDecimal.ZERO,
    val fiadosPendientes: Decimal = BigDecimal.ZERO,
    val cuentasPendientes: Int = 0,
    val productosStockCritico: List<ProductoCritico> = emptyList(),
    /** Comprobantes fiscales que se acaban o vencen (API 1.5.0 en adelante). */
    val avisosNcf: List<String> = emptyList(),
)

// ---------- Fiao (cuentas por cobrar) ----------

@Serializable
data class ClienteConDeuda(
    val clienteId: Int, val nombre: String, val telefono: String? = null,
    val balance: Decimal, val cuentas: Int, val desdeFecha: String? = null,
)

@Serializable
data class CuentaPendiente(
    val cuentaId: Int, val ventaId: Int? = null, val fecha: String? = null,
    val deuda: Decimal, val abonado: Decimal, val balance: Decimal,
)

@Serializable
data class AbonoHecho(val abonoId: Int, val fecha: String, val monto: Decimal, val ventaId: Int? = null)

@Serializable
data class FiaoCliente(
    val clienteId: Int, val nombre: String, val telefono: String? = null, val balance: Decimal,
    val cuentas: List<CuentaPendiente> = emptyList(), val ultimosAbonos: List<AbonoHecho> = emptyList(),
)

@Serializable
data class SolicitudAbono(val cuentaId: Int, val monto: Decimal)

@Serializable
data class AbonoRegistrado(val cuentaId: Int, val monto: Decimal, val balanceCuenta: Decimal, val balanceCliente: Decimal)

// ---------- Historial de ventas ----------

@Serializable
data class VentaResumen(
    val ventaId: Int, val fecha: String? = null, val cliente: String, val cajero: String? = null,
    val total: Decimal, val credito: Boolean, val articulos: Int, val ncf: String? = null,
)

@Serializable
data class LineaVendida(
    val producto: String, val seVendePor: String, val cantidad: Decimal,
    val precio: Decimal, val tasaItbis: Decimal, val importe: Decimal,
    val productoId: Int? = null, val devuelto: Decimal = BigDecimal.ZERO,
)

@Serializable
data class VentaDetalle(
    val ventaId: Int, val fecha: String? = null, val cliente: String, val cajero: String? = null, val credito: Boolean,
    val subtotal: Decimal, val descuento: Decimal, val itbis: Decimal, val total: Decimal,
    val lineas: List<LineaVendida> = emptyList(),
    val ncf: String? = null, val tipoComprobante: String? = null, val ncfVence: String? = null,
    val rncCliente: String? = null, val razonSocial: String? = null,
)

// ---------- Reportes (administrador) ----------

@Serializable
data class ResumenReporte(
    val ventas: Int = 0,
    val vendido: Decimal = BigDecimal.ZERO,
    val neto: Decimal = BigDecimal.ZERO,
    val itbis: Decimal = BigDecimal.ZERO,
    val descuentos: Decimal = BigDecimal.ZERO,
    val costo: Decimal = BigDecimal.ZERO,
    val devoluciones: Int = 0,
    val devuelto: Decimal = BigDecimal.ZERO,
    val fiadoNuevo: Decimal = BigDecimal.ZERO,
    val abonos: Decimal = BigDecimal.ZERO,
    val ganancia: Decimal = BigDecimal.ZERO,
    val ticketPromedio: Decimal = BigDecimal.ZERO,
    val margen: Decimal = BigDecimal.ZERO,
)

@Serializable
data class ProductoVendido(
    val codigo: String? = null, val producto: String, val seVendePor: String,
    val cantidad: Decimal, val vendido: Decimal, val ganancia: Decimal = BigDecimal.ZERO,
)

// ---------- Almacén ----------

@Serializable
data class Movimiento(
    val fecha: String, val tipo: String, val cantidad: Decimal, val stockResultante: Decimal,
    val usuario: String? = null, val nota: String? = null, val ventaId: Int? = null,
)

/** Lo esperado por recibir (cantidadPorRecibir) solo llega al administrador: almacén cuenta a ciegas. */
@Serializable
data class FichaProducto(
    val producto: Producto, val precioCompra: Decimal? = null, val proveedor: String? = null,
    val hayPorRecibir: Boolean = false, val cantidadPorRecibir: Decimal? = null,
    val conteosRestantes: Int = 0, val conteoBloqueado: Boolean = false, val ultimoConteoFallido: Decimal? = null,
    val paqueteAbreEn: String? = null, val movimientos: List<Movimiento> = emptyList(),
)

@Serializable
data class SolicitudCantidad(val cantidad: Decimal, val motivo: String? = null)

@Serializable
data class Catalogos(
    val categorias: List<String> = emptyList(), val proveedores: List<String> = emptyList(),
    val tasasItbis: List<Decimal> = listOf(BigDecimal.ZERO, BigDecimal(10), BigDecimal(18), BigDecimal(28)),
)

@Serializable
data class SolicitudProducto(
    val codigo: String, val nombre: String, val categoria: String, val proveedor: String, val seVendePor: String,
    val unidadesPorPaquete: Int?, val precioCompra: Decimal, val precioVenta: Decimal, val tasaItbis: Decimal,
    val stockMinimo: Decimal?, val porRecibir: Decimal = BigDecimal.ZERO,
)

@Serializable
data class SolicitudPrecio(val precioVenta: Decimal, val stockMinimo: Decimal?)

// ---------- Caja ----------

@Serializable
data class EstadoCaja(
    val abierta: Boolean, val cierreId: Int? = null, val fechaApertura: String? = null,
    val montoInicial: Decimal = BigDecimal.ZERO, val ventasEfectivo: Decimal = BigDecimal.ZERO,
    val ventasCredito: Decimal = BigDecimal.ZERO, val abonos: Decimal = BigDecimal.ZERO, val esperado: Decimal = BigDecimal.ZERO,
)

@Serializable
data class SolicitudMonto(val monto: Decimal)

@Serializable
data class CajaCerrada(val cierreId: Int, val esperado: Decimal, val entregado: Decimal, val diferencia: Decimal)

/** Un cuadre ya cerrado (para verlo o mandarlo por WhatsApp). */
@Serializable
data class CierreCaja(
    val cierreId: Int, val cajero: String? = null, val apertura: String, val cierre: String? = null,
    val montoInicial: Decimal = BigDecimal.ZERO, val ventasEfectivo: Decimal = BigDecimal.ZERO,
    val ventasCredito: Decimal = BigDecimal.ZERO, val abonos: Decimal = BigDecimal.ZERO,
    val esperado: Decimal = BigDecimal.ZERO, val entregado: Decimal? = null, val diferencia: Decimal? = null,
)

// ---------- Comprobantes fiscales (NCF) ----------

@Serializable
data class TipoComprobante(val tipo: String, val nombre: String)

@Serializable
data class SecuenciaNcf(
    val secuenciaNcfId: Int, val tipo: String, val desde: Long, val hasta: Long, val siguiente: Long, val restantes: Long,
    val vence: String? = null, val activa: Boolean, val usable: Boolean, val aviso: String? = null,
)

@Serializable
data class ComprobantesInfo(
    val tipos: List<TipoComprobante> = emptyList(),
    val secuencias: List<SecuenciaNcf> = emptyList(),
    val avisos: List<String> = emptyList(),
)

@Serializable
data class SolicitudSecuencia(val tipo: String, val desde: Long, val hasta: Long, val vence: String?)

@Serializable
data class SolicitudActiva(val activa: Boolean)

// ---------- Gráficas ----------

@Serializable
data class FilaDia(val dia: String, val ventas: Int, val vendido: Decimal, val itbis: Decimal = BigDecimal.ZERO, val ganancia: Decimal = BigDecimal.ZERO)

@Serializable
data class FilaHora(val hora: Int, val ventas: Int, val vendido: Decimal)

// ---------- Clientes y devoluciones ----------

@Serializable
data class SolicitudCliente(val nombre: String, val telefono: String?, val activo: Boolean = true)

object AccionDevolucion {
    const val DEVOLVER = "Devolver"
    const val CAMBIO = "Cambio"
    const val DESECHAR = "Desechar"
}

@Serializable
data class SolicitudDevolucion(val ventaId: Int, val productoId: Int, val cantidad: Decimal, val accion: String, val motivo: String)

@Serializable
data class DevolucionHecha(
    val devolucionId: Int, val ventaId: Int, val producto: String? = null, val cantidad: Decimal,
    val reembolso: Decimal = BigDecimal.ZERO, val motivo: String? = null, val estado: String = "", val fecha: String? = null,
    val usuario: String? = null,
)

@Serializable
data class Problema(val error: String)

object TiposPago {
    const val EFECTIVO = "Efectivo"
    const val CREDITO = "Crédito"
}
