package com.gbpcolmadonet.app

import com.gbpcolmadonet.app.datos.ApiCliente
import com.gbpcolmadonet.app.datos.EstadoCaja
import com.gbpcolmadonet.app.datos.FichaProducto
import com.gbpcolmadonet.app.datos.Sesion
import com.gbpcolmadonet.app.datos.VentaDetalle
import com.gbpcolmadonet.app.logica.Periodo
import com.gbpcolmadonet.app.logica.antiguedad
import com.gbpcolmadonet.app.logica.fechaApi
import com.gbpcolmadonet.app.ui.Pantalla
import com.gbpcolmadonet.app.ui.leerMonto
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test
import java.math.BigDecimal
import java.time.LocalDate
import java.time.LocalDateTime

class SeccionesTest {
    private fun sesion(rol: String) = Sesion("t", "2026-12-17T00:00:00", 1, "u", rol)

    @Test
    fun cadaRolVeSusSecciones() {
        assertEquals(listOf(Pantalla.Venta, Pantalla.Inventario, Pantalla.Fiao, Pantalla.Panel, Pantalla.Mas), Pantalla.de(sesion("Admin")))
        assertEquals(listOf(Pantalla.Caja, Pantalla.Ventas, Pantalla.Clientes, Pantalla.Devoluciones, Pantalla.Comprobantes), Pantalla.extras(sesion("Admin")))

        assertEquals(listOf(Pantalla.Venta, Pantalla.Fiao, Pantalla.Ventas, Pantalla.Mas), Pantalla.de(sesion("Cajero")))
        assertEquals(listOf(Pantalla.Caja, Pantalla.Clientes), Pantalla.extras(sesion("Cajero")))

        assertEquals(listOf(Pantalla.Inventario, Pantalla.Mas), Pantalla.de(sesion("Almacen")))
        assertEquals(listOf(Pantalla.Clientes, Pantalla.Devoluciones), Pantalla.extras(sesion("Almacen")))

        // La barra de abajo nunca pasa de cinco.
        listOf("Admin", "Cajero", "Almacen").forEach { assertTrue(Pantalla.de(sesion(it)).size <= 5) }
    }

    @Test
    fun periodos() {
        val hoy = LocalDate.of(2026, 12, 16)
        assertEquals(hoy, Periodo.HOY.desde(hoy))
        assertEquals(LocalDate.of(2026, 12, 10), Periodo.SIETE_DIAS.desde(hoy))
        assertEquals(LocalDate.of(2026, 12, 1), Periodo.MES.desde(hoy))
    }

    @Test
    fun fechasDeLaApi() {
        assertEquals(LocalDateTime.of(2026, 12, 16, 15, 4, 5), fechaApi("2026-12-16T15:04:05.1234567-04:00"))
        assertNull(fechaApi("ayer"))
        assertNull(fechaApi(null))
        val hoy = LocalDate.of(2026, 12, 16)
        assertEquals("Hoy", antiguedad("2026-12-16T08:00:00", hoy))
        assertEquals("Ayer", antiguedad("2026-12-15T08:00:00", hoy))
        assertEquals("Hace 10 días", antiguedad("2026-12-06T08:00:00", hoy))
        assertEquals("Hace 3 meses", antiguedad("2026-09-01T08:00:00", hoy))
    }

    @Test
    fun montosEscritos() {
        assertEquals(BigDecimal("1500.50"), leerMonto("1,500.50"))
        assertEquals(BigDecimal("150.5"), leerMonto("150,5"))
        assertEquals(BigDecimal("200"), leerMonto(" 200 "))
        assertNull(leerMonto(""))
        assertNull(leerMonto("abc"))
    }

    @Test
    fun leeLasRespuestasNuevas() {
        val ficha = ApiCliente.json.decodeFromString<FichaProducto>("""
            {"producto":{"productoId":2,"codigo":"7460003001","nombre":"Refresco 2 L","categoria":null,"seVendePor":"Unidad",
             "unidadesPorPaquete":null,"precio":95,"tasaItbis":18,"precioFinal":112.10,"stock":10,"porPeso":false,"stockMinimo":12,"porPedir":true},
             "precioCompra":null,"proveedor":"Distribuidora","hayPorRecibir":true,"cantidadPorRecibir":null,"conteosRestantes":2,
             "conteoBloqueado":false,"ultimoConteoFallido":null,"paqueteAbreEn":null,
             "movimientos":[{"fecha":"2026-12-16T10:00:00","tipo":"Salida","cantidad":-2,"stockResultante":10,"usuario":"luis","nota":"Rota","ventaId":null}]}
        """)
        assertTrue(ficha.hayPorRecibir)
        assertNull(ficha.cantidadPorRecibir)
        assertTrue(ficha.producto.porPedir)
        assertEquals(BigDecimal("-2"), ficha.movimientos.single().cantidad)

        val caja = ApiCliente.json.decodeFromString<EstadoCaja>("""{"abierta":false,"cierreId":null,"fechaApertura":null,"montoInicial":0,
            "ventasEfectivo":0,"ventasCredito":0,"abonos":0,"esperado":0}""")
        assertFalse(caja.abierta)

        // Una API 1.2 no manda productoId ni devuelto en las líneas.
        val venta = ApiCliente.json.decodeFromString<VentaDetalle>("""{"ventaId":7,"fecha":"2026-12-16T10:00:00","cliente":"Consumidor final",
            "cajero":"maria","credito":false,"subtotal":190,"descuento":0,"itbis":34.2,"total":224.2,
            "lineas":[{"producto":"Refresco 2 L","seVendePor":"Unidad","cantidad":2,"precio":95,"tasaItbis":18,"importe":190}]}""")
        assertNull(venta.lineas.single().productoId)
        assertEquals(0, venta.lineas.single().devuelto.signum())
    }
}
