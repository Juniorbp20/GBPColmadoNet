package com.gbpcolmadonet.app

import android.os.Bundle
import android.widget.Toast
import androidx.activity.ComponentActivity
import androidx.activity.compose.BackHandler
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.contract.ActivityResultContracts
import androidx.activity.compose.setContent
import androidx.activity.enableEdgeToEdge
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.statusBarsPadding
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import androidx.lifecycle.Lifecycle
import androidx.lifecycle.compose.LifecycleEventEffect
import androidx.lifecycle.viewmodel.compose.viewModel
import com.gbpcolmadonet.app.datos.PermisoRedLocal
import com.gbpcolmadonet.app.ui.AppViewModel
import com.gbpcolmadonet.app.ui.BloqueoSinConexion
import com.gbpcolmadonet.app.ui.Colores
import com.gbpcolmadonet.app.ui.DialogoActualizacion
import com.gbpcolmadonet.app.ui.Pantalla
import com.gbpcolmadonet.app.ui.PantallaLogin
import com.gbpcolmadonet.app.ui.PantallaPanel
import com.gbpcolmadonet.app.ui.PantallaServidor
import com.gbpcolmadonet.app.ui.PantallaVenta
import com.gbpcolmadonet.app.ui.TemaColmado

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        setContent { TemaColmado { App(viewModel()) } }
    }
}

@Composable
fun App(vm: AppViewModel) {
    val contexto = LocalContext.current
    // Android 17+: se pide el permiso de red local al abrir; sin él no se ve la PC del negocio.
    val pedirPermisoRed = rememberLauncherForActivityResult(ActivityResultContracts.RequestPermission()) { vm.permisoRedRespondido(it) }
    LaunchedEffect(Unit) { if (vm.faltaPermisoRed) pedirPermisoRed.launch(PermisoRedLocal.NOMBRE) }
    // Al volver de los Ajustes del teléfono se revisa si ya lo concedieron.
    LifecycleEventEffect(Lifecycle.Event.ON_RESUME) {
        if (vm.faltaPermisoRed && !PermisoRedLocal.falta(contexto)) vm.permisoRedRespondido(true)
        // Cada vez que la app vuelve al frente se revisa si hay versión nueva en GitHub.
        vm.revisarActualizacion()
    }

    LaunchedEffect(vm.error) {
        vm.error?.let { Toast.makeText(contexto, it, Toast.LENGTH_LONG).show(); vm.error = null }
    }

    Box(Modifier.fillMaxSize().background(Colores.Fondo)) {
        when (vm.pantalla) {
            Pantalla.Servidor -> PantallaServidor(vm) { pedirPermisoRed.launch(PermisoRedLocal.NOMBRE) }
            Pantalla.Login -> PantallaLogin(vm)
            Pantalla.Venta, Pantalla.Panel -> Column(Modifier.fillMaxSize()) {
                Barra(vm)
                if (vm.pantalla == Pantalla.Venta) PantallaVenta(vm) else PantallaPanel(vm)
            }
        }
        vm.sinConexion?.let { if (vm.pantalla != Pantalla.Servidor) BloqueoSinConexion(it, vm) }
        DialogoActualizacion(vm)
    }

    // Atrás desde el panel vuelve a la venta; desde la venta no cierra la sesión por accidente.
    BackHandler(enabled = vm.pantalla == Pantalla.Panel && vm.sesion?.puedeVender == true) { vm.ir(Pantalla.Venta) }
}

@Composable
private fun Barra(vm: AppViewModel) {
    val s = vm.sesion ?: return
    Row(
        Modifier.fillMaxWidth().background(Colores.Marca).statusBarsPadding().padding(start = 16.dp, end = 4.dp, top = 6.dp, bottom = 6.dp),
        verticalAlignment = Alignment.CenterVertically,
    ) {
        Column(Modifier.weight(1f)) {
            Text(if (vm.pantalla == Pantalla.Venta) "Venta rápida" else "Panel principal", color = Color.White, fontSize = 20.sp, fontWeight = FontWeight.Bold)
            Text("${s.usuario} · ${s.rol}", color = Color.White.copy(alpha = 0.8f), fontSize = 12.sp)
        }
        if (s.esAdmin && s.puedeVender) {
            val otra = if (vm.pantalla == Pantalla.Venta) Pantalla.Panel else Pantalla.Venta
            TextButton(onClick = { vm.ir(otra) }) { Text(if (otra == Pantalla.Panel) "Panel" else "Vender", color = Color.White) }
        }
        TextButton(onClick = { vm.cerrarSesion() }) { Text("Salir", color = Color.White) }
    }
}
