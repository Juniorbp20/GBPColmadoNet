package com.gbpcolmadonet.app

import android.content.pm.PackageManager
import androidx.test.core.app.ApplicationProvider
import android.app.Application
import com.gbpcolmadonet.app.datos.PermisoRedLocal
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner
import org.robolectric.annotation.Config

/** Android 17 bloquea la red local sin este permiso: la app debe declararlo y pedirlo solo desde Android 17. */
@RunWith(RobolectricTestRunner::class)
@Config(sdk = [36])
class PermisoRedLocalTest {
    @Test
    fun soloSePideDesdeAndroid17() {
        assertFalse(PermisoRedLocal.hacePedirlo(36))
        assertTrue(PermisoRedLocal.hacePedirlo(37))
    }

    @Test
    fun enAndroid16NoFalta() {
        assertFalse(PermisoRedLocal.falta(ApplicationProvider.getApplicationContext<Application>()))
    }

    @Test
    fun elManifiestoLoDeclara() {
        val app = ApplicationProvider.getApplicationContext<Application>()
        @Suppress("DEPRECATION")
        val info = app.packageManager.getPackageInfo(app.packageName, PackageManager.GET_PERMISSIONS)
        assertTrue(info.requestedPermissions!!.contains(PermisoRedLocal.NOMBRE))
    }
}
