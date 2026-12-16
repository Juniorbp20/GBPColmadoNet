package com.gbpcolmadonet.app

import androidx.test.core.app.ApplicationProvider
import com.gbpcolmadonet.app.datos.Actualizacion
import com.gbpcolmadonet.app.datos.Actualizador
import com.sun.net.httpserver.HttpServer
import kotlinx.coroutines.runBlocking
import org.junit.Assert.assertArrayEquals
import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner
import org.robolectric.annotation.Config
import java.net.InetSocketAddress

/** La app se actualiza sola desde los Releases android-v* de GitHub. */
@RunWith(RobolectricTestRunner::class)
@Config(sdk = [36])
class ActualizadorTest {
    private val releases = """[
      {"tag_name":"v.1.2.0","draft":false,"prerelease":false,"body":"Escritorio","assets":[{"name":"WinFormsApp.zip","browser_download_url":"https://x/w.zip","size":1}]},
      {"tag_name":"android-v1.3.0","draft":true,"prerelease":false,"assets":[{"name":"GBPColmado-1.3.0.apk","browser_download_url":"https://x/130.apk","size":1}]},
      {"tag_name":"android-v1.2.5","draft":false,"prerelease":true,"assets":[{"name":"GBPColmado-1.2.5.apk","browser_download_url":"https://x/125.apk","size":1}]},
      {"tag_name":"android-v1.1.10","draft":false,"prerelease":false,"body":"Notas 1.1.10","assets":[{"name":"GBPColmado-1.1.10.apk","browser_download_url":"https://x/1110.apk","size":42}]},
      {"tag_name":"android-v1.1.9","draft":false,"prerelease":false,"assets":[{"name":"GBPColmado-1.1.9.apk","browser_download_url":"https://x/119.apk","size":1}]},
      {"tag_name":"android-v1.2.0","draft":false,"prerelease":false,"assets":[]}
    ]"""

    @Test
    fun comparaVersionesComoNumeros() {
        assertTrue(Actualizador.esMasNueva("1.1.10", "1.1.9"))
        assertTrue(Actualizador.esMasNueva("1.2", "1.1.9"))
        assertTrue(Actualizador.esMasNueva("2.0.0", "1.9.9"))
        assertFalse(Actualizador.esMasNueva("1.1.1", "1.1.1"))
        assertFalse(Actualizador.esMasNueva("1.1.0", "1.1"))
        assertFalse(Actualizador.esMasNueva("1.0.9", "1.1.0"))
    }

    @Test
    fun eligeLaAndroidPublicadaMasNuevaConApk() {
        // Ignora el escritorio, el borrador, la preliminar y la que no trae APK.
        assertEquals(
            Actualizacion("1.1.10", "Notas 1.1.10", "https://x/1110.apk", 42),
            Actualizador.elegir(releases, "1.1.1"),
        )
    }

    @Test
    fun alDiaNoOfreceNada() {
        assertNull(Actualizador.elegir(releases, "1.1.10"))
        assertNull(Actualizador.elegir("[]", "1.0.0"))
    }

    @Test
    fun buscaYDescargaDesdeElServidor() {
        val apk = ByteArray(200_000) { (it % 251).toByte() }
        val servidor = HttpServer.create(InetSocketAddress("127.0.0.1", 0), 0).apply {
            createContext("/releases") { e ->
                val base = "http://127.0.0.1:${address.port}"
                val cuerpo = """[{"tag_name":"android-v99.0.0","assets":[{"name":"GBPColmado-99.0.0.apk","browser_download_url":"$base/app.apk","size":${apk.size}}]}]"""
                    .toByteArray()
                e.sendResponseHeaders(200, cuerpo.size.toLong()); e.responseBody.use { it.write(cuerpo) }
            }
            createContext("/app.apk") { e -> e.sendResponseHeaders(200, apk.size.toLong()); e.responseBody.use { it.write(apk) } }
            start()
        }
        try {
            val act = Actualizador(ApplicationProvider.getApplicationContext(), "http://127.0.0.1:${servidor.address.port}/releases")
            runBlocking {
                val a = act.buscar()!!
                assertEquals("99.0.0", a.version)
                var ultimo = 0f
                val archivo = act.descargar(a) { ultimo = it }
                assertArrayEquals(apk, archivo.readBytes())
                assertEquals(1f, ultimo)
            }
        } finally {
            servidor.stop(0)
        }
    }
}
