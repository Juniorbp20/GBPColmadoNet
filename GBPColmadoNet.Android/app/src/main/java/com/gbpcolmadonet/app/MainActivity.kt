package com.gbpcolmadonet.app

import androidx.compose.material3.AlertDialog
import androidx.compose.material3.BadgedBox
import androidx.compose.material3.Badge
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
import androidx.compose.material3.NavigationBar
import androidx.compose.material3.NavigationBarItem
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
import com.gbpcolmadonet.app.ui.PantallaCaja
import com.gbpcolmadonet.app.ui.PantallaClientes
import com.gbpcolmadonet.app.ui.PantallaComprobantes
import com.gbpcolmadonet.app.ui.PantallaDevoluciones
import com.gbpcolmadonet.app.ui.PantallaFiao
import com.gbpcolmadonet.app.ui.PantallaMas
import com.gbpcolmadonet.app.ui.compartirTexto
import com.gbpcolmadonet.app.ui.icono
import com.gbpcolmadonet.app.ui.PantallaInventario
import com.gbpcolmadonet.app.ui.PantallaLogin
import com.gbpcolmadonet.app.ui.PantallaPanel
import com.gbpcolmadonet.app.ui.PantallaServidor
import com.gbpcolmadonet.app.ui.PantallaVenta
import com.gbpcolmadonet.app.ui.PantallaVentas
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
        // Y se vuelve a contar lo agotado / por pedir (el número de la pestaña Inventario).
        vm.revisarStock()
    }

    LaunchedEffect(vm.aCompartir) {
        vm.aCompartir?.let { compartirTexto(contexto, it); vm.aCompartir = null }
    }

    LaunchedEffect(vm.error) {
        vm.error?.let { Toast.makeText(contexto, it, Toast.LENGTH_LONG).show(); vm.error = null }
    }

    Box(Modifier.fillMaxSize().background(Colores.Fondo)) {
        when (vm.pantalla) {
            Pantalla.Servidor -> PantallaServidor(vm) { pedirPermisoRed.launch(PermisoRedLocal.NOMBRE) }
            Pantalla.Login -> PantallaLogin(vm)
            else -> Column(Modifier.fillMaxSize()) {
                Barra(vm)
                Box(Modifier.weight(1f)) {
                    when (vm.pantalla) {
                        Pantalla.Venta -> PantallaVenta(vm)
                        Pantalla.Inventario -> PantallaInventario(vm)
                        Pantalla.Fiao -> PantallaFiao(vm)
                        Pantalla.Ventas -> PantallaVentas(vm)
                        Pantalla.Mas -> PantallaMas(vm)
                        Pantalla.Caja -> PantallaCaja(vm)
                        Pantalla.Clientes -> PantallaClientes(vm)
                        Pantalla.Devoluciones -> PantallaDevoluciones(vm)
                        Pantalla.Comprobantes -> PantallaComprobantes(vm)
                        else -> PantallaPanel(vm)
                    }
                }
                BarraSecciones(vm)
            }
        }
        vm.sinConexion?.let { if (vm.pantalla != Pantalla.Servidor) BloqueoSinConexion(it, vm) }
        DialogoActualizacion(vm)
        AvisoStock(vm)
    }

    // Atrás cierra el detalle abierto o vuelve a la primera sección; desde ahí no cierra la sesión por accidente.
    BackHandler(enabled = vm.sesion != null && vm.pantalla !in listOf(Pantalla.Servidor, Pantalla.Login)) { vm.atras() }
}

@Composable
private fun Barra(vm: AppViewModel) {
    val s = vm.sesion ?: return
    Row(
        Modifier.fillMaxWidth().background(Colores.Marca).statusBarsPadding().padding(start = 16.dp, end = 4.dp, top = 6.dp, bottom = 6.dp),
        verticalAlignment = Alignment.CenterVertically,
    ) {
        Column(Modifier.weight(1f)) {
            Text(vm.pantalla.titulo, color = Color.White, fontSize = 20.sp, fontWeight = FontWeight.Bold)
            Text("${s.usuario} · ${s.rol}", color = Color.White.copy(alpha = 0.8f), fontSize = 12.sp)
        }
        TextButton(onClick = { vm.cerrarSesion() }) { Text("Salir", color = Color.White) }
    }
}

/** Las secciones del rol, abajo. Con una sola sección no hace falta la barra. */
@Composable
private fun BarraSecciones(vm: AppViewModel) {
    val secciones = vm.secciones
    if (secciones.size < 2) return
    NavigationBar(containerColor = Color.White) {
        secciones.forEach { p ->
            NavigationBarItem(
                // Lo que se abre desde "Más" deja marcado "Más".
                selected = vm.pantalla == p || (p == Pantalla.Mas && vm.pantalla !in secciones),
                onClick = { vm.ir(p) },
                icon = {
                    val pendientes = if (p == Pantalla.Inventario) vm.alerta?.total ?: 0 else 0
                    if (pendientes > 0)
                        BadgedBox(badge = { Badge { Text(if (pendientes > 99) "99+" else pendientes.toString()) } }) { Text(icono(p), fontSize = 20.sp) }
                    else Text(icono(p), fontSize = 20.sp)
                },
                label = { Text(when (p) { Pantalla.Venta -> "Vender"; Pantalla.Ventas -> "Ventas"; else -> p.titulo }, fontSize = 12.sp) },
            )
        }
    }
}

/** Al entrar (admin y almacén): lo que está agotado o hay que pedir, una sola vez por sesión. */
@Composable
private fun AvisoStock(vm: AppViewModel) {
    val a = vm.alerta ?: return
    if (!vm.verAlerta) return
    AlertDialog(
        onDismissRequest = { vm.verAlerta = false },
        title = { Text(if (a.agotados > 0) "⚠️ Hay productos agotados" else "📦 Hay productos por pedir") },
        text = { Text(a.texto + " Revise la lista para hacer el pedido a tiempo.") },
        confirmButton = { TextButton(onClick = { vm.verPorPedir() }) { Text("Ver lista") } },
        dismissButton = { TextButton(onClick = { vm.verAlerta = false }) { Text("Luego") } },
    )
}

