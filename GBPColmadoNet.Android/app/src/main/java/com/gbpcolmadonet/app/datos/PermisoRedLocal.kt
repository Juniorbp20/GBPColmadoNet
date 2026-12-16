package com.gbpcolmadonet.app.datos

import android.content.Context
import android.content.pm.PackageManager
import android.os.Build

/**
 * Desde Android 17 (API 37) una app no puede hablar con equipos de la red local (la PC del negocio)
 * sin el permiso "Dispositivos de la red local", que el usuario concede en un diálogo.
 * Sin él, toda conexión a 192.168.x.x falla y la búsqueda no encuentra nada.
 */
object PermisoRedLocal {
    const val NOMBRE = "android.permission.ACCESS_LOCAL_NETWORK"

    /** Versión de Android desde la que se pide (Android 17). */
    const val DESDE_SDK = 37

    fun hacePedirlo(sdk: Int = Build.VERSION.SDK_INT): Boolean = sdk >= DESDE_SDK

    /** true si este teléfono exige el permiso y todavía no lo tiene. */
    fun falta(context: Context): Boolean =
        hacePedirlo() && context.checkSelfPermission(NOMBRE) != PackageManager.PERMISSION_GRANTED
}
