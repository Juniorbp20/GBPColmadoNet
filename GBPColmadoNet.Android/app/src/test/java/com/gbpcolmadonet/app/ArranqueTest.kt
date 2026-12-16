package com.gbpcolmadonet.app

import androidx.test.core.app.ActivityScenario
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner
import org.robolectric.annotation.Config

/** La app tiene que abrir sin cerrarse, desde Android 8 (mínimo) hasta el más nuevo probado. */
@RunWith(RobolectricTestRunner::class)
@Config(sdk = [26, 30, 34, 36])
class ArranqueTest {
    @Test
    fun abreLaApp() {
        ActivityScenario.launch(MainActivity::class.java).use { escenario ->
            escenario.onActivity { actividad -> check(!actividad.isFinishing) }
        }
    }
}
