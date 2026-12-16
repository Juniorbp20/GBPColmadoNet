package com.gbpcolmadonet.app.ui

import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.ExperimentalLayoutApi
import androidx.compose.foundation.layout.FlowRow
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.Card
import androidx.compose.material3.FilterChip
import androidx.compose.material3.HorizontalDivider
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.OutlinedTextField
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
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.gbpcolmadonet.app.datos.FichaProducto
import com.gbpcolmadonet.app.datos.Movimiento
import com.gbpcolmadonet.app.datos.Producto
import com.gbpcolmadonet.app.logica.abreviatura
import com.gbpcolmadonet.app.logica.cantidad
import com.gbpcolmadonet.app.logica.dinero
import com.gbpcolmadonet.app.logica.fechaHora

/** Inventario: lo que hay que pedir, lo que se espera recibir y el stock de cualquier producto. */
@Composable
fun PantallaInventario(vm: AppViewModel) {
    vm.productoNuevo?.let { FormProducto(it, vm); return }
    vm.productoInv?.let { FichaInventario(it, vm); return }
    Column(Modifier.fillMaxSize()) {
        Buscador(vm.invTexto, vm::buscarInventario, "Buscar producto o código", vm, vm::inventarioPorCodigo)
        Row(Modifier.fillMaxWidth().padding(horizontal = 12.dp), horizontalArrangement = Arrangement.spacedBy(8.dp),
            verticalAlignment = Alignment.CenterVertically) {
            if (vm.invTexto.isBlank()) FiltroInventario.entries.forEach { f ->
                FilterChip(selected = vm.invFiltro == f, onClick = { vm.filtrarInventario(f) }, label = { Text(f.titulo) })
            }
            androidx.compose.foundation.layout.Spacer(Modifier.weight(1f))
            TextButton(onClick = { vm.nuevoProducto(vm.invTexto.trim().takeIf { t -> t.all(Char::isDigit) }.orEmpty()) }) { Text("+ Nuevo") }
        }
        LazyColumn(Modifier.weight(1f)) {
            if (vm.inventario.isEmpty()) item {
                Aviso(when {
                    vm.invTexto.isNotBlank() -> "Sin resultados."
                    vm.invFiltro == FiltroInventario.PorPedir -> "No hay productos por pedir. Todo en orden."
                    vm.invFiltro == FiltroInventario.PorRecibir -> "No se espera mercancía."
                    else -> "No hay productos."
                })
            }
            items(vm.inventario, key = { it.productoId }) { p ->
                FilaInventario(p) { vm.abrirProducto(p) }
                HorizontalDivider()
            }
        }
    }
}

@Composable
private fun FilaInventario(p: Producto, alTocar: () -> Unit) {
    val agotado = p.stock.signum() <= 0
    val color = when { agotado -> Colores.Rojo; p.porPedir -> Colores.Ambar; else -> Colores.Verde }
    Row(
        Modifier.fillMaxWidth().clickable(onClick = alTocar).padding(horizontal = 16.dp, vertical = 12.dp),
        verticalAlignment = Alignment.CenterVertically,
    ) {
        Column(Modifier.weight(1f)) {
            Text(p.nombre, fontWeight = FontWeight.SemiBold, maxLines = 1, overflow = TextOverflow.Ellipsis)
            Text(listOfNotNull(p.codigo ?: "sin código", p.categoria, "RD$ ${p.precioFinal.dinero()}").joinToString(" · "),
                color = Colores.TextoTenue, fontSize = 13.sp, maxLines = 1, overflow = TextOverflow.Ellipsis)
        }
        Column(horizontalAlignment = Alignment.End) {
            Text(if (agotado) "Agotado" else "${p.stock.cantidad()} ${abreviatura(p.seVendePor)}", color = color, fontWeight = FontWeight.Bold)
            Text("mín. ${p.stockMinimo.cantidad()}", color = Colores.TextoTenue, fontSize = 12.sp)
        }
    }
}

private enum class Operacion(val titulo: String, val accion: String) {
    Entrada("Registrar entrada", "entrada"), Salida("Sacar del inventario", "salida"),
    Paquete("Abrir paquetes", "abrir-paquete"), PorRecibir("Mercancía por recibir", "por-recibir"),
}

/** Ficha del producto: stock, lo que se espera, acciones y los últimos movimientos. */
@OptIn(ExperimentalLayoutApi::class)
@Composable
private fun FichaInventario(f: FichaProducto, vm: AppViewModel) {
    val p = f.producto
    val admin = vm.sesion?.esAdmin == true
    var operacion by remember { mutableStateOf<Operacion?>(null) }
    var editarPrecio by remember { mutableStateOf(false) }
    val u = abreviatura(p.seVendePor)

    LazyColumn(Modifier.fillMaxSize(), contentPadding = androidx.compose.foundation.layout.PaddingValues(16.dp),
        verticalArrangement = Arrangement.spacedBy(12.dp)) {
        item {
            TextButton(onClick = { vm.cerrarProducto() }) { Text("← Volver a la lista") }
            Text(p.nombre, fontSize = 22.sp, fontWeight = FontWeight.Bold)
            Text(listOfNotNull(p.codigo ?: "sin código", p.categoria, f.proveedor).joinToString(" · "), color = Colores.TextoTenue)
        }
        item {
            Row(horizontalArrangement = Arrangement.spacedBy(12.dp)) {
                Tarjeta("En stock", "${p.stock.cantidad()} $u", "mínimo ${p.stockMinimo.cantidad()}",
                    when { p.stock.signum() <= 0 -> Colores.Rojo; p.porPedir -> Colores.Ambar; else -> Colores.Verde }, Modifier.weight(1f))
                Tarjeta("Precio", "RD$ ${p.precioFinal.dinero()}",
                    if (f.precioCompra != null) "costo RD$ ${f.precioCompra.dinero()}" else "con ITBIS", Colores.Marca, Modifier.weight(1f))
            }
        }
        if (f.hayPorRecibir) item {
            Card(shape = RoundedCornerShape(12.dp), modifier = Modifier.fillMaxWidth()) {
                Column(Modifier.background(if (f.conteoBloqueado) Colores.Rojo.copy(alpha = 0.08f) else Colores.Ambar.copy(alpha = 0.08f)).padding(14.dp)) {
                    Text("Mercancía por recibir", fontWeight = FontWeight.Bold)
                    if (f.cantidadPorRecibir != null) Text("Se esperan ${f.cantidadPorRecibir.cantidad()} $u.")
                    else Text("Cuente lo que llegó y regístrelo en Entrada.", color = Colores.TextoTenue)
                    when {
                        f.conteoBloqueado -> Text("Entrada bloqueada: el conteo no coincidió 3 veces." +
                            (f.ultimoConteoFallido?.let { " Último conteo: ${it.cantidad()}." } ?: ""), color = Colores.Rojo)
                        f.conteosRestantes < 3 -> Text("Quedan ${f.conteosRestantes} intento(s) de conteo.", color = Colores.Ambar)
                    }
                    if (admin && f.conteoBloqueado) TextButton(onClick = { vm.desbloquearConteo() }) { Text("Desbloquear conteo") }
                }
            }
        }
        item {
            FlowRow(horizontalArrangement = Arrangement.spacedBy(8.dp), verticalArrangement = Arrangement.spacedBy(8.dp)) {
                if (f.hayPorRecibir && !f.conteoBloqueado) OutlinedButton(onClick = { operacion = Operacion.Entrada }) { Text("Entrada") }
                OutlinedButton(onClick = { operacion = Operacion.Salida }) { Text("Salida") }
                if (f.paqueteAbreEn != null) OutlinedButton(onClick = { operacion = Operacion.Paquete }) { Text("Abrir paquete") }
                if (admin) {
                    OutlinedButton(onClick = { operacion = Operacion.PorRecibir }) { Text("Por recibir") }
                    OutlinedButton(onClick = { editarPrecio = true }) { Text("Precio y mínimo") }
                }
            }
        }
        item { Text("Últimos movimientos", fontWeight = FontWeight.Bold) }
        if (f.movimientos.isEmpty()) item { Text("Sin movimientos.", color = Colores.TextoTenue) }
        items(f.movimientos) { m -> FilaMovimiento(m, u); HorizontalDivider() }
    }

    operacion?.let { op -> DialogoOperacion(op, f, vm) { operacion = null } }
    if (editarPrecio) DialogoPrecio(f, vm) { editarPrecio = false }
}

@Composable
private fun FilaMovimiento(m: Movimiento, u: String) {
    val entra = m.cantidad.signum() > 0
    Row(Modifier.fillMaxWidth().padding(vertical = 4.dp), verticalAlignment = Alignment.CenterVertically) {
        Column(Modifier.weight(1f)) {
            Text(m.tipo + (m.ventaId?.let { " #$it" } ?: ""), fontWeight = FontWeight.SemiBold)
            Text(listOfNotNull(fechaHora(m.fecha), m.usuario, m.nota).joinToString(" · "), color = Colores.TextoTenue, fontSize = 12.sp,
                maxLines = 2, overflow = TextOverflow.Ellipsis)
        }
        Column(horizontalAlignment = Alignment.End) {
            Text((if (entra) "+" else "") + m.cantidad.cantidad(), color = if (entra) Colores.Verde else Colores.Rojo, fontWeight = FontWeight.Bold)
            Text("queda ${m.stockResultante.cantidad()} $u", color = Colores.TextoTenue, fontSize = 12.sp)
        }
    }
}

@Composable
private fun DialogoOperacion(op: Operacion, f: FichaProducto, vm: AppViewModel, cerrar: () -> Unit) {
    var cantidad by remember { mutableStateOf(if (op == Operacion.PorRecibir) f.cantidadPorRecibir?.cantidad().orEmpty() else "") }
    var motivo by remember { mutableStateOf("") }
    val u = abreviatura(f.producto.seVendePor)
    AlertDialog(
        onDismissRequest = cerrar,
        title = { Text(op.titulo) },
        text = {
            Column(verticalArrangement = Arrangement.spacedBy(10.dp)) {
                Text(when (op) {
                    Operacion.Entrada -> "Cuente lo que llegó de ${f.producto.nombre}. Debe coincidir con lo pedido."
                    Operacion.Salida -> "Mercancía dañada, vencida o de consumo. Hay ${f.producto.stock.cantidad()} $u."
                    Operacion.Paquete -> "Las unidades pasan a ${f.paqueteAbreEn}. Hay ${f.producto.stock.cantidad()} paquete(s)."
                    Operacion.PorRecibir -> "Cuánto se espera que llegue. Escriba 0 para cancelarlo."
                }, color = Colores.TextoTenue)
                OutlinedTextField(
                    value = cantidad, onValueChange = { cantidad = it }, singleLine = true,
                    label = { Text(if (op == Operacion.Paquete) "Paquetes" else "Cantidad ($u)") },
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal),
                )
                if (op == Operacion.Salida) OutlinedTextField(value = motivo, onValueChange = { motivo = it }, label = { Text("Motivo") })
            }
        },
        confirmButton = {
            TextButton(enabled = !vm.ocupado, onClick = {
                if (op == Operacion.Salida && motivo.isBlank()) vm.error = "Escriba el motivo de la salida."
                else vm.moverInventario(op.accion, leerMonto(cantidad), motivo.takeIf { op == Operacion.Salida }, cerrar)
            }) { Text("Guardar", fontWeight = FontWeight.Bold) }
        },
        dismissButton = { TextButton(onClick = cerrar) { Text("Cancelar") } },
    )
}

@Composable
private fun DialogoPrecio(f: FichaProducto, vm: AppViewModel, cerrar: () -> Unit) {
    var precio by remember { mutableStateOf(f.producto.precio.toPlainString()) }
    var minimo by remember { mutableStateOf(f.producto.stockMinimo.cantidad()) }
    val tasa = f.producto.tasaItbis
    AlertDialog(
        onDismissRequest = cerrar,
        title = { Text("Precio y mínimo") },
        text = {
            Column(verticalArrangement = Arrangement.spacedBy(10.dp)) {
                OutlinedTextField(value = precio, onValueChange = { precio = it }, singleLine = true,
                    label = { Text("Precio de venta sin ITBIS (RD$)") }, keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal))
                leerMonto(precio)?.let {
                    val final = it + it * tasa / java.math.BigDecimal(100)
                    Text("Con ITBIS (${tasa.cantidad()}%): RD$ ${final.dinero()}", color = Colores.TextoTenue)
                }
                OutlinedTextField(value = minimo, onValueChange = { minimo = it }, singleLine = true,
                    label = { Text("Stock mínimo") }, keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal))
            }
        },
        confirmButton = {
            TextButton(enabled = !vm.ocupado, onClick = { vm.cambiarPrecio(leerMonto(precio), leerMonto(minimo), cerrar) }) {
                Text("Guardar", fontWeight = FontWeight.Bold)
            }
        },
        dismissButton = { TextButton(onClick = cerrar) { Text("Cancelar") } },
    )
}

/** Producto nuevo, con las mismas reglas que Crear producto del programa. El stock empieza en 0. */
@OptIn(ExperimentalLayoutApi::class)
@Composable
private fun FormProducto(codigoInicial: String, vm: AppViewModel) {
    val admin = vm.sesion?.esAdmin == true
    val contexto = androidx.compose.ui.platform.LocalContext.current
    var codigo by remember { mutableStateOf(codigoInicial) }
    var nombre by remember { mutableStateOf("") }
    var categoria by remember { mutableStateOf("") }
    var proveedor by remember { mutableStateOf("") }
    var unidad by remember { mutableStateOf("Unidad") }
    var porPaquete by remember { mutableStateOf("") }
    var compra by remember { mutableStateOf("") }
    var venta by remember { mutableStateOf("") }
    var tasa by remember { mutableStateOf(java.math.BigDecimal(18)) }
    var minimo by remember { mutableStateOf("5") }
    var esperado by remember { mutableStateOf("") }

    LazyColumn(Modifier.fillMaxSize(), contentPadding = androidx.compose.foundation.layout.PaddingValues(16.dp),
        verticalArrangement = Arrangement.spacedBy(10.dp)) {
        item {
            TextButton(onClick = { vm.productoNuevo = null }) { Text("← Cancelar") }
            Text("Producto nuevo", fontSize = 22.sp, fontWeight = FontWeight.Bold)
            if (codigoInicial.isNotEmpty()) Text("El código $codigoInicial no está registrado. Complete los datos para crearlo.", color = Colores.TextoTenue)
        }
        item {
            Row(verticalAlignment = Alignment.CenterVertically) {
                OutlinedTextField(codigo, { codigo = it }, label = { Text("Código de barras") }, singleLine = true, modifier = Modifier.weight(1f),
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Number))
                TextButton(onClick = { escanear(contexto, { codigo = it }) { vm.error = it } }) { Text("Escanear") }
            }
        }
        item { OutlinedTextField(nombre, { nombre = it }, label = { Text("Nombre") }, singleLine = true, modifier = Modifier.fillMaxWidth()) }
        item { CampoConSugerencias("Categoría", categoria, { categoria = it }, vm.catalogos.categorias) }
        item { CampoConSugerencias("Proveedor", proveedor, { proveedor = it }, vm.catalogos.proveedores) }
        item {
            Text("Se vende por", fontWeight = FontWeight.SemiBold)
            FlowRow(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                listOf("Unidad", "Libra", "Onza", "Paquete").forEach { u ->
                    FilterChip(selected = unidad == u, onClick = { unidad = u }, label = { Text(u) })
                }
            }
            if (unidad == "Paquete") OutlinedTextField(porPaquete, { porPaquete = it }, label = { Text("Unidades por paquete") }, singleLine = true,
                keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Number))
        }
        item {
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                OutlinedTextField(compra, { compra = it }, label = { Text("Costo RD$") }, singleLine = true, modifier = Modifier.weight(1f),
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal))
                OutlinedTextField(venta, { venta = it }, label = { Text("Precio RD$") }, singleLine = true, modifier = Modifier.weight(1f),
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal))
            }
        }
        item {
            Text("ITBIS", fontWeight = FontWeight.SemiBold)
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                vm.catalogos.tasasItbis.forEach { t ->
                    FilterChip(selected = tasa.compareTo(t) == 0, onClick = { tasa = t }, label = { Text(if (t.signum() == 0) "Exento" else "${t.cantidad()}%") })
                }
            }
            val c = leerMonto(compra)
            val v = leerMonto(venta)
            if (v != null) {
                val final = v + v * tasa / java.math.BigDecimal(100)
                Text("Precio final: RD$ ${final.dinero()}" + (c?.let { " · ganancia RD$ ${(v - it).dinero()}" } ?: ""),
                    color = if (c != null && v < c) Colores.Rojo else Colores.TextoTenue)
            }
        }
        item {
            Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                OutlinedTextField(minimo, { minimo = it }, label = { Text("Stock mínimo") }, singleLine = true, modifier = Modifier.weight(1f),
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal))
                if (admin) OutlinedTextField(esperado, { esperado = it }, label = { Text("Por recibir") }, singleLine = true, modifier = Modifier.weight(1f),
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal))
            }
            Text(if (admin) "El stock empieza en 0. Lo que ponga en \"Por recibir\" se suma cuando almacén registre la entrada."
                else "El stock empieza en 0. El administrador define cuánto se espera recibir.", color = Colores.TextoTenue, fontSize = 13.sp)
        }
        item {
            BotonPrincipal("Crear producto", vm.ocupado) {
                vm.crearProducto(com.gbpcolmadonet.app.datos.SolicitudProducto(
                    codigo = codigo.trim(), nombre = nombre.trim(), categoria = categoria.trim(), proveedor = proveedor.trim(),
                    seVendePor = unidad, unidadesPorPaquete = porPaquete.toIntOrNull()?.takeIf { unidad == "Paquete" },
                    precioCompra = leerMonto(compra) ?: java.math.BigDecimal.ZERO, precioVenta = leerMonto(venta) ?: java.math.BigDecimal.ZERO,
                    tasaItbis = tasa, stockMinimo = leerMonto(minimo), porRecibir = if (admin) leerMonto(esperado) ?: java.math.BigDecimal.ZERO else java.math.BigDecimal.ZERO,
                ))
            }
        }
    }
}

/** Campo de texto que sugiere lo que ya existe; si se escribe algo nuevo, se crea al guardar. */
@OptIn(ExperimentalLayoutApi::class)
@Composable
private fun CampoConSugerencias(titulo: String, valor: String, alCambiar: (String) -> Unit, opciones: List<String>) {
    Column {
        OutlinedTextField(valor, alCambiar, label = { Text(titulo) }, singleLine = true, modifier = Modifier.fillMaxWidth())
        val t = valor.trim()
        val sugeridas = opciones.filter { it.contains(t, ignoreCase = true) && !it.equals(t, ignoreCase = true) }.take(6)
        if (sugeridas.isNotEmpty()) FlowRow(horizontalArrangement = Arrangement.spacedBy(6.dp)) {
            sugeridas.forEach { o -> androidx.compose.material3.AssistChip(onClick = { alCambiar(o) }, label = { Text(o) }) }
        }
        if (t.isNotEmpty() && opciones.none { it.equals(t, ignoreCase = true) })
            Text("\"$t\" es nueva: se creará al guardar.", color = Colores.TextoTenue, fontSize = 12.sp)
    }
}
