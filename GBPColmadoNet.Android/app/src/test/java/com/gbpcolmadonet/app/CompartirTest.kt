package com.gbpcolmadonet.app

import com.gbpcolmadonet.app.datos.LineaVendida
import com.gbpcolmadonet.app.datos.VentaDetalle
import com.gbpcolmadonet.app.logica.enlaceWhatsApp
import com.gbpcolmadonet.app.logica.recordatorioFiao
import com.gbpcolmadonet.app.logica.textoFactura
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test
import java.math.BigDecimal

class CompartirTest {
    @Test
    fun enlaceDeWhatsApp_conNumerosDominicanos() {
        assertEquals("https://wa.me/18095551234?text=Hola%20Juan", enlaceWhatsApp("809-555-1234", "Hola Juan"))
        assertEquals("https://wa.me/18295551234?text=x", enlaceWhatsApp("+1 (829) 555-1234", "x"))
        assertNull(enlaceWhatsApp("555-1234", "x"))
        assertNull(enlaceWhatsApp(null, "x"))
    }

    @Test
    fun recordatorio_usaElPrimerNombreYElBalance() {
        val m = recordatorioFiao("Colmado La Esquina", "María Rodríguez", BigDecimal("1250.5"))
        assertTrue(m.startsWith("Hola María, le saludamos en Colmado La Esquina."))
        assertTrue(m.contains("RD$ 1,250.50"))
    }

    @Test
    fun facturaEnTexto() {
        val v = VentaDetalle(
            ventaId = 42, fecha = "2026-12-16T15:04:00", cliente = "Consumidor final", cajero = "maria", credito = false,
            subtotal = BigDecimal("190"), descuento = BigDecimal("4.2"), itbis = BigDecimal("34.2"), total = BigDecimal("220"),
            lineas = listOf(LineaVendida("Refresco 2 L", "Unidad", BigDecimal("2"), BigDecimal("95"), BigDecimal("18"), BigDecimal("190"))),
        )
        val t = textoFactura("Colmado La Esquina", v)
        assertTrue(t.startsWith("*Colmado La Esquina*\nFactura No. 000042 · CONTADO"))
        assertTrue(t.contains("  2 und x 95.00 = 190.00"))
        assertTrue(t.contains("Descuento: -4.20"))
        assertTrue(t.contains("*TOTAL: RD$ 220.00*"))
        assertFalse(t.contains("Cliente:"))
    }
}
