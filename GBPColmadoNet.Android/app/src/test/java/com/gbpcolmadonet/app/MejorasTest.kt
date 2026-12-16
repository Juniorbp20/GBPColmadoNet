package com.gbpcolmadonet.app

import com.gbpcolmadonet.app.datos.CierreCaja
import com.gbpcolmadonet.app.datos.FilaDia
import com.gbpcolmadonet.app.datos.FilaHora
import com.gbpcolmadonet.app.datos.Producto
import com.gbpcolmadonet.app.datos.VentaDetalle
import com.gbpcolmadonet.app.logica.alertaStock
import com.gbpcolmadonet.app.logica.barrasPorDia
import com.gbpcolmadonet.app.logica.barrasPorHora
import com.gbpcolmadonet.app.logica.horaCorta
import com.gbpcolmadonet.app.logica.textoCuadre
import com.gbpcolmadonet.app.logica.textoFactura
import com.gbpcolmadonet.app.ui.Pantalla
import com.gbpcolmadonet.app.datos.Sesion
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test
import java.math.BigDecimal

/** Comprobantes fiscales, cuadre compartido, aviso de stock y gráficas (1.5.0). */
class MejorasTest {
    private fun producto(id: Int, stock: String) = Producto(
        productoId = id, nombre = "P$id", seVendePor = "Unidad", precio = BigDecimal.TEN, tasaItbis = BigDecimal.ZERO,
        precioFinal = BigDecimal.TEN, stock = BigDecimal(stock), porPeso = false, porPedir = true,
    )

    @Test
    fun facturaConNcf_traeTipoNumeroVenceYRnc() {
        val v = VentaDetalle(
            ventaId = 7, fecha = "2026-12-16T10:00:00", cliente = "Consumidor final", credito = false,
            subtotal = BigDecimal.TEN, descuento = BigDecimal.ZERO, itbis = BigDecimal.ZERO, total = BigDecimal.TEN,
            ncf = "B0100000003", tipoComprobante = "Factura de crédito fiscal", ncfVence = "2027-12-31T00:00:00",
            rncCliente = "101123456", razonSocial = "Colmado El Sol SRL",
        )
        val t = textoFactura("Colmado", v)
        assertTrue(t.contains("Factura de crédito fiscal\nNCF: B0100000003\nVálido hasta: 31/12/2027\nRNC cliente: 101123456\nRazón social: Colmado El Sol SRL"))
        assertFalse(textoFactura("Colmado", v.copy(ncf = null)).contains("NCF"))
    }

    @Test
    fun cuadreEnTexto_diceSiFaltaOSobra() {
        val c = CierreCaja(
            cierreId = 1, cajero = "maria", apertura = "2026-12-16T08:00:00", cierre = "2026-12-16T18:30:00",
            montoInicial = BigDecimal("1000"), ventasEfectivo = BigDecimal("5200"), ventasCredito = BigDecimal("300"),
            abonos = BigDecimal("150"), esperado = BigDecimal("6350"), entregado = BigDecimal("6300"), diferencia = BigDecimal("-50"),
        )
        val t = textoCuadre("Colmado La Esquina", c)
        assertTrue(t.startsWith("*Cuadre de caja · Colmado La Esquina*\nCajero: maria"))
        assertTrue(t.contains("Debía haber: RD$ 6,350.00\nEntregó: RD$ 6,300.00"))
        assertTrue(t.endsWith("*Faltante: RD$ 50.00* ⚠️"))
        assertTrue(textoCuadre(null, c.copy(diferencia = BigDecimal.ZERO)).endsWith("*Cuadró exacto* ✅"))
        assertTrue(textoCuadre(null, c.copy(diferencia = BigDecimal("20"))).endsWith("*Sobrante: RD$ 20.00*"))
    }

    @Test
    fun alertaDeStock_separaAgotadosDePorPedir() {
        assertNull(alertaStock(emptyList()))
        val a = alertaStock(listOf(producto(1, "0"), producto(2, "-1"), producto(3, "2")))!!
        assertEquals(2, a.agotados)
        assertEquals(1, a.porPedir)
        assertEquals(3, a.total)
        assertEquals("2 productos agotados y 1 por pedir.", a.texto)
        assertEquals("1 producto agotado.", alertaStock(listOf(producto(1, "0")))!!.texto)
        assertEquals("4 por pedir.", alertaStock((1..4).map { producto(it, "1") })!!.texto.replaceFirstChar { it.lowercase() })
    }

    @Test
    fun graficaPorHora_soloElHorarioConVentas() {
        val filas = (0..23).map { h -> FilaHora(h, if (h in 9..13) 2 else 0, if (h in 9..13) BigDecimal(h * 10) else BigDecimal.ZERO) }
        val b = barrasPorHora(filas)
        assertEquals(8, b.size) // de 9a a 1p son 5 horas: se amplía a 8, de 7a a 2p
        assertEquals("7a", b.first().eje)
        assertEquals("2p", b.last().eje)
        assertTrue(barrasPorHora((0..23).map { FilaHora(it, 0, BigDecimal.ZERO) }).isEmpty())
        assertEquals("12a", horaCorta(0)); assertEquals("12p", horaCorta(12)); assertEquals("11p", horaCorta(23))
    }

    @Test
    fun graficaPorDia_diaDeLaSemanaOConNumero() {
        val semana = (10..16).map { FilaDia("2026-12-${it}T00:00:00", 1, BigDecimal.ONE) }
        val b = barrasPorDia(semana)
        assertEquals(listOf("ju", "vi", "sá", "do", "lu", "ma", "mi"), b.map { it.eje })
        assertTrue(b.last().detalle.startsWith("16/12/2026"))
        val mes = (1..16).map { FilaDia("2026-12-${it.toString().padStart(2, '0')}T00:00:00", 0, BigDecimal.ZERO) }
        assertEquals("16", barrasPorDia(mes).last().eje)
    }

    @Test
    fun comprobantes_soloParaElAdmin() {
        fun s(rol: String) = Sesion("t", "2099-01-01T00:00:00", 1, "u", rol)
        assertTrue(Pantalla.Comprobantes in Pantalla.extras(s("Admin")))
        assertFalse(Pantalla.Comprobantes in Pantalla.extras(s("Cajero")))
        assertFalse(Pantalla.Comprobantes in Pantalla.extras(s("Almacen")))
    }
}
