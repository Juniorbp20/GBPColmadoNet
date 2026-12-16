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
        OutlinedButton(onClick = { vm.cargarPanel() }, modifier = Modifier.fillMaxWidth()) { Text("Actualizar") }
    }
}

@Composable
private fun Tarjeta(titulo: String, valor: String, detalle: String, color: Color, modifier: Modifier) {
    Card(shape = RoundedCornerShape(12.dp), modifier = modifier) {
        Column(Modifier.padding(14.dp)) {
            Text(titulo, color = Colores.TextoTenue, fontSize = 13.sp)
            Text(valor, fontSize = 20.sp, fontWeight = FontWeight.Bold, color = color)
            Text(detalle, color = Colores.TextoTenue, fontSize = 12.sp)
        }
    }
}
