package com.gbpcolmadonet.app

import com.gbpcolmadonet.app.datos.ApiCliente
import com.gbpcolmadonet.app.datos.Producto
import com.gbpcolmadonet.app.logica.Carrito
import com.gbpcolmadonet.app.logica.VentaPorPeso
import com.gbpcolmadonet.app.logica.cantidad
import com.gbpcolmadonet.app.logica.errorCantidad
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertNull
import org.junit.Test
import java.math.BigDecimal

/** Las cuentas de la app deben dar lo mismo que el servidor (ApiTest, VentaPorPesoTest). */
class CarritoTest {
    private fun d(s: String) = BigDecimal(s)
    private fun producto(id: Int, precio: String, itbis: String, unidad: String = "Unidad") = Producto(
        productoId = id, nombre = "P$id", seVendePor = unidad, precio = d(precio), tasaItbis = d(itbis),
        precioFinal = d(precio) * (BigDecimal.ONE + d(itbis).divide(d("100"))), stock = d("100"),
        porPeso = unidad == "Libra" || unidad == "Onza",
    )

    private val arroz = producto(1, "35", "0", "Libra")
    private val refresco = producto(2, "95", "18")
    private val queso = producto(3, "185", "18", "Libra")

    @Test fun total_comoElServidor() {
        val c = Carrito().agregar(arroz, d("1.5")).agregar(refresco, d("2"))
        assertEquals(d("276.70"), c.total)   // mismo caso que ApiTest
        assertEquals(d("34.20"), c.itbis)
    }

    @Test fun agregarElMismoProducto_sumaEnUnaLinea() {
        val c = Carrito().agregar(refresco, d("1")).agregar(refresco, d("2"))
        assertEquals(1, c.lineas.size)
        assertEquals(d("3"), c.cantidadDe(2))
    }

    @Test fun porMonto_50PesosDeQueso() {
        val q = VentaPorPeso.cantidadPorMonto(d("50"), queso)
        assertEquals("0.229", q.toPlainString())
        assertEquals(d("49.99"), VentaPorPeso.importe(q, queso))
    }

    @Test fun cantidades() {
        assertNull(errorCantidad(arroz, d("0.5")))
        assertNotNull(errorCantidad(refresco, d("1.5")))
        assertNotNull(errorCantidad(refresco, d("0")))
        assertNotNull(errorCantidad(arroz, d("0.1234")))
        assertEquals("1½", VentaPorPeso.fraccion(d("1.5")))
        assertEquals("¼", VentaPorPeso.fraccion(d("0.25")))
        assertEquals("2", d("2.000").cantidad())
    }

    @Test fun direccionDelServidor() {
        assertEquals("http://192.168.1.10:5080/", ApiCliente.direccion("192.168.1.10")!!.toString())
        assertEquals("http://192.168.1.10:7000/", ApiCliente.direccion("192.168.1.10:7000")!!.toString())
        assertEquals("https://colmado.ejemplo.com/", ApiCliente.direccion("https://colmado.ejemplo.com/")!!.toString())
        assertNull(ApiCliente.direccion("  "))
    }
}
