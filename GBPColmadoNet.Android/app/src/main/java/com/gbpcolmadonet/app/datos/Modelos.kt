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
)

@Serializable
data class Cliente(val clienteId: Int, val nombre: String, val telefono: String? = null)

@Serializable
data class LineaVenta(val productoId: Int, val cantidad: Decimal)

@Serializable
data class SolicitudVenta(
    val lineas: List<LineaVenta>,
    val tipoPago: String,
    val clienteId: Int? = null,
    val descuento: Decimal = BigDecimal.ZERO,
    val montoRecibido: Decimal = BigDecimal.ZERO,
)

@Serializable
data class VentaRegistrada(val ventaId: Int, val fecha: String, val total: Decimal, val itbis: Decimal, val cambio: Decimal)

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
)

@Serializable
data class Problema(val error: String)

object TiposPago {
    const val EFECTIVO = "Efectivo"
    const val CREDITO = "Crédito"
}
