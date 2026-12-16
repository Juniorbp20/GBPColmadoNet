package com.gbpcolmadonet.app

import com.gbpcolmadonet.app.datos.BuscadorServidores.Companion.direccionesAProbar
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class BuscadorServidoresTest {
    @Test
    fun redCasera_prueba_las_253_direcciones_menos_la_del_telefono() {
        val lista = direccionesAProbar("192.168.1.37", 24)
        assertEquals(253, lista.size)
        assertEquals("192.168.1.1", lista.first())
        assertEquals("192.168.1.254", lista.last())
        assertFalse("192.168.1.37" in lista)
        assertFalse("192.168.1.0" in lista)
        assertFalse("192.168.1.255" in lista)
    }

    @Test
    fun redGrande_se_limita_a_los_vecinos_del_telefono() {
        val lista = direccionesAProbar("10.20.5.9", 16)
        assertEquals(253, lista.size)
        assertTrue(lista.all { it.startsWith("10.20.5.") })
    }

    @Test
    fun redPequena_solo_sus_direcciones() {
        assertEquals(listOf("192.168.0.2"), direccionesAProbar("192.168.0.1", 30))
    }

    @Test
    fun emulador_prueba_primero_la_pc() {
        val lista = direccionesAProbar("10.0.2.15", 24)
        assertEquals("10.0.2.2", lista.first())
        assertEquals(1, lista.count { it == "10.0.2.2" })
    }

    @Test
    fun ip_invalida_no_prueba_nada() {
        assertTrue(direccionesAProbar("no-es-ip", 24).isEmpty())
    }
}
