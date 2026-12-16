package com.gbpcolmadonet.app.ui

import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.horizontalScroll
import androidx.compose.foundation.verticalScroll
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.ExperimentalLayoutApi
import androidx.compose.foundation.layout.FlowRow
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.heightIn
import androidx.compose.foundation.layout.navigationBarsPadding
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.width
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.itemsIndexed
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.FilterChip
import androidx.compose.material3.HorizontalDivider
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.OutlinedTextField
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.gbpcolmadonet.app.datos.Producto
import com.gbpcolmadonet.app.logica.VentaPorPeso
import com.gbpcolmadonet.app.logica.abreviatura
import com.gbpcolmadonet.app.logica.cantidad
import com.gbpcolmadonet.app.logica.dinero
import com.google.mlkit.vision.codescanner.GmsBarcodeScanning
import java.math.BigDecimal

/** Venta rápida: buscar o escanear, carrito y cobrar. */
@Composable
fun PantallaVenta(vm: AppViewModel) {
    val contexto = LocalContext.current
    Column(Modifier.fillMaxSize()) {
        if (vm.cajaFaltaAbrir) {
            // Como en el programa: sin caja abierta no se cobra.
            Surface(color = Colores.Ambar.copy(alpha = 0.12f), modifier = Modifier.fillMaxWidth()) {
                Row(Modifier.padding(horizontal = 16.dp, vertical = 6.dp), verticalAlignment = Alignment.CenterVertically) {
                    Text("La caja está cerrada. Ábrala para cobrar.", modifier = Modifier.weight(1f), fontSize = 14.sp)
                    TextButton(onClick = { vm.ir(Pantalla.Caja) }) { Text("Abrir caja") }
                }
            }
        }
        Row(Modifier.fillMaxWidth().padding(12.dp), verticalAlignment = Alignment.CenterVertically) {
            OutlinedTextField(
                value = vm.textoBusqueda, onValueChange = vm::buscar,
                placeholder = { Text("Buscar producto o código") }, singleLine = true,
                modifier = Modifier.weight(1f),
            )
            Spacer(Modifier.width(8.dp))
            OutlinedButton(onClick = {
                GmsBarcodeScanning.getClient(contexto).startScan()
                    .addOnSuccessListener { c -> c.rawValue?.let(vm::buscarCodigo) }
                    .addOnFailureListener { vm.error = "No se pudo abrir la cámara: ${it.message}" }
            }, modifier = Modifier.heightIn(min = 56.dp)) { Text("Escanear") }
        }

        if (vm.textoBusqueda.isNotBlank()) {
            // Resultados de la búsqueda: tocar uno abre la cantidad.
            LazyColumn(Modifier.weight(1f)) {
                if (vm.resultados.isEmpty()) item {
                    Text("Sin resultados.", color = Colores.TextoTenue, modifier = Modifier.padding(16.dp))
                }
                items(vm.resultados, key = { it.productoId }) { p ->
                    Row(
                        Modifier.fillMaxWidth().clickable { vm.productoElegido = p }.padding(horizontal = 16.dp, vertical = 12.dp),
                        verticalAlignment = Alignment.CenterVertically,
                    ) {
                        Column(Modifier.weight(1f)) {
                            Text(p.nombre, fontWeight = FontWeight.SemiBold, maxLines = 1, overflow = TextOverflow.Ellipsis)
                            Text("${p.codigo ?: "sin código"} · hay ${p.stock.cantidad()} ${abreviatura(p.seVendePor)}",
                                color = if (p.stock.signum() <= 0) Colores.Rojo else Colores.TextoTenue, fontSize = 13.sp)
                        }
                        Text("RD$ ${p.precioFinal.dinero()}" + if (p.porPeso) "/${abreviatura(p.seVendePor)}" else "", fontWeight = FontWeight.Bold)
                    }
                    HorizontalDivider()
                }
            }
        } else {
            Carrito(vm, Modifier.weight(1f))
        }

        // Total y cobrar, siempre a la vista.
        Surface(shadowElevation = 8.dp) {
            Row(Modifier.fillMaxWidth().navigationBarsPadding().padding(16.dp), verticalAlignment = Alignment.CenterVertically) {
                Column(Modifier.weight(1f)) {
                    Text("Total a pagar", color = Colores.TextoTenue, fontSize = 13.sp)
                    Text("RD$ ${vm.carrito.total.dinero()}", fontSize = 26.sp, fontWeight = FontWeight.Bold)
                    if (!vm.carrito.vacio) Text("ITBIS incluido: ${vm.carrito.itbis.dinero()}", color = Colores.TextoTenue, fontSize = 12.sp)
                }
                BotonPrincipal("Cobrar", vm.ocupado || vm.carrito.vacio, Modifier.width(150.dp)) { vm.abrirCobro() }
            }
        }
    }

    vm.productoElegido?.let { DialogoCantidad(it, vm) }
    if (vm.cobrando) DialogoCobro(vm)
    vm.ventaHecha?.let { v ->
        AlertDialog(
            onDismissRequest = { vm.ventaHecha = null },
            confirmButton = { TextButton(onClick = { vm.ventaHecha = null }) { Text("Nueva venta") } },
            dismissButton = { TextButton(onClick = { vm.compartirVenta(v.ventaId) }) { Text("Compartir factura") } },
            title = { Text("Venta #${v.ventaId} registrada") },
            text = {
                Column(verticalArrangement = Arrangement.spacedBy(6.dp)) {
                    Text("Total: RD$ ${v.total.dinero()}")
                    v.ncf?.let { Text("NCF: $it", fontWeight = FontWeight.SemiBold) }
                    Text("Cambio: RD$ ${v.cambio.dinero()}", fontSize = 26.sp, fontWeight = FontWeight.Bold, color = Colores.Verde)
                }
            },
        )
    }
}

@Composable
private fun Carrito(vm: AppViewModel, modifier: Modifier) {
    if (vm.carrito.vacio) {
        Column(modifier.fillMaxWidth().padding(32.dp), horizontalAlignment = Alignment.CenterHorizontally, verticalArrangement = Arrangement.Center) {
            Text("El carrito está vacío", fontWeight = FontWeight.SemiBold)
            Text("Busque un producto o escanee su código.", color = Colores.TextoTenue)
        }
        return
    }
    LazyColumn(modifier) {
        itemsIndexed(vm.carrito.lineas) { i, l ->
            Row(Modifier.fillMaxWidth().padding(horizontal = 16.dp, vertical = 10.dp), verticalAlignment = Alignment.CenterVertically) {
                Column(Modifier.weight(1f)) {
                    Text(l.producto.nombre, fontWeight = FontWeight.SemiBold, maxLines = 1, overflow = TextOverflow.Ellipsis)
                    Text("${l.cantidad.cantidad()} ${abreviatura(l.producto.seVendePor)} × RD$ ${l.producto.precioFinal.dinero()}",
                        color = Colores.TextoTenue, fontSize = 13.sp)
                }
                Text(l.total.dinero(), fontWeight = FontWeight.Bold)
                TextButton(onClick = { vm.quitar(i) }) { Text("Quitar", color = Colores.Rojo) }
            }
            HorizontalDivider()
        }
    }
}

/** Cantidad del producto elegido. Por peso: botones rápidos y "por monto" (50 pesos de queso). */
@OptIn(ExperimentalLayoutApi::class)
@Composable
private fun DialogoCantidad(p: Producto, vm: AppViewModel) {
    var texto by remember(p.productoId) { mutableStateOf(if (p.porPeso) "" else "1") }
    var monto by remember(p.productoId) { mutableStateOf("") }
    val cantidad = texto.replace(',', '.').toBigDecimalOrNull()
    val u = abreviatura(p.seVendePor)

    AlertDialog(
        onDismissRequest = { vm.productoElegido = null },
        title = { Text(p.nombre) },
        text = {
            Column(verticalArrangement = Arrangement.spacedBy(10.dp)) {
                Text("RD$ ${p.precioFinal.dinero()} por $u con ITBIS · hay ${p.stock.cantidad()} $u", color = Colores.TextoTenue)
                if (p.porPeso) {
                    FlowRow(horizontalArrangement = Arrangement.spacedBy(6.dp)) {
                        VentaPorPeso.rapidas(p.seVendePor).forEach { r ->
                            FilterChip(selected = cantidad?.compareTo(r) == 0, onClick = { texto = r.toPlainString(); monto = "" },
                                label = { Text("${VentaPorPeso.fraccion(r)} $u") })
                        }
                    }
                    OutlinedTextField(
                        value = monto, singleLine = true, label = { Text("Por monto RD$") },
                        keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal),
                        onValueChange = { m ->
                            monto = m
                            m.replace(',', '.').toBigDecimalOrNull()?.let { VentaPorPeso.cantidadPorMonto(it, p) }
                                ?.takeIf { it.signum() > 0 }?.let { texto = it.toPlainString() }
                        },
                    )
                }
                OutlinedTextField(
                    value = texto, onValueChange = { texto = it; monto = "" }, singleLine = true,
                    label = { Text("Cantidad ($u)") },
                    keyboardOptions = KeyboardOptions(keyboardType = if (p.porPeso) KeyboardType.Decimal else KeyboardType.Number),
                )
                if (cantidad != null && cantidad.signum() > 0)
                    Text("${cantidad.cantidad()} $u = RD$ ${VentaPorPeso.importe(cantidad, p).dinero()} con ITBIS",
                        color = Colores.Marca, fontWeight = FontWeight.Bold)
            }
        },
        confirmButton = { TextButton(onClick = { vm.agregar(p, cantidad) }) { Text("Agregar") } },
        dismissButton = { TextButton(onClick = { vm.productoElegido = null }) { Text("Cancelar") } },
    )
}

@Composable
private fun DialogoCobro(vm: AppViewModel) {
    var credito by remember { mutableStateOf(false) }
    var recibido by remember { mutableStateOf("") }
    var clienteId by remember { mutableStateOf<Int?>(null) }
    var textoDescuento by remember { mutableStateOf("") }
    // Comprobante fiscal: B02 (consumo) si el negocio tiene números; "" = sin comprobante.
    var tipoNcf by remember(vm.tiposNcf) {
        mutableStateOf(vm.tiposNcf.firstOrNull { it.tipo == "B02" }?.tipo ?: vm.tiposNcf.firstOrNull()?.tipo ?: "")
    }
    var rnc by remember { mutableStateOf("") }
    var razonSocial by remember { mutableStateOf("") }
    val monto = leerMonto(recibido)
    val descuento = leerMonto(textoDescuento) ?: BigDecimal.ZERO
    val total = (vm.carrito.total - descuento).max(BigDecimal.ZERO)

    AlertDialog(
        onDismissRequest = { vm.cobrando = false },
        title = { Text("Cobrar RD$ ${total.dinero()}") },
        text = {
            Column(Modifier.verticalScroll(rememberScrollState()), verticalArrangement = Arrangement.spacedBy(10.dp)) {
                // Siempre se pregunta por el comprobante; un tipo sin números se ve pero no se puede elegir.
                Text("Comprobante fiscal", fontWeight = FontWeight.SemiBold)
                Row(Modifier.horizontalScroll(rememberScrollState()), horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                    listOf("B02" to "Consumo (B02)", "B01" to "Crédito fiscal (B01)").forEach { (t, nombre) ->
                        FilterChip(selected = tipoNcf == t, onClick = { tipoNcf = t }, label = { Text(nombre) },
                            enabled = vm.tiposNcf.any { it.tipo == t })
                    }
                    FilterChip(selected = tipoNcf.isEmpty(), onClick = { tipoNcf = "" }, label = { Text("Sin comprobante") })
                }
                if (vm.tiposNcf.isEmpty())
                    Text("⚠️ No hay comprobantes disponibles (sin registrar, agotados o vencidos). Esta venta saldrá sin comprobante. " +
                        "El administrador los registra en Más → Comprobantes fiscales o en la PC.", color = Colores.Ambar, fontSize = 13.sp)
                if (tipoNcf == "B01") {
                    OutlinedTextField(value = rnc, onValueChange = { rnc = it }, singleLine = true,
                        label = { Text("RNC o cédula del cliente") },
                        keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Number))
                    OutlinedTextField(value = razonSocial, onValueChange = { razonSocial = it }, singleLine = true,
                        label = { Text("Razón social") })
                }
                Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                    FilterChip(selected = !credito, onClick = { credito = false }, label = { Text("Efectivo") })
                    FilterChip(selected = credito, onClick = { credito = true }, label = { Text("Crédito (fiao)") })
                }
                OutlinedTextField(
                    value = textoDescuento, onValueChange = { textoDescuento = it }, singleLine = true,
                    label = { Text("Descuento RD$ (opcional)") },
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal),
                )
                if (descuento.signum() > 0) Text("Total con descuento: RD$ ${total.dinero()}", fontWeight = FontWeight.SemiBold)
                OutlinedTextField(
                    value = recibido, onValueChange = { recibido = it }, singleLine = true,
                    label = { Text(if (credito) "Abono inicial RD$ (opcional)" else "Dinero recibido RD$") },
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal),
                )
                if (!credito) {
                    val cambio = monto?.minus(total)
                    if (cambio != null && cambio.signum() >= 0)
                        Text("Cambio: RD$ ${cambio.dinero()}", fontSize = 22.sp, fontWeight = FontWeight.Bold, color = Colores.Verde)
                    else if (monto != null)
                        Text("Faltan RD$ ${total.minus(monto).dinero()}", color = Colores.Rojo)
                } else {
                    Text("Cliente", fontWeight = FontWeight.SemiBold)
                    if (vm.clientes.isEmpty()) Text("No hay clientes activos.", color = Colores.TextoTenue)
                    LazyColumn(Modifier.heightIn(max = 220.dp)) {
                        items(vm.clientes, key = { it.clienteId }) { c ->
                            Card(
                                onClick = { clienteId = c.clienteId },
                                colors = CardDefaults.cardColors(
                                    containerColor = if (clienteId == c.clienteId) MaterialTheme.colorScheme.primaryContainer else MaterialTheme.colorScheme.surface),
                                modifier = Modifier.fillMaxWidth().padding(vertical = 2.dp),
                            ) {
                                Column(Modifier.padding(10.dp)) {
                                    Text(c.nombre, fontWeight = FontWeight.SemiBold)
                                    c.telefono?.let { Text(it, color = Colores.TextoTenue, fontSize = 12.sp) }
                                }
                            }
                        }
                    }
                }
            }
        },
        confirmButton = {
            TextButton(enabled = !vm.ocupado, onClick = { vm.cobrar(credito, monto ?: BigDecimal.ZERO, clienteId, leerMonto(textoDescuento), tipoNcf.ifEmpty { null }, rnc, razonSocial) }) {
                Text(if (credito) "Fiar" else "Cobrar", fontWeight = FontWeight.Bold)
            }
        },
        dismissButton = { TextButton(onClick = { vm.cobrando = false }) { Text("Volver") } },
        modifier = Modifier.background(MaterialTheme.colorScheme.surface),
    )
}
