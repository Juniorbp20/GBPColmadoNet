package com.gbpcolmadonet.app.ui

import android.content.Intent
import android.net.Uri
import android.provider.Settings
import androidx.compose.foundation.background
import androidx.compose.material3.OutlinedCard
import androidx.compose.material3.HorizontalDivider
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.ColumnScope
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.imePadding
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.layout.statusBarsPadding
import androidx.compose.foundation.layout.widthIn
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardActions
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.Button
import androidx.compose.material3.Card
import androidx.compose.material3.CircularProgressIndicator
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.ImeAction
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.input.PasswordVisualTransformation
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp

/** Fondo verde con una tarjeta blanca al centro: el mismo estilo del inicio de sesión del programa. */
@Composable
private fun Portada(subtitulo: String, contenido: @Composable ColumnScope.() -> Unit) {
    Box(
        Modifier.fillMaxSize().background(Colores.Marca).statusBarsPadding().imePadding()
            .verticalScroll(rememberScrollState()),
        contentAlignment = Alignment.Center,
    ) {
        Column(Modifier.padding(24.dp).widthIn(max = 460.dp), horizontalAlignment = Alignment.CenterHorizontally) {
            Text("GBP Colmado", color = Color.White, fontSize = 30.sp, fontWeight = FontWeight.Bold)
            Text(subtitulo, color = Color.White.copy(alpha = 0.85f), modifier = Modifier.padding(top = 4.dp, bottom = 24.dp))
            Card(shape = RoundedCornerShape(16.dp), modifier = Modifier.fillMaxWidth()) {
                Column(Modifier.padding(24.dp), verticalArrangement = Arrangement.spacedBy(14.dp)) { contenido() }
            }
        }
    }
}

@Composable
fun PantallaServidor(vm: AppViewModel, pedirPermisoRed: () -> Unit = {}) {
    Portada("Ventas, inventario y caja en un solo lugar") {
        Text("Conectar con el servidor", style = MaterialTheme.typography.titleLarge, fontWeight = FontWeight.Bold)
        if (vm.faltaPermisoRed) AvisoPermisoRed(pedirPermisoRed) else ServidoresEnLaRed(vm)
        HorizontalDivider()
        Text(
            "O escriba la dirección de la PC donde corre la API (la ve con ipconfig) o la del servidor en la nube. " +
                "La app solo funciona conectada: no guarda datos en el teléfono.",
            color = Colores.TextoTenue, fontSize = 14.sp,
        )
        OutlinedTextField(
            value = vm.servidor, onValueChange = { vm.servidor = it },
            label = { Text("Servidor") }, placeholder = { Text("192.168.1.10:5080") },
            singleLine = true, modifier = Modifier.fillMaxWidth(),
            keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Uri, imeAction = ImeAction.Go),
            keyboardActions = KeyboardActions(onGo = { vm.conectar() }),
        )
        BotonPrincipal("Conectar", vm.ocupado) { vm.conectar() }
    }
}

/** Android 17+: sin el permiso de red local la app no puede ver la PC del negocio. */
@Composable
private fun AvisoPermisoRed(pedirPermisoRed: () -> Unit) {
    val contexto = LocalContext.current
    OutlinedCard(shape = RoundedCornerShape(12.dp), modifier = Modifier.fillMaxWidth()) {
        Column(Modifier.padding(16.dp), verticalArrangement = Arrangement.spacedBy(8.dp)) {
            Text("Permita el acceso a la red local", fontWeight = FontWeight.Bold, fontSize = 16.sp)
            Text(
                "Este teléfono pide permiso para que la app se conecte a la PC del negocio en el Wi-Fi. " +
                    "Sin él no se puede buscar ni conectar con el servidor.",
                color = Colores.TextoTenue, fontSize = 14.sp,
            )
            Button(onClick = pedirPermisoRed, modifier = Modifier.fillMaxWidth()) { Text("Permitir") }
            TextButton(onClick = {
                contexto.startActivity(
                    Intent(Settings.ACTION_APPLICATION_DETAILS_SETTINGS, Uri.fromParts("package", contexto.packageName, null))
                )
            }) { Text("Si no aparece el aviso, ábralo en los Ajustes de la app > Permisos") }
        }
    }
}

/** Los servidores que la app encontró en el Wi-Fi: se toca uno para conectarse. */
@Composable
private fun ServidoresEnLaRed(vm: AppViewModel) {
    Row(verticalAlignment = Alignment.CenterVertically) {
        Text("Servidores en esta red", fontWeight = FontWeight.Bold, modifier = Modifier.weight(1f))
        if (vm.buscandoServidores) {
            CircularProgressIndicator(Modifier.size(18.dp), strokeWidth = 2.dp)
            Text("Buscando...", color = Colores.TextoTenue, fontSize = 14.sp, modifier = Modifier.padding(start = 8.dp))
        } else {
            TextButton(onClick = { vm.buscarServidores() }) { Text("Buscar de nuevo") }
        }
    }
    vm.servidoresEncontrados.forEach { s ->
        OutlinedCard(
            onClick = { vm.elegirServidor(s) }, enabled = !vm.ocupado,
            shape = RoundedCornerShape(12.dp), modifier = Modifier.fillMaxWidth(),
        ) {
            Row(Modifier.padding(horizontal = 16.dp, vertical = 12.dp), verticalAlignment = Alignment.CenterVertically) {
                Column(Modifier.weight(1f)) {
                    Text(s.negocio ?: s.equipo, fontWeight = FontWeight.Bold, fontSize = 16.sp)
                    Text(
                        if (s.negocio != null) "${s.equipo} · ${s.direccion}" else s.direccion,
                        color = Colores.TextoTenue, fontSize = 13.sp,
                    )
                    if (!s.baseDeDatos) Text("Sin base de datos", color = Colores.Rojo, fontSize = 13.sp)
                }
                Text("Conectar", color = Colores.Marca, fontWeight = FontWeight.Bold)
            }
        }
    }
    if (!vm.buscandoServidores) vm.avisoBusqueda?.let { Text(it, color = Colores.TextoTenue, fontSize = 14.sp) }
}

@Composable
fun PantallaLogin(vm: AppViewModel) {
    var contrasena by rememberSaveable { mutableStateOf("") }
    Portada("Conectado a ${vm.servidor}") {
        Text("Iniciar sesión", style = MaterialTheme.typography.titleLarge, fontWeight = FontWeight.Bold)
        OutlinedTextField(
            value = vm.usuario, onValueChange = { vm.usuario = it }, label = { Text("Usuario") },
            singleLine = true, modifier = Modifier.fillMaxWidth(),
            keyboardOptions = KeyboardOptions(imeAction = ImeAction.Next),
        )
        OutlinedTextField(
            value = contrasena, onValueChange = { contrasena = it }, label = { Text("Contraseña") },
            singleLine = true, modifier = Modifier.fillMaxWidth(),
            visualTransformation = PasswordVisualTransformation(),
            keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Password, imeAction = ImeAction.Go),
            keyboardActions = KeyboardActions(onGo = { vm.iniciarSesion(contrasena) }),
        )
        BotonPrincipal("Iniciar sesión", vm.ocupado) { vm.iniciarSesion(contrasena) }
        TextButton(onClick = { vm.cambiarServidor() }, modifier = Modifier.align(Alignment.CenterHorizontally)) {
            Text("Cambiar servidor")
        }
    }
}

@Composable
fun BotonPrincipal(texto: String, ocupado: Boolean, modifier: Modifier = Modifier.fillMaxWidth(), accion: () -> Unit) {
    Button(onClick = accion, enabled = !ocupado, modifier = modifier.height(52.dp), shape = RoundedCornerShape(10.dp)) {
        if (ocupado) CircularProgressIndicator(Modifier.size(22.dp), color = Color.White, strokeWidth = 2.dp)
        else Text(texto, fontWeight = FontWeight.Bold, fontSize = 16.sp)
    }
}

/** Pantalla que tapa todo cuando se pierde el servidor: sin conexión no se puede vender. */
@Composable
fun BloqueoSinConexion(mensaje: String, vm: AppViewModel) {
    Box(Modifier.fillMaxSize().background(Color(0xEE0F172A)), contentAlignment = Alignment.Center) {
        Card(Modifier.padding(24.dp).widthIn(max = 420.dp), shape = RoundedCornerShape(16.dp)) {
            Column(Modifier.padding(24.dp), verticalArrangement = Arrangement.spacedBy(12.dp)) {
                Text("Sin conexión con el servidor", style = MaterialTheme.typography.titleLarge, fontWeight = FontWeight.Bold, color = Colores.Rojo)
                Text(mensaje)
                Text(
                    "Revise que el teléfono esté en el Wi-Fi del negocio y que la API esté encendida. " +
                        "Mientras no vuelva la conexión no se puede vender. El carrito se conserva.",
                    color = Colores.TextoTenue, fontSize = 14.sp,
                )
                Spacer(Modifier.height(4.dp))
                BotonPrincipal("Reintentar", vm.ocupado) { vm.reintentarConexion() }
                TextButton(onClick = { vm.cambiarServidor() }, modifier = Modifier.align(Alignment.CenterHorizontally)) {
                    Text("Cambiar servidor")
                }
            }
        }
    }
}
