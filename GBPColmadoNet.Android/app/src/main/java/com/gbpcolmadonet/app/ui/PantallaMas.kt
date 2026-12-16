package com.gbpcolmadonet.app.ui

import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.Card
import androidx.compose.material3.FilterChip
import androidx.compose.material3.HorizontalDivider
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.Switch
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.gbpcolmadonet.app.datos.AccionDevolucion
import com.gbpcolmadonet.app.datos.Cliente
import com.gbpcolmadonet.app.datos.LineaVendida
import com.gbpcolmadonet.app.logica.abreviatura
import com.gbpcolmadonet.app.logica.cantidad
import com.gbpcolmadonet.app.logica.dinero
import com.gbpcolmadonet.app.logica.corta
import com.gbpcolmadonet.app.logica.fechaHora

fun icono(p: Pantalla) = when (p) {
    Pantalla.Venta -> "🛒"
    Pantalla.Inventario -> "📦"
    Pantalla.Fiao -> "📒"
    Pantalla.Ventas -> "🧾"
    Pantalla.Panel -> "📊"
    Pantalla.Caja -> "💵"
    Pantalla.Clientes -> "👥"
    Pantalla.Devoluciones -> "↩️"
    Pantalla.Comprobantes -> "🏛️"
    else -> "☰"
}

private fun descripcion(p: Pantalla) = when (p) {
    Pantalla.Caja -> "Abrir la caja y hacer el cuadre"
    Pantalla.Ventas -> "Facturas de cualquier día"
    Pantalla.Clientes -> "Registrar y editar clientes"
    Pantalla.Devoluciones -> "Devolver o cambiar artículos de una factura"
    Pantalla.Comprobantes -> "Rangos de NCF de la DGII y cuántos quedan"
    else -> ""
}

/** "Más": lo que no cabe en la barra de abajo. */
@Composable
fun PantallaMas(vm: AppViewModel) {
    Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState()).padding(16.dp), verticalArrangement = Arrangement.spacedBy(10.dp)) {
        vm.extras.forEach { p ->
            Card(onClick = { vm.ir(p) }, shape = RoundedCornerShape(12.dp), modifier = Modifier.fillMaxWidth()) {
                Row(Modifier.padding(16.dp), verticalAlignment = Alignment.CenterVertically) {
                    Text(icono(p), fontSize = 26.sp)
                    Column(Modifier.padding(start = 14.dp)) {
                        Text(p.titulo, fontWeight = FontWeight.Bold, fontSize = 17.sp)
                        Text(descripcion(p), color = Colores.TextoTenue, fontSize = 13.sp)
                    }
                }
            }
        }
        Text("Cuadra POS ${vm.versionApp}", color = Colores.TextoTenue, fontSize = 12.sp, modifier = Modifier.padding(top = 12.dp))
        TextButton(onClick = { vm.revisarActualizacion(forzar = true) }) { Text("Buscar actualización") }
    }
}

// ---------- Caja ----------

@Composable
fun PantallaCaja(vm: AppViewModel) {
    val c = vm.caja
    var monto by remember(c?.abierta) { mutableStateOf("") }
    Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState()).padding(16.dp), verticalArrangement = Arrangement.spacedBy(12.dp)) {
        when {
            c == null -> Aviso("Consultando la caja… Si no carga, actualice Cuadra POS en la PC.")
            !c.abierta -> {
                Text("La caja está cerrada", fontSize = 20.sp, fontWeight = FontWeight.Bold)
                Text("Escriba el efectivo con que empieza el turno.", color = Colores.TextoTenue)
                OutlinedTextField(value = monto, onValueChange = { monto = it }, singleLine = true, label = { Text("Monto inicial RD$") },
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal), modifier = Modifier.fillMaxWidth())
                BotonPrincipal("Abrir caja", vm.ocupado) { vm.abrirCaja(leerMonto(monto)) }
            }
            else -> {
                Text("Caja abierta desde ${fechaHora(c.fechaApertura)}", color = Colores.TextoTenue)
                Card(shape = RoundedCornerShape(12.dp), modifier = Modifier.fillMaxWidth()) {
                    Column(Modifier.padding(16.dp), verticalArrangement = Arrangement.spacedBy(6.dp)) {
                        Renglon("Monto inicial", c.montoInicial.dinero())
                        Renglon("Ventas en efectivo", c.ventasEfectivo.dinero())
                        Renglon("Abonos recibidos", c.abonos.dinero())
                        Renglon("Ventas a crédito (no entran)", c.ventasCredito.dinero(), color = Colores.TextoTenue)
                        HorizontalDivider()
                        Renglon("Debe haber en caja", "RD$ ${c.esperado.dinero()}", fuerte = true)
                    }
                }
                Text("Cuadre de caja", fontWeight = FontWeight.Bold)
                OutlinedTextField(value = monto, onValueChange = { monto = it }, singleLine = true, label = { Text("Efectivo contado RD$") },
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal), modifier = Modifier.fillMaxWidth())
                leerMonto(monto)?.let { real ->
                    val d = real - c.esperado
                    val (texto, color) = when {
                        d.signum() < 0 -> "Faltante" to Colores.Rojo
                        d.signum() > 0 -> "Sobrante" to Colores.Verde
                        else -> "Caja cuadrada" to Colores.Marca
                    }
                    Text("$texto: RD$ ${d.abs().dinero()}", color = color, fontSize = 20.sp, fontWeight = FontWeight.Bold)
                }
                BotonPrincipal("Cerrar caja", vm.ocupado) { vm.cerrarCaja(leerMonto(monto)) }
                OutlinedButton(onClick = { vm.cargarCaja() }, modifier = Modifier.fillMaxWidth()) { Text("Actualizar") }
            }
        }
        CuadresRecientes(vm)
    }
    vm.cajaCerrada?.let { r ->
        AlertDialog(
            onDismissRequest = { vm.cajaCerrada = null },
            title = { Text("Caja cerrada") },
            text = {
                Column(verticalArrangement = Arrangement.spacedBy(6.dp)) {
                    Renglon("Esperado", r.esperado.dinero())
                    Renglon("Entregado", r.entregado.dinero())
                    Renglon(when { r.diferencia.signum() < 0 -> "Faltante"; r.diferencia.signum() > 0 -> "Sobrante"; else -> "Diferencia" },
                        r.diferencia.abs().dinero(), fuerte = true,
                        color = when { r.diferencia.signum() < 0 -> Colores.Rojo; r.diferencia.signum() > 0 -> Colores.Verde; else -> Colores.Texto })
                }
            },
            confirmButton = { TextButton(onClick = { vm.cajaCerrada = null }) { Text("Listo") } },
            dismissButton = { TextButton(onClick = { vm.compartirCuadre(r.cierreId) }) { Text("Compartir cuadre") } },
        )
    }
}

/** Los cuadres de los últimos días, para mandarlos por WhatsApp al dueño. */
@Composable
private fun CuadresRecientes(vm: AppViewModel) {
    val lista = vm.cierres ?: return
    Text(if (vm.sesion?.esAdmin == true) "Cuadres de los últimos 7 días" else "Mis cuadres de los últimos 7 días",
        fontWeight = FontWeight.Bold, modifier = Modifier.padding(top = 8.dp))
    if (lista.isEmpty()) Text("Todavía no hay cuadres cerrados.", color = Colores.TextoTenue)
    lista.forEach { c ->
        Card(shape = RoundedCornerShape(12.dp), modifier = Modifier.fillMaxWidth()) {
            Row(Modifier.padding(start = 16.dp, top = 8.dp, bottom = 8.dp, end = 4.dp), verticalAlignment = Alignment.CenterVertically) {
                Column(Modifier.weight(1f)) {
                    Text("${c.cajero ?: "Caja"} · ${fechaHora(c.cierre)}", fontWeight = FontWeight.SemiBold, fontSize = 14.sp)
                    val d = c.diferencia ?: java.math.BigDecimal.ZERO
                    Text(
                        "Esperado RD$ ${c.esperado.dinero()} · " + when {
                            d.signum() < 0 -> "faltan RD$ ${d.negate().dinero()}"
                            d.signum() > 0 -> "sobran RD$ ${d.dinero()}"
                            else -> "cuadró"
                        },
                        color = when { d.signum() < 0 -> Colores.Rojo; d.signum() > 0 -> Colores.Verde; else -> Colores.TextoTenue },
                        fontSize = 13.sp,
                    )
                }
                TextButton(onClick = { vm.compartirCuadre(c.cierreId) }) { Text("Compartir") }
            }
        }
    }
}

// ---------- Comprobantes fiscales ----------

@Composable
fun PantallaComprobantes(vm: AppViewModel) {
    val info = vm.comprobantes
    var tipo by remember { mutableStateOf("B02") }
    var desde by remember { mutableStateOf("") }
    var hasta by remember { mutableStateOf("") }
    var vence by remember { mutableStateOf("") }
    Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState()).padding(16.dp), verticalArrangement = Arrangement.spacedBy(10.dp)) {
        Text("Al cobrar se elige el comprobante y el sistema pone el próximo número. B02 es para el consumidor final; " +
            "B01 pide el RNC y la razón social del cliente.", color = Colores.TextoTenue, fontSize = 13.sp)
        if (info == null) { Aviso("Cargando…"); return@Column }
        info.avisos.forEach { Text("⚠️ $it", color = if ("agotada" in it || "venció" in it) Colores.Rojo else Colores.Ambar, fontWeight = FontWeight.SemiBold) }

        if (info.secuencias.isEmpty()) Text("No hay rangos registrados. Sin ellos las ventas salen sin comprobante.", color = Colores.TextoTenue)
        info.secuencias.forEach { s ->
            Card(shape = RoundedCornerShape(12.dp), modifier = Modifier.fillMaxWidth()) {
                Row(Modifier.padding(16.dp), verticalAlignment = Alignment.CenterVertically) {
                    Column(Modifier.weight(1f), verticalArrangement = Arrangement.spacedBy(2.dp)) {
                        Text("${s.tipo} · ${ncf(s.tipo, s.desde)} a ${ncf(s.tipo, s.hasta)}", fontWeight = FontWeight.SemiBold, fontSize = 14.sp)
                        Text(if (s.restantes > 0) "Próximo: ${ncf(s.tipo, s.siguiente)} · quedan ${s.restantes}" else "Agotada",
                            color = Colores.TextoTenue, fontSize = 13.sp)
                        val vence = s.vence?.take(10)?.let { runCatching { java.time.LocalDate.parse(it).corta() }.getOrNull() }
                        Text("Vence: ${vence ?: "no vence"}",
                            color = Colores.TextoTenue, fontSize = 13.sp)
                        s.aviso?.let { Text(it, color = Colores.Ambar, fontSize = 13.sp) }
                    }
                    Switch(checked = s.activa, onCheckedChange = { vm.activarSecuencia(s.secuenciaNcfId, it) })
                }
            }
        }

        Text("Registrar un rango nuevo", fontWeight = FontWeight.Bold, modifier = Modifier.padding(top = 8.dp))
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
            info.tipos.sortedByDescending { it.tipo }.forEach { t ->
                FilterChip(selected = tipo == t.tipo, onClick = { tipo = t.tipo }, label = { Text("${t.tipo} · ${if (t.tipo == "B02") "Consumo" else "Crédito fiscal"}") })
            }
        }
        Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
            OutlinedTextField(value = desde, onValueChange = { desde = it.filter(Char::isDigit) }, singleLine = true, label = { Text("Desde") },
                keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Number), modifier = Modifier.weight(1f))
            OutlinedTextField(value = hasta, onValueChange = { hasta = it.filter(Char::isDigit) }, singleLine = true, label = { Text("Hasta") },
                keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Number), modifier = Modifier.weight(1f))
        }
        OutlinedTextField(value = vence, onValueChange = { vence = it }, singleLine = true, label = { Text("Vence (dd/mm/aaaa, opcional)") },
            keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Number), modifier = Modifier.fillMaxWidth())
        BotonPrincipal("Registrar rango", vm.ocupado) {
            val fecha = vence.trim().takeIf { it.isNotEmpty() }?.let {
                runCatching { java.time.LocalDate.parse(it, java.time.format.DateTimeFormatter.ofPattern("d/M/yyyy")) }.getOrNull()
                    ?: run { vm.error = "La fecha de vencimiento debe ser como 31/12/2027."; return@BotonPrincipal }
            }
            vm.agregarSecuencia(tipo, desde, hasta, fecha) { desde = ""; hasta = ""; vence = "" }
        }
    }
}

/** B02 + 1 → "B0200000001" */
private fun ncf(tipo: String, n: Long) = tipo + n.toString().padStart(8, '0')

// ---------- Clientes ----------

@Composable
fun PantallaClientes(vm: AppViewModel) {
    val lista = vm.listaClientes
    Column(Modifier.fillMaxSize()) {
        Row(verticalAlignment = Alignment.CenterVertically) {
            Column(Modifier.weight(1f)) { Buscador(vm.cliTexto, vm::buscarClientes, "Buscar por nombre o teléfono", vm) }
            TextButton(onClick = { vm.clienteEditado = Cliente(0, "") }, modifier = Modifier.padding(end = 8.dp)) { Text("+ Nuevo") }
        }
        LazyColumn(Modifier.weight(1f)) {
            when {
                lista == null -> item { Aviso("Cargando…") }
                lista.isEmpty() -> item { Aviso("Sin clientes.") }
            }
            items(lista.orEmpty(), key = { it.clienteId }) { c ->
                Row(Modifier.fillMaxWidth().clickable { vm.clienteEditado = c }.padding(horizontal = 16.dp, vertical = 12.dp)) {
                    Column(Modifier.weight(1f)) {
                        Text(c.nombre, fontWeight = FontWeight.SemiBold, color = if (c.activo) Colores.Texto else Colores.TextoTenue)
                        Text(c.telefono ?: "sin teléfono", color = Colores.TextoTenue, fontSize = 13.sp)
                    }
                    if (!c.activo) Text("Inactivo", color = Colores.Rojo, fontSize = 12.sp)
                }
                HorizontalDivider()
            }
        }
    }
    vm.clienteEditado?.let { DialogoCliente(it, vm) }
}

@Composable
private fun DialogoCliente(c: Cliente, vm: AppViewModel) {
    var nombre by remember { mutableStateOf(c.nombre) }
    var telefono by remember { mutableStateOf(c.telefono.orEmpty()) }
    var activo by remember { mutableStateOf(c.activo) }
    AlertDialog(
        onDismissRequest = { vm.clienteEditado = null },
        title = { Text(if (c.clienteId == 0) "Nuevo cliente" else "Editar cliente") },
        text = {
            Column(verticalArrangement = Arrangement.spacedBy(10.dp)) {
                OutlinedTextField(value = nombre, onValueChange = { nombre = it }, singleLine = true, label = { Text("Nombre") })
                OutlinedTextField(value = telefono, onValueChange = { telefono = it }, singleLine = true, label = { Text("Teléfono") },
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Phone))
                if (c.clienteId != 0) Row(verticalAlignment = Alignment.CenterVertically) {
                    Text("Activo (se le puede fiar)", modifier = Modifier.weight(1f))
                    Switch(checked = activo, onCheckedChange = { activo = it })
                }
            }
        },
        confirmButton = {
            TextButton(enabled = !vm.ocupado, onClick = { vm.guardarCliente(nombre, telefono, activo) }) { Text("Guardar", fontWeight = FontWeight.Bold) }
        },
        dismissButton = { TextButton(onClick = { vm.clienteEditado = null }) { Text("Cancelar") } },
    )
}

// ---------- Devoluciones ----------

@Composable
fun PantallaDevoluciones(vm: AppViewModel) {
    var numero by remember { mutableStateOf("") }
    var linea by remember { mutableStateOf<LineaVendida?>(null) }
    val factura = vm.facturaDevolver
    LazyColumn(Modifier.fillMaxSize(), contentPadding = PaddingValues(16.dp), verticalArrangement = Arrangement.spacedBy(10.dp)) {
        if (factura == null) {
            item {
                Text("Escriba el número de la factura (sale impreso arriba).", color = Colores.TextoTenue)
                Row(verticalAlignment = Alignment.CenterVertically) {
                    OutlinedTextField(value = numero, onValueChange = { numero = it }, singleLine = true, label = { Text("Factura #") },
                        keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Number), modifier = Modifier.weight(1f))
                    TextButton(onClick = { vm.buscarFactura(numero) }) { Text("Buscar") }
                }
            }
            item { Text("Últimas devoluciones", fontWeight = FontWeight.Bold, modifier = Modifier.padding(top = 8.dp)) }
            val lista = vm.devoluciones
            if (lista == null) item { Aviso("Cargando…") } else if (lista.isEmpty()) item { Aviso("No hay devoluciones.") }
            items(lista.orEmpty(), key = { it.devolucionId }) { d ->
                Column(Modifier.fillMaxWidth().padding(vertical = 4.dp)) {
                    Row {
                        Text("${d.producto ?: "Producto"} × ${d.cantidad.cantidad()}", fontWeight = FontWeight.SemiBold, modifier = Modifier.weight(1f))
                        Text("RD$ ${d.reembolso.dinero()}")
                    }
                    Text(listOfNotNull("Factura #${d.ventaId}", fechaHora(d.fecha), d.usuario, d.estado).joinToString(" · "),
                        color = Colores.TextoTenue, fontSize = 12.sp)
                    d.motivo?.let { Text(it, color = Colores.TextoTenue, fontSize = 12.sp) }
                }
                HorizontalDivider()
            }
        } else {
            item {
                TextButton(onClick = { vm.atras() }) { Text("← Otra factura") }
                Text("Factura #${factura.ventaId}", fontSize = 20.sp, fontWeight = FontWeight.Bold)
                Text("Toque el artículo que devuelve.", color = Colores.TextoTenue)
            }
            item { DetalleFactura(factura) { i -> linea = factura.lineas[i] } }
        }
    }
    linea?.let { l -> factura?.let { DialogoDevolucion(l, vm) { linea = null } } }
}

@Composable
private fun DialogoDevolucion(l: LineaVendida, vm: AppViewModel, cerrar: () -> Unit) {
    val disponible = (l.cantidad - l.devuelto).max(java.math.BigDecimal.ZERO)
    var cantidad by remember { mutableStateOf(disponible.cantidad()) }
    var accion by remember { mutableStateOf(AccionDevolucion.DEVOLVER) }
    var motivo by remember { mutableStateOf("") }
    AlertDialog(
        onDismissRequest = cerrar,
        title = { Text("Devolver ${l.producto}") },
        text = {
            Column(verticalArrangement = Arrangement.spacedBy(10.dp)) {
                if (disponible.signum() <= 0) {
                    Text("Este artículo ya se devolvió completo.", color = Colores.Rojo)
                    return@Column
                }
                Text("Se puede devolver hasta ${disponible.cantidad()} ${abreviatura(l.seVendePor)}.", color = Colores.TextoTenue)
                OutlinedTextField(value = cantidad, onValueChange = { cantidad = it }, singleLine = true, label = { Text("Cantidad") },
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal))
                Text("¿Qué pasa con la mercancía?", fontWeight = FontWeight.SemiBold)
                listOf(
                    AccionDevolucion.DEVOLVER to "Vuelve al inventario",
                    AccionDevolucion.CAMBIO to "Cambio por uno nuevo",
                    AccionDevolucion.DESECHAR to "Se desecha (dañado)",
                ).forEach { (valor, texto) ->
                    FilterChip(selected = accion == valor, onClick = { accion = valor }, label = { Text(texto) })
                }
                OutlinedTextField(value = motivo, onValueChange = { motivo = it }, label = { Text("Motivo") })
                leerMonto(cantidad)?.let { Text("Reembolso: RD$ ${(l.precio * it).dinero()}", fontWeight = FontWeight.Bold) }
            }
        },
        confirmButton = {
            if (disponible.signum() > 0) TextButton(enabled = !vm.ocupado, onClick = { vm.devolver(l, leerMonto(cantidad), accion, motivo, cerrar) }) {
                Text("Registrar", fontWeight = FontWeight.Bold)
            }
        },
        dismissButton = { TextButton(onClick = cerrar) { Text("Cancelar") } },
    )
}
