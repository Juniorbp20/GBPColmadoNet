package com.gbpcolmadonet.app.datos

import android.content.Context

/** Lo único que la app recuerda: la dirección del servidor y el último usuario. Nunca la contraseña ni el token. */
class Ajustes(context: Context) {
    private val prefs = context.getSharedPreferences("ajustes", Context.MODE_PRIVATE)

    var servidor: String
        get() = prefs.getString("servidor", "") ?: ""
        set(v) = prefs.edit().putString("servidor", v).apply()

    var ultimoUsuario: String
        get() = prefs.getString("usuario", "") ?: ""
        set(v) = prefs.edit().putString("usuario", v).apply()
}
