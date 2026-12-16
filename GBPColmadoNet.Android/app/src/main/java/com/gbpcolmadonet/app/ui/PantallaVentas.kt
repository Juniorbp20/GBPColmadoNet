package com.gbpcolmadonet.app.ui

import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.heightIn
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.material3.AlertDialog
import androidx.compose.material3.HorizontalDivider
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.gbpcolmadonet.app.datos.VentaDetalle
import com.gbpcolmadonet.app.logica.abreviatura
import com.gbpcolmadonet.app.logica.cantidad
import com.gbpcolmadonet.app.logica.corta
import com.gbpcolmadonet.app.logica.dinero
import com.gbpcolmadonet.app.logica.fechaHora
import com.gbpcolmadonet.app.logica.hora
import com.gbpcolmadonet.app.logica.textoFactura
import java.time.LocalDate

/** Ventas de un día (el cajero ve las suyas; el administrador, todas). */
@Composable
fun PantallaVentas(vm: AppViewModel) {
    val ventas = vm.ventasDia
    Column(Modifier.fillMaxSize()) {
        Row(Modifier.fillMaxWidth().padding(8.dp), verticalAlignment = Alignment.CenterVertically) {
            TextButton(onClick = { vm.cambiarFechaVentas(-1) }) { Text("◀ Anterior") }
            Text(if (vm.fechaVentas == LocalDate.now()) "Hoy" else vm.fechaVentas.corta(),
                fontWeight = FontWeight.Bold, textAlign = TextAlign.Center, modifier = Modifier.weight(1f))
            TextButton(onClick = { vm.cambiarFechaVentas(1) }, enabled = vm.fechaVentas < LocalDate.now()) { Text("Siguiente ▶") }
        }
        if (!ventas.isNullOrEmpty()) {
            Row(Modifier.fillMaxWidth().padding(horizontal = 16.dp, vertical = 4.dp)) {
                Text("${ventas.size} venta(s)", color = Colores.TextoTenue, modifier = Modifier.weight(1f))
                Text("RD$ ${ventas.fold(java.math.BigDecimal.ZERO) { a, v -> a + v.total }.dinero()}", fontWeight = FontWeight.Bold)
            }
        }
        LazyColumn(Modifier.weight(1f)) {
            when {
                ventas == null -> item { Aviso("Cargando…") }
                ventas.isEmpty() -> item { Aviso("No hay ventas este día.") }
            }
            items(ventas.orEmpty(), key = { it.ventaId }) { v ->
                Row(
                    Modifier.fillMaxWidth().clickable { vm.verVenta(v.ventaId) }.padding(horizontal = 16.dp, vertical = 12.dp),
                    verticalAlignment = Alignment.CenterVertically,
                ) {
                    Column(Modifier.weight(1f)) {
                        Text("#${v.ventaId} · ${hora(v.fecha)}", fontWeight = FontWeight.SemiBold)
                        Text(listOfNotNull(v.cliente, v.cajero, "${v.articulos} art.").joinToString(" · "), color = Colores.TextoTenue, fontSize = 13.sp)
                    }
                    Column(horizontalAlignment = Alignment.End) {
                        Text("RD$ ${v.total.dinero()}", fontWeight = FontWeight.Bold)
                        if (v.credito) Text("Fiao", color = Colores.Ambar, fontSize = 12.sp, fontWeight = FontWeight.SemiBold)
                    }
                }
                HorizontalDivider()
            }
        }
    }
    vm.ventaVista?.let { DialogoVenta(it, vm) }
}

@Composable
private fun DialogoVenta(v: VentaDetalle, vm: AppViewModel) {
    val puedeDevolver = vm.sesion?.puedeVerInventario == true
    AlertDialog(
        onDismissRequest = { vm.cerrarVenta() },
        title = { Text("Factura #${v.ventaId}") },
        text = { DetalleFactura(v) },
        confirmButton = { TextButton(onClick = { vm.cerrarVenta() }) { Text("Cerrar") } },
        dismissButton = {
            Row {
                TextButton(onClick = { vm.aCompartir = textoFactura(vm.negocio, v) }) { Text("Compartir") }
                if (puedeDevolver) TextButton(onClick = { vm.devolverDeVenta(v.ventaId) }) { Text("Devolución") }
            }
        },
    )
}

/** Encabezado, líneas y totales de una factura, como la impresa. */
@Composable
fun DetalleFactura(v: VentaDetalle, alTocarLinea: ((Int) -> Unit)? = null) {
    Column(verticalArrangement = Arrangement.spacedBy(6.dp)) {
        Text("${fechaHora(v.fecha)} · ${if (v.credito) "Crédito" else "Contado"}", color = Colores.TextoTenue)
        Text("Cliente: ${v.cliente}" + (v.cajero?.let { " · Cajero: $it" } ?: ""), color = Colores.TextoTenue, fontSize = 13.sp)
        v.ncf?.let { ncf ->
            Text("${v.tipoComprobante ?: "Comprobante"} · NCF $ncf", fontWeight = FontWeight.SemiBold, fontSize = 13.sp)
            if (!v.rncCliente.isNullOrBlank()) Text("RNC ${v.rncCliente} · ${v.razonSocial ?: ""}", color = Colores.TextoTenue, fontSize = 13.sp)
        }
        HorizontalDivider()
        LazyColumn(Modifier.heightIn(max = 260.dp)) {
            items(v.lineas.size) { i ->
                val l = v.lineas[i]
                Row(
                    Modifier.fillMaxWidth().let { m -> if (alTocarLinea != null) m.clickable { alTocarLinea(i) } else m }.padding(vertical = 6.dp),
                ) {
                    Column(Modifier.weight(1f)) {
                        Text(l.producto, fontWeight = FontWeight.SemiBold)
                        Text("${l.cantidad.cantidad()} ${abreviatura(l.seVendePor)} × ${l.precio.dinero()}" +
                            if (l.tasaItbis.signum() > 0) " · ITBIS ${l.tasaItbis.cantidad()}%" else " · Exento",
                            color = Colores.TextoTenue, fontSize = 12.sp)
                        if (l.devuelto.signum() > 0) Text("Devuelto: ${l.devuelto.cantidad()}", color = Colores.Rojo, fontSize = 12.sp)
                    }
                    Text(l.importe.dinero())
                }
            }
        }
        HorizontalDivider()
        Renglon("Subtotal", v.subtotal.dinero())
        if (v.descuento.signum() > 0) Renglon("Descuento", "-" + v.descuento.dinero(), color = Colores.Rojo)
        Renglon("ITBIS", v.itbis.dinero())
        Renglon("TOTAL", "RD$ ${v.total.dinero()}", fuerte = true)
    }
}
