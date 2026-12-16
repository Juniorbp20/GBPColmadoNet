package com.gbpcolmadonet.app.ui

import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.Card
import androidx.compose.material3.FilterChip
import androidx.compose.material3.HorizontalDivider
import androidx.compose.material3.OutlinedButton
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.gbpcolmadonet.app.logica.Periodo
import com.gbpcolmadonet.app.logica.abreviatura
import com.gbpcolmadonet.app.logica.cantidad
import com.gbpcolmadonet.app.logica.dinero

/** El panel principal del administrador, como en el programa. */
@Composable
fun PantallaPanel(vm: AppViewModel) {
    val p = vm.panel
    Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState()).padding(16.dp), verticalArrangement = Arrangement.spacedBy(12.dp)) {
        if (p == null) {
            Text("Cargando…", color = Colores.TextoTenue)
            return@Column
        }
        if (p.avisosNcf.isNotEmpty()) {
            Card(onClick = { vm.ir(Pantalla.Comprobantes) }, shape = RoundedCornerShape(12.dp), modifier = Modifier.fillMaxWidth()) {
                Column(Modifier.padding(16.dp)) {
                    Text("⚠️ Comprobantes fiscales", fontWeight = FontWeight.Bold, color = Colores.Ambar)
                    p.avisosNcf.forEach { Text(it, fontSize = 13.sp) }
                    Text("Toque para ver los rangos", color = Colores.TextoTenue, fontSize = 12.sp)
                }
            }
        }
        Row(horizontalArrangement = Arrangement.spacedBy(12.dp)) {
            Tarjeta("Ventas de hoy", "RD$ ${p.ventasHoy.dinero()}", "${p.cantidadVentasHoy} ventas", Colores.Verde, Modifier.weight(1f))
            Tarjeta("Ganancia estimada", "RD$ ${p.gananciaHoy.dinero()}", "hoy", Colores.Marca, Modifier.weight(1f))
        }
        Row(horizontalArrangement = Arrangement.spacedBy(12.dp)) {
            Tarjeta("Fiados pendientes", "RD$ ${p.fiadosPendientes.dinero()}", "${p.cuentasPendientes} cuentas", Colores.Ambar, Modifier.weight(1f))
            Tarjeta("Stock crítico", "${p.stockCritico}", "de ${p.productosActivos} productos",
                if (p.stockCritico > 0) Colores.Rojo else Colores.Verde, Modifier.weight(1f))
        }
        Card(shape = RoundedCornerShape(12.dp), modifier = Modifier.fillMaxWidth()) {
            Column(Modifier.padding(16.dp)) {
                Text("Productos con stock crítico", fontWeight = FontWeight.Bold)
                if (p.productosStockCritico.isEmpty()) Text("Todo en orden.", color = Colores.TextoTenue)
                p.productosStockCritico.forEach { c ->
                    Row(Modifier.fillMaxWidth().padding(vertical = 8.dp), verticalAlignment = Alignment.CenterVertically) {
                        Column(Modifier.weight(1f)) {
                            Text(c.nombre, fontWeight = FontWeight.SemiBold)
                            Text("Mínimo: ${c.minimo.cantidad()}", color = Colores.TextoTenue, fontSize = 12.sp)
                        }
                        Text(if (c.stock.signum() <= 0) "Agotado" else "${c.stock.cantidad()} ${abreviatura(c.unidad)}",
                            color = if (c.stock.signum() <= 0) Colores.Rojo else Colores.Ambar, fontWeight = FontWeight.Bold)
                    }
                    HorizontalDivider()
                }
            }
        }
        Reportes(vm)
        OutlinedButton(onClick = { vm.cargarPanel() }, modifier = Modifier.fillMaxWidth()) { Text("Actualizar") }
    }
}

/** Reporte del período elegido: lo mismo que Reportes del programa, en corto. */
@Composable
private fun Reportes(vm: AppViewModel) {
    Text("Reportes", fontWeight = FontWeight.Bold, fontSize = 18.sp)
    Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
        Periodo.entries.forEach { p ->
            FilterChip(selected = vm.periodo == p, onClick = { vm.cargarReporte(p) }, label = { Text(p.titulo) })
        }
    }
    val r = vm.resumen ?: return Text("Cargando…", color = Colores.TextoTenue)
    Row(horizontalArrangement = Arrangement.spacedBy(12.dp)) {
        Tarjeta("Vendido", "RD$ ${r.vendido.dinero()}", "${r.ventas} ventas", Colores.Verde, Modifier.weight(1f))
        Tarjeta("Ganancia", "RD$ ${r.ganancia.dinero()}", "margen ${r.margen.cantidad()}%", Colores.Marca, Modifier.weight(1f))
    }
    Row(horizontalArrangement = Arrangement.spacedBy(12.dp)) {
        Tarjeta("Ticket promedio", "RD$ ${r.ticketPromedio.dinero()}", "por venta", Colores.Texto, Modifier.weight(1f))
        Tarjeta("Fiao nuevo", "RD$ ${r.fiadoNuevo.dinero()}", "abonos RD$ ${r.abonos.dinero()}", Colores.Ambar, Modifier.weight(1f))
    }
    GraficoBarras(
        if (vm.periodo == Periodo.HOY) "Ventas de los últimos 7 días" else "Ventas por día",
        vm.barrasDia, "Sin ventas en estos días.", "Mejor día",
    )
    GraficoBarras("Ventas por hora", vm.barrasHora, "Sin ventas en el período.", "Hora más fuerte")
    if (r.devoluciones > 0 || r.descuentos.signum() > 0) {
        Text("Devoluciones: ${r.devoluciones} (RD$ ${r.devuelto.dinero()}) · Descuentos: RD$ ${r.descuentos.dinero()}",
            color = Colores.TextoTenue, fontSize = 13.sp)
    }
    Card(shape = RoundedCornerShape(12.dp), modifier = Modifier.fillMaxWidth()) {
        Column(Modifier.padding(16.dp)) {
            Text("Lo más vendido", fontWeight = FontWeight.Bold)
            if (vm.masVendidos.isEmpty()) Text("Sin ventas en el período.", color = Colores.TextoTenue)
            vm.masVendidos.forEachIndexed { i, p ->
                Row(Modifier.fillMaxWidth().padding(vertical = 6.dp), verticalAlignment = Alignment.CenterVertically) {
                    Text("${i + 1}.", color = Colores.TextoTenue, modifier = Modifier.padding(end = 8.dp))
                    Column(Modifier.weight(1f)) {
                        Text(p.producto, fontWeight = FontWeight.SemiBold)
                        Text("${p.cantidad.cantidad()} ${abreviatura(p.seVendePor)} · ganancia RD$ ${p.ganancia.dinero()}",
                            color = Colores.TextoTenue, fontSize = 12.sp)
                    }
                    Text("RD$ ${p.vendido.dinero()}", fontWeight = FontWeight.Bold)
                }
            }
        }
    }
}
