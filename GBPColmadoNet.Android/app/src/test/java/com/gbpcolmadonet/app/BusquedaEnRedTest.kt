package com.gbpcolmadonet.app

import androidx.test.core.app.ApplicationProvider
import com.gbpcolmadonet.app.datos.BuscadorServidores
import com.gbpcolmadonet.app.datos.ServidorEncontrado
import com.sun.net.httpserver.HttpServer
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertEquals
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner
import org.robolectric.annotation.Config
import java.net.InetSocketAddress

/** Búsqueda real por HTTP contra una API falsa en esta máquina. */
@RunWith(RobolectricTestRunner::class)
@Config(sdk = [36])
class BusquedaEnRedTest {
    private fun apiFalsa(ruta: String, codigo: Int, cuerpo: String): HttpServer =
        HttpServer.create(InetSocketAddress("127.0.0.1", 0), 0).apply {
            createContext(ruta) { e ->
                val bytes = cuerpo.toByteArray()
                e.sendResponseHeaders(codigo, bytes.size.toLong())
                e.responseBody.use { it.write(bytes) }
            }
            start()
        }

    private fun buscar(puerto: Int): List<ServidorEncontrado> {
        val encontrados = mutableListOf<ServidorEncontrado>()
        runBlocking {
            BuscadorServidores(ApplicationProvider.getApplicationContext())
                .buscarEn(listOf("127.0.0.1", "127.0.0.2"), puerto, Dispatchers.Unconfined) { synchronized(encontrados) { encontrados += it } }
        }
        return encontrados
    }

    @Test
    fun encuentra_la_api_con_su_nombre() {
        val api = apiFalsa("/api/estado", 200,
            """{"servidor":"ok","baseDeDatos":true,"version":"1.0.0","hora":"2026-12-16T10:00:00","equipo":"PC-CAJA","negocio":"Colmado Junior"}""")
        try {
            val r = buscar(api.address.port)
            assertEquals(listOf(ServidorEncontrado("127.0.0.1:${api.address.port}", "PC-CAJA", "Colmado Junior", true)), r)
        } finally { api.stop(0) }
    }

    @Test
    fun api_sin_base_de_datos_tambien_aparece() {
        val api = apiFalsa("/api/estado", 503,
            """{"servidor":"ok","baseDeDatos":false,"version":"1.0.0","hora":"2026-12-16T10:00:00","equipo":"PC-CAJA","negocio":null}""")
        try {
            val r = buscar(api.address.port)
            assertEquals(1, r.size)
            assertEquals(false, r[0].baseDeDatos)
        } finally { api.stop(0) }
    }

    @Test
    fun api_anterior_sin_equipo_muestra_la_ip() {
        val api = apiFalsa("/api/estado", 200, """{"servidor":"ok","baseDeDatos":true,"version":"1.0.0"}""")
        try {
            assertEquals("127.0.0.1", buscar(api.address.port).single().equipo)
        } finally { api.stop(0) }
    }

    @Test
    fun otro_programa_en_el_puerto_no_cuenta() {
        val otro = apiFalsa("/", 200, "<html>router</html>")
        try {
            assertEquals(emptyList<ServidorEncontrado>(), buscar(otro.address.port))
        } finally { otro.stop(0) }
    }
}
