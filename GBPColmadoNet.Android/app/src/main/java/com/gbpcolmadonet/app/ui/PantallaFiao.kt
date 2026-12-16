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
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.Card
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
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.gbpcolmadonet.app.datos.CuentaPendiente
import com.gbpcolmadonet.app.datos.FiaoCliente
import com.gbpcolmadonet.app.logica.antiguedad
import com.gbpcolmadonet.app.logica.dinero
import com.gbpcolmadonet.app.logica.enlaceWhatsApp
import com.gbpcolmadonet.app.logica.fechaHora
import com.gbpcolmadonet.app.logica.recordatorioFiao

/** Fiao: quién debe y cuánto; tocar un cliente abre sus cuentas para abonar. */
@Composable
fun PantallaFiao(vm: AppViewModel) {
    vm.fiaoCliente?.let { DetalleFiao(it, vm); return }
    val lista = vm.deudores
    Column(Modifier.fillMaxSize()) {
        Buscador(vm.fiaoTexto, vm::buscarDeudores, "Buscar cliente", vm)
        if (lista != null && lista.isNotEmpty()) {
            Text("Total en la calle: RD$ ${lista.fold(java.math.BigDecimal.ZERO) { a, c -> a + c.balance }.dinero()}",
                fontWeight = FontWeight.Bold, modifier = Modifier.padding(horizontal = 16.dp, vertical = 4.dp))
        }
        LazyColumn(Modifier.weight(1f)) {
            when {
                lista == null -> item { Aviso("Cargando…") }
                lista.isEmpty() -> item { Aviso(if (vm.fiaoTexto.isBlank()) "Nadie debe. ¡Todo cobrado!" else "Sin resultados.") }
            }
            items(lista.orEmpty(), key = { it.clienteId }) { c ->
                Row(
                    Modifier.fillMaxWidth().clickable { vm.abrirFiao(c.clienteId) }.padding(horizontal = 16.dp, vertical = 12.dp),
                    verticalAlignment = Alignment.CenterVertically,
                ) {
                    Column(Modifier.weight(1f)) {
                        Text(c.nombre, fontWeight = FontWeight.SemiBold)
                        Text(listOfNotNull(c.telefono, "${c.cuentas} cuenta(s)", antiguedad(c.desdeFecha).ifEmpty { null }).joinToString(" · "),
                            color = Colores.TextoTenue, fontSize = 13.sp)
                    }
                    Text("RD$ ${c.balance.dinero()}", fontWeight = FontWeight.Bold, color = Colores.Ambar)
                }
                HorizontalDivider()
            }
        }
    }
}

@Composable
private fun DetalleFiao(f: FiaoCliente, vm: AppViewModel) {
    var abonando by remember { mutableStateOf<CuentaPendiente?>(null) }
    LazyColumn(Modifier.fillMaxSize(), contentPadding = PaddingValues(16.dp), verticalArrangement = Arrangement.spacedBy(10.dp)) {
        item {
            TextButton(onClick = { vm.cerrarFiao() }) { Text("← Volver a la lista") }
            Text(f.nombre, fontSize = 22.sp, fontWeight = FontWeight.Bold)
            f.telefono?.let { Text(it, color = Colores.TextoTenue) }
            Text(if (f.balance.signum() > 0) "Debe RD$ ${f.balance.dinero()}" else "Está al día",
                fontSize = 20.sp, fontWeight = FontWeight.Bold, color = if (f.balance.signum() > 0) Colores.Ambar else Colores.Verde)
            if (f.balance.signum() > 0) {
                val contexto = LocalContext.current
                val mensaje = recordatorioFiao(vm.negocio, f.nombre, f.balance)
                val enlace = enlaceWhatsApp(f.telefono, mensaje)
                Row(horizontalArrangement = Arrangement.spacedBy(8.dp), modifier = Modifier.padding(top = 6.dp)) {
                    if (enlace != null) OutlinedButton(onClick = {
                        if (!abrirEnlace(contexto, enlace)) compartirTexto(contexto, mensaje)
                    }) { Text("Recordar por WhatsApp") }
                    OutlinedButton(onClick = { compartirTexto(contexto, mensaje) }) { Text(if (enlace == null) "Enviar recordatorio" else "Otra app") }
                }
            }
        }
        if (f.cuentas.isNotEmpty()) item { Text("Cuentas pendientes", fontWeight = FontWeight.Bold) }
        items(f.cuentas, key = { it.cuentaId }) { c ->
            Card(shape = RoundedCornerShape(12.dp), modifier = Modifier.fillMaxWidth()) {
                Row(Modifier.padding(14.dp), verticalAlignment = Alignment.CenterVertically) {
                    Column(Modifier.weight(1f)) {
                        Text((c.ventaId?.let { "Factura #$it" } ?: "Cuenta #${c.cuentaId}") + " · " + antiguedad(c.fecha), fontWeight = FontWeight.SemiBold)
                        Text("Deuda RD$ ${c.deuda.dinero()} · abonado RD$ ${c.abonado.dinero()}", color = Colores.TextoTenue, fontSize = 13.sp)
                        Text("Pendiente RD$ ${c.balance.dinero()}", fontWeight = FontWeight.Bold)
                    }
                    OutlinedButton(onClick = { abonando = c }) { Text("Abonar") }
                }
            }
        }
        if (f.ultimosAbonos.isNotEmpty()) {
            item { Text("Últimos abonos", fontWeight = FontWeight.Bold) }
            items(f.ultimosAbonos, key = { it.abonoId }) { a ->
                Row(Modifier.fillMaxWidth().padding(vertical = 4.dp)) {
                    Text(fechaHora(a.fecha) + (a.ventaId?.let { " · factura #$it" } ?: ""), color = Colores.TextoTenue, modifier = Modifier.weight(1f))
                    Text("RD$ ${a.monto.dinero()}", color = Colores.Verde, fontWeight = FontWeight.SemiBold)
                }
            }
        }
    }
    abonando?.let { c -> DialogoAbono(c, vm) { abonando = null } }
}

@Composable
private fun DialogoAbono(c: CuentaPendiente, vm: AppViewModel, cerrar: () -> Unit) {
    var monto by remember { mutableStateOf("") }
    AlertDialog(
        onDismissRequest = cerrar,
        title = { Text("Abonar a la cuenta") },
        text = {
            Column(verticalArrangement = Arrangement.spacedBy(10.dp)) {
                Text("Pendiente: RD$ ${c.balance.dinero()}")
                OutlinedTextField(value = monto, onValueChange = { monto = it }, singleLine = true, label = { Text("Monto RD$") },
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Decimal))
                TextButton(onClick = { monto = c.balance.toPlainString() }) { Text("Saldar todo") }
            }
        },
        confirmButton = {
            TextButton(enabled = !vm.ocupado, onClick = {
                val m = leerMonto(monto)
                if (m != null && m > c.balance) vm.error = "El abono no puede ser mayor que lo pendiente."
                else { vm.abonar(c.cuentaId, m); cerrar() }
            }) { Text("Abonar", fontWeight = FontWeight.Bold) }
        },
        dismissButton = { TextButton(onClick = cerrar) { Text("Cancelar") } },
    )
}
