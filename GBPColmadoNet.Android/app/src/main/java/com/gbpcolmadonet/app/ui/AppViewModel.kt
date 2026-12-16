package com.gbpcolmadonet.app.ui

import android.app.Application
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.setValue
import androidx.lifecycle.AndroidViewModel
import androidx.lifecycle.viewModelScope
import com.gbpcolmadonet.app.datos.Actualizacion
import com.gbpcolmadonet.app.datos.Actualizador
import com.gbpcolmadonet.app.datos.Ajustes
import com.gbpcolmadonet.app.datos.ApiCliente
import com.gbpcolmadonet.app.datos.BuscadorServidores
import com.gbpcolmadonet.app.datos.Cliente
import com.gbpcolmadonet.app.datos.SolicitudProducto
import com.gbpcolmadonet.app.datos.Catalogos
import com.gbpcolmadonet.app.datos.SolicitudDevolucion
import com.gbpcolmadonet.app.datos.SolicitudCliente
import com.gbpcolmadonet.app.datos.LineaVendida
import com.gbpcolmadonet.app.datos.FichaProducto
import com.gbpcolmadonet.app.datos.EstadoCaja
import com.gbpcolmadonet.app.datos.DevolucionHecha
import com.gbpcolmadonet.app.datos.CajaCerrada
import com.gbpcolmadonet.app.datos.ClienteConDeuda
import com.gbpcolmadonet.app.datos.FiaoCliente
import com.gbpcolmadonet.app.datos.ProductoVendido
import com.gbpcolmadonet.app.datos.ResumenReporte
import com.gbpcolmadonet.app.datos.VentaDetalle
import com.gbpcolmadonet.app.datos.VentaResumen
import com.gbpcolmadonet.app.datos.LineaVenta
import com.gbpcolmadonet.app.datos.Panel
import com.gbpcolmadonet.app.datos.PermisoRedLocal
import com.gbpcolmadonet.app.datos.Producto
import com.gbpcolmadonet.app.datos.Rechazo
import com.gbpcolmadonet.app.datos.Sesion
import com.gbpcolmadonet.app.datos.SesionVencida
import com.gbpcolmadonet.app.datos.ServidorEncontrado
import com.gbpcolmadonet.app.datos.SinConexion
import com.gbpcolmadonet.app.datos.SolicitudVenta
import com.gbpcolmadonet.app.datos.TiposPago
import com.gbpcolmadonet.app.datos.VentaRegistrada
import com.gbpcolmadonet.app.datos.TipoComprobante
import com.gbpcolmadonet.app.datos.CierreCaja
import com.gbpcolmadonet.app.datos.ComprobantesInfo
import com.gbpcolmadonet.app.datos.SolicitudSecuencia
import com.gbpcolmadonet.app.logica.AlertaStock
import com.gbpcolmadonet.app.logica.Barra
import com.gbpcolmadonet.app.logica.alertaStock
import com.gbpcolmadonet.app.logica.barrasPorDia
import com.gbpcolmadonet.app.logica.barrasPorHora
import com.gbpcolmadonet.app.logica.Carrito
import com.gbpcolmadonet.app.logica.Periodo
import com.gbpcolmadonet.app.logica.dinero
import com.gbpcolmadonet.app.logica.cantidad
import com.gbpcolmadonet.app.logica.errorCantidad
import kotlinx.coroutines.Job
import kotlinx.coroutines.delay
import kotlinx.coroutines.isActive
import kotlinx.coroutines.launch
import java.io.File
import java.math.BigDecimal
import java.time.LocalDate

enum class Pantalla(val titulo: String) {
    Servidor(""), Login(""),
    Venta("Venta rápida"), Inventario("Inventario"), Fiao("Fiao"), Ventas("Ventas del día"), Panel("Panel"), Mas("Más"),
    Caja("Caja"), Clientes("Clientes"), Devoluciones("Devoluciones"), Comprobantes("Comprobantes fiscales");

    companion object {
        /** Las secciones de la barra de abajo de cada rol (como mucho cinco). */
        fun de(s: Sesion): List<Pantalla> = buildList {
            if (s.puedeVender) add(Venta)
            if (s.puedeVerInventario) add(Inventario)
            if (s.puedeVender) add(Fiao)
            if (s.esAdmin) add(Panel) else if (s.puedeVender) add(Ventas)
            add(Mas)
        }

        /** Lo que se abre desde "Más". */
        fun extras(s: Sesion): List<Pantalla> = buildList {
            if (s.puedeVender) add(Caja)
            if (s.esAdmin) add(Ventas)
            add(Clientes)
            if (s.puedeVerInventario) add(Devoluciones)
            if (s.esAdmin) add(Comprobantes)
        }
    }
}

/** Qué lista muestra Inventario cuando no se está buscando. */
enum class FiltroInventario(val titulo: String) { PorPedir("Por pedir"), PorRecibir("Por recibir"), Todos("Todos") }

/**
 * Todo el estado de la app. La app solo funciona conectada: si en cualquier momento el servidor
 * (o su base de datos) deja de responder, se bloquea con el aviso de "Sin conexión" hasta que vuelva.
 */
class AppViewModel(app: Application) : AndroidViewModel(app) {
    private val ajustes = Ajustes(app)
    private var api: ApiCliente? = null
    private var vigilancia: Job? = null
    private var busqueda: Job? = null

    var pantalla by mutableStateOf(Pantalla.Servidor); private set
    var ocupado by mutableStateOf(false); private set
    var error by mutableStateOf<String?>(null)
    /** Mensaje del bloqueo por falta de conexión (null = conectado). */
    var sinConexion by mutableStateOf<String?>(null); private set

    var servidor by mutableStateOf(ajustes.servidor)
    var usuario by mutableStateOf(ajustes.ultimoUsuario)
    var sesion by mutableStateOf<Sesion?>(null); private set
    /** Nombre del negocio que da el servidor (para la factura y los mensajes). */
    var negocio by mutableStateOf<String?>(null); private set
    /** Texto listo para el menú de compartir de Android (la pantalla lo abre y lo limpia). */
    var aCompartir by mutableStateOf<String?>(null)

    // Venta
    var textoBusqueda by mutableStateOf(""); private set
    var resultados by mutableStateOf<List<Producto>>(emptyList()); private set
    var carrito by mutableStateOf(Carrito()); private set
    var productoElegido by mutableStateOf<Producto?>(null)
    var cobrando by mutableStateOf(false)
    var clientes by mutableStateOf<List<Cliente>>(emptyList()); private set
    var ventaHecha by mutableStateOf<VentaRegistrada?>(null)
    /** Comprobantes fiscales que se pueden poner al cobrar (vacío: el negocio no los usa). */
    var tiposNcf by mutableStateOf<List<TipoComprobante>>(emptyList()); private set

    var panel by mutableStateOf<Panel?>(null); private set
    var periodo by mutableStateOf(Periodo.HOY); private set
    var resumen by mutableStateOf<ResumenReporte?>(null); private set
    var masVendidos by mutableStateOf<List<ProductoVendido>>(emptyList()); private set
    /** Gráficas del panel: lo vendido por día y por hora del período. */
    var barrasDia by mutableStateOf<List<Barra>>(emptyList()); private set
    var barrasHora by mutableStateOf<List<Barra>>(emptyList()); private set

    /** Productos agotados o por pedir (admin y almacén): número en la pestaña y aviso al entrar. */
    var alerta by mutableStateOf<AlertaStock?>(null); private set
    var verAlerta by mutableStateOf(false)

    /** Comprobantes fiscales (solo admin). */
    var comprobantes by mutableStateOf<ComprobantesInfo?>(null); private set

    // Inventario
    var invTexto by mutableStateOf(""); private set
    var invFiltro by mutableStateOf(FiltroInventario.PorPedir); private set
    var inventario by mutableStateOf<List<Producto>>(emptyList()); private set
    private var busquedaInv: Job? = null
    /** Ficha abierta del producto (entrada, salida, movimientos…). */
    var productoInv by mutableStateOf<FichaProducto?>(null); private set

    // Caja: null = no se sabe (o el programa de la PC no maneja caja todavía).
    var caja by mutableStateOf<EstadoCaja?>(null); private set
    var cajaCerrada by mutableStateOf<CajaCerrada?>(null)
    /** Cuadres cerrados recientes (el admin ve los de todos; el cajero, los suyos). null = no se sabe. */
    var cierres by mutableStateOf<List<CierreCaja>?>(null); private set

    // Clientes
    var cliTexto by mutableStateOf(""); private set
    var listaClientes by mutableStateOf<List<Cliente>?>(null); private set
    private var busquedaCli: Job? = null
    /** Cliente en el formulario: un Cliente con id 0 es uno nuevo. */
    var clienteEditado by mutableStateOf<Cliente?>(null)

    // Devoluciones
    var devoluciones by mutableStateOf<List<DevolucionHecha>?>(null); private set
    var facturaDevolver by mutableStateOf<VentaDetalle?>(null); private set

    // Fiao
    var fiaoTexto by mutableStateOf(""); private set
    var deudores by mutableStateOf<List<ClienteConDeuda>?>(null); private set
    var fiaoCliente by mutableStateOf<FiaoCliente?>(null); private set
    private var busquedaFiao: Job? = null

    // Historial de ventas
    var fechaVentas by mutableStateOf(LocalDate.now()); private set
    var ventasDia by mutableStateOf<List<VentaResumen>?>(null); private set
    var ventaVista by mutableStateOf<VentaDetalle?>(null); private set

    /** Secciones de la barra de abajo según el rol de quien inició sesión. */
    val secciones: List<Pantalla> get() = sesion?.let(Pantalla::de).orEmpty()
    val extras: List<Pantalla> get() = sesion?.let(Pantalla::extras).orEmpty()

    // Búsqueda del servidor en la red
    private val buscador = BuscadorServidores(app)
    private var busquedaRed: Job? = null
    var buscandoServidores by mutableStateOf(false); private set
    var servidoresEncontrados by mutableStateOf<List<ServidorEncontrado>>(emptyList()); private set
    /** Qué pasó en la última búsqueda, para explicarlo en pantalla (null = no se ha buscado). */
    var avisoBusqueda by mutableStateOf<String?>(null); private set

    // Actualización de la app desde los Releases de GitHub
    private val actualizador = Actualizador(app)
    private var ultimaRevision = 0L
    /** Versión nueva disponible (null = la app está al día o el usuario dijo "Más tarde"). */
    var actualizacion by mutableStateOf<Actualizacion?>(null); private set
    /** Avance de la descarga, 0..1 (null = no se está descargando). */
    var avanceDescarga by mutableStateOf<Float?>(null); private set
    /** APK ya descargado, listo para abrir el instalador. */
    var apkListo by mutableStateOf<File?>(null); private set
    val versionApp get() = actualizador.versionActual

    /** Se llama cada vez que la app pasa al frente; consulta GitHub como mucho cada 30 minutos. */
    fun revisarActualizacion(forzar: Boolean = false) {
        val ahora = System.currentTimeMillis()
        if (!forzar && ahora - ultimaRevision < 30 * 60_000L) return
        if (avanceDescarga != null || apkListo != null) return
        ultimaRevision = ahora
        viewModelScope.launch {
            // Sin internet no se molesta al usuario: se vuelve a intentar la próxima vez.
            runCatching { actualizador.buscar() }.onSuccess { actualizacion = it }
        }
    }

    fun descargarActualizacion() {
        val a = actualizacion ?: return
        if (avanceDescarga != null) return
        avanceDescarga = 0f
        viewModelScope.launch {
            try {
                apkListo = actualizador.descargar(a) { avanceDescarga = it }
            } catch (e: Exception) {
                error = "No se pudo descargar la actualización. Revise el internet e intente de nuevo."
            } finally {
                avanceDescarga = null
            }
        }
    }

    fun posponerActualizacion() {
        actualizacion = null
        apkListo = null
    }

    /** Android 17+: falta el permiso de red local, sin el cual no se ve la PC del negocio. */
    var faltaPermisoRed by mutableStateOf(PermisoRedLocal.falta(app)); private set

    init {
        // Sin el permiso de red local se espera a que el usuario responda el diálogo (ver permisoRedRespondido).
        if (!faltaPermisoRed) arrancar()
    }

    /** Si ya hay un servidor guardado, se prueba de una vez; si no, se busca en la red. */
    private fun arrancar() {
        if (servidor.isNotBlank()) conectar() else buscarServidores()
    }

    /** Respuesta del diálogo del permiso de red local (o de volver de los Ajustes del teléfono). */
    fun permisoRedRespondido(concedido: Boolean) {
        val faltaba = faltaPermisoRed
        faltaPermisoRed = !concedido
        if (concedido && faltaba) {
            avisoBusqueda = null
            if (pantalla == Pantalla.Servidor) arrancar()
        }
    }

    /** Recorre la red Wi-Fi buscando la API. Cada servidor aparece en la lista apenas responde. */
    fun buscarServidores() {
        if (buscandoServidores || faltaPermisoRed) return
        servidoresEncontrados = emptyList()
        avisoBusqueda = null
        buscandoServidores = true
        busquedaRed = viewModelScope.launch {
            try {
                val probadas = buscador.buscar { s ->
                    if (servidoresEncontrados.none { it.direccion == s.direccion }) servidoresEncontrados = servidoresEncontrados + s
                }
                avisoBusqueda = when {
                    probadas == 0 -> "El teléfono no está en una red Wi-Fi. Conéctelo al Wi-Fi del negocio."
                    servidoresEncontrados.isEmpty() -> "No se encontró el servidor. Revise que la API esté encendida en la PC " +
                        "y que el puerto 5080 esté permitido en el Firewall, o escriba la dirección."
                    else -> null
                }
            } finally {
                buscandoServidores = false
            }
        }
    }

    fun elegirServidor(s: ServidorEncontrado) {
        busquedaRed?.cancel()
        servidor = s.direccion
        conectar()
    }

    // ---------- Servidor y sesión ----------

    fun conectar() {
        val base = ApiCliente.direccion(servidor)
        if (base == null) { error = "Escriba la dirección del servidor, por ejemplo 192.168.1.10:5080."; return }
        tarea {
            val cliente = ApiCliente(base)
            negocio = cliente.estado().negocio
            api = cliente
            ajustes.servidor = servidor.trim()
            sinConexion = null
            pantalla = Pantalla.Login
        }
    }

    fun cambiarServidor() {
        cerrarSesion()
        sinConexion = null
        pantalla = Pantalla.Servidor
        if (servidoresEncontrados.isEmpty()) buscarServidores()
    }

    fun iniciarSesion(contrasena: String) {
        val cliente = api ?: return cambiarServidor()
        if (usuario.isBlank() || contrasena.isEmpty()) { error = "Escriba el usuario y la contraseña."; return }
        tarea {
            val s = cliente.login(usuario.trim(), contrasena)
            ajustes.ultimoUsuario = usuario.trim()
            sesion = s
            carrito = Carrito()
            val inicio = Pantalla.de(s).firstOrNull() ?: run {
                cliente.token = null
                sesion = null
                throw Rechazo("El usuario ${s.usuario} (${s.rol}) no tiene secciones en la app.")
            }
            vigilar()
            ir(inicio)
            if (s.puedeVerInventario) revisarStock(avisar = true)
        }
    }

    fun cerrarSesion() {
        vigilancia?.cancel()
        api?.token = null
        sesion = null
        carrito = Carrito()
        resultados = emptyList()
        textoBusqueda = ""
        panel = null
        resumen = null
        masVendidos = emptyList()
        inventario = emptyList(); invTexto = ""; invFiltro = FiltroInventario.PorPedir; productoInv = null; productoNuevo = null
        caja = null; cajaCerrada = null; cierres = null
        alerta = null; verAlerta = false; comprobantes = null; barrasDia = emptyList(); barrasHora = emptyList()
        listaClientes = null; cliTexto = ""; clienteEditado = null
        devoluciones = null; facturaDevolver = null
        deudores = null; fiaoCliente = null; fiaoTexto = ""
        ventasDia = null; ventaVista = null; fechaVentas = LocalDate.now()
        if (pantalla != Pantalla.Servidor) pantalla = Pantalla.Login
    }

    fun ir(p: Pantalla) {
        pantalla = p
        when (p) {
            Pantalla.Venta -> cargarCaja()
            Pantalla.Caja -> { cargarCaja(); cargarCierres() }
            Pantalla.Comprobantes -> cargarComprobantes()
            Pantalla.Clientes -> cargarClientes()
            Pantalla.Devoluciones -> { facturaDevolver = null; cargarDevoluciones() }
            Pantalla.Panel -> cargarPanel()
            Pantalla.Inventario -> cargarInventario()
            Pantalla.Fiao -> { fiaoCliente = null; cargarDeudores() }
            Pantalla.Ventas -> { ventaVista = null; cargarVentas() }
            else -> {}
        }
    }

    /** Atrás: cierra el detalle abierto o vuelve a la primera sección. false si no hay a dónde volver. */
    fun atras(): Boolean {
        when {
            fiaoCliente != null -> fiaoCliente = null
            ventaVista != null -> ventaVista = null
            productoNuevo != null -> productoNuevo = null
            productoInv != null -> productoInv = null
            facturaDevolver != null -> facturaDevolver = null
            pantalla in extras && pantalla !in secciones -> ir(Pantalla.Mas)
            secciones.firstOrNull()?.let { it != pantalla } == true -> ir(secciones.first())
            else -> return false
        }
        return true
    }

    /** Cada 20 segundos confirma que el servidor y la base siguen ahí. */
    private fun vigilar() {
        vigilancia?.cancel()
        vigilancia = viewModelScope.launch {
            while (isActive) {
                delay(20_000)
                try {
                    api?.estado()
                    sinConexion = null
                } catch (e: SinConexion) {
                    sinConexion = e.message
                } catch (_: Exception) { }
            }
        }
    }

    fun reintentarConexion() = tarea {
        api?.estado() ?: return@tarea cambiarServidor()
        sinConexion = null
    }

    // ---------- Venta ----------

    fun buscar(texto: String) {
        textoBusqueda = texto
        busqueda?.cancel()
        if (texto.isBlank()) { resultados = emptyList(); return }
        busqueda = viewModelScope.launch {
            delay(300) // esperar a que termine de escribir
            llamar { resultados = api!!.buscarProductos(texto.trim()) }
        }
    }

    /** Código leído con la cámara o escrito: si existe, se abre para elegir la cantidad. */
    fun buscarCodigo(codigo: String) = tarea {
        val p = api!!.productoPorCodigo(codigo)
        if (p == null) error = "No hay un producto activo con el código $codigo."
        else productoElegido = p
    }

    fun agregar(p: Producto, cantidad: BigDecimal?): Boolean {
        errorCantidad(p, cantidad)?.let { error = it; return false }
        val total = carrito.cantidadDe(p.productoId) + cantidad!!
        if (total > p.stock) {
            error = "Stock insuficiente de \"${p.nombre}\": hay ${p.stock.cantidad()} y lleva ${total.cantidad()}."
            return false
        }
        carrito = carrito.agregar(p, cantidad)
        productoElegido = null
        return true
    }

    fun quitar(indice: Int) { carrito = carrito.quitar(indice) }

    fun abrirCobro() {
        if (carrito.vacio) return
        if (cajaFaltaAbrir) { error = "Abra la caja antes de cobrar."; return }
        cobrando = true
        if (clientes.isEmpty()) viewModelScope.launch { llamar { clientes = api!!.clientes() } }
        viewModelScope.launch { llamar { tiposNcf = api!!.tiposNcf() } }
    }

    fun cobrar(
        credito: Boolean, montoRecibido: BigDecimal?, clienteId: Int?, descuento: BigDecimal? = BigDecimal.ZERO,
        tipoNcf: String? = null, rnc: String = "", razonSocial: String = "",
    ) {
        val recibido = montoRecibido ?: BigDecimal.ZERO
        val rebaja = descuento ?: BigDecimal.ZERO
        if (rebaja.signum() < 0 || rebaja > carrito.total) { error = "El descuento no puede ser negativo ni mayor que el total."; return }
        if (!credito && recibido < carrito.total - rebaja) { error = "El dinero recibido no cubre el total."; return }
        if (credito && clienteId == null) { error = "Elija el cliente para vender a crédito."; return }
        if (tipoNcf == "B01" && rnc.count(Char::isDigit) !in listOf(9, 11)) { error = "Escriba el RNC (9 dígitos) o la cédula (11) del cliente."; return }
        if (tipoNcf == "B01" && razonSocial.isBlank()) { error = "Escriba la razón social del cliente."; return }
        tarea {
            ventaHecha = api!!.vender(SolicitudVenta(
                lineas = carrito.lineas.map { LineaVenta(it.producto.productoId, it.cantidad) },
                tipoPago = if (credito) TiposPago.CREDITO else TiposPago.EFECTIVO,
                clienteId = if (credito) clienteId else null,
                descuento = rebaja,
                montoRecibido = recibido,
                tipoNcf = tipoNcf,
                rncCliente = rnc.takeIf { tipoNcf == "B01" },
                razonSocial = razonSocial.trim().takeIf { tipoNcf == "B01" },
            ))
            cobrando = false
            carrito = Carrito()
            resultados = emptyList()
            textoBusqueda = ""
        }
    }

    /** Trae la factura de la venta y la deja lista para compartir. */
    fun compartirVenta(ventaId: Int) = tarea { aCompartir = com.gbpcolmadonet.app.logica.textoFactura(negocio, api!!.venta(ventaId)) }

    // ---------- Panel ----------

    fun cargarPanel() {
        viewModelScope.launch { llamar { panel = api!!.panel() } }
        cargarReporte(periodo)
    }

    fun cargarReporte(p: Periodo) {
        periodo = p
        viewModelScope.launch {
            llamar {
                val hoy = LocalDate.now()
                resumen = api!!.resumen(p.desde(hoy), hoy)
                masVendidos = api!!.masVendidos(p.desde(hoy), hoy).sortedByDescending { it.vendido }.take(10)
                // Por día: con "Hoy" se ve la semana, para tener con qué comparar.
                val desdeDias = if (p == Periodo.HOY) Periodo.SIETE_DIAS.desde(hoy) else p.desde(hoy)
                barrasDia = try { barrasPorDia(api!!.porDia(desdeDias, hoy)) } catch (_: com.gbpcolmadonet.app.datos.NoEncontrado) { emptyList() }
                barrasHora = try { barrasPorHora(api!!.porHora(p.desde(hoy), hoy)) } catch (_: com.gbpcolmadonet.app.datos.NoEncontrado) { emptyList() }
            }
        }
    }

    // ---------- Inventario ----------

    fun buscarInventario(texto: String) {
        invTexto = texto
        busquedaInv?.cancel()
        busquedaInv = viewModelScope.launch {
            delay(300)
            llamar { cargarInventarioAhora() }
        }
    }

    fun filtrarInventario(f: FiltroInventario) {
        invFiltro = f
        cargarInventario()
    }

    fun cargarInventario() {
        busquedaInv?.cancel()
        busquedaInv = viewModelScope.launch { llamar { cargarInventarioAhora() } }
    }

    /** Cuenta lo agotado y por pedir; con avisar = true muestra el aviso (al entrar). */
    fun revisarStock(avisar: Boolean = false) {
        if (sesion?.puedeVerInventario != true) return
        viewModelScope.launch {
            llamar {
                alerta = alertaStock(api!!.porPedir())
                if (avisar && alerta != null) verAlerta = true
            }
        }
    }

    fun verPorPedir() {
        verAlerta = false
        invTexto = ""
        invFiltro = FiltroInventario.PorPedir
        productoInv = null
        ir(Pantalla.Inventario)
    }

    private suspend fun cargarInventarioAhora() {
        val t = invTexto.trim()
        inventario = when {
            t.isNotEmpty() -> api!!.buscarProductos(t)
            invFiltro == FiltroInventario.PorPedir -> api!!.porPedir().also { alerta = alertaStock(it) }
            invFiltro == FiltroInventario.PorRecibir -> api!!.porRecibir()
            else -> api!!.buscarProductos("")
        }
    }

    /** Código escaneado en Inventario: abre la ficha; si no existe, ofrece crearlo con ese código. */
    fun inventarioPorCodigo(codigo: String) = tarea {
        val p = api!!.productoPorCodigo(codigo)
        if (p == null) nuevoProducto(codigo.trim())
        else productoInv = api!!.ficha(p.productoId)
    }

    /** Formulario de producto nuevo abierto (con el código ya puesto, si vino del escáner). */
    var productoNuevo by mutableStateOf<String?>(null)
    var catalogos by mutableStateOf(Catalogos()); private set

    fun nuevoProducto(codigo: String = "") {
        productoNuevo = codigo
        viewModelScope.launch { llamar { catalogos = api!!.catalogos() } }
    }

    fun crearProducto(datos: SolicitudProducto) {
        when {
            datos.codigo.isBlank() -> { error = "El código de barras es obligatorio."; return }
            datos.nombre.isBlank() -> { error = "Escriba el nombre del producto."; return }
            datos.categoria.isBlank() -> { error = "Elija o escriba la categoría."; return }
            datos.proveedor.isBlank() -> { error = "Elija o escriba el proveedor."; return }
            datos.precioVenta.signum() <= 0 -> { error = "Escriba el precio de venta."; return }
            datos.precioVenta < datos.precioCompra -> { error = "El precio de venta no debe ser menor que el de compra."; return }
        }
        tarea {
            productoInv = api!!.crearProducto(datos)
            productoNuevo = null
            error = "Producto ${datos.nombre.trim()} creado." +
                if (productoInv?.hayPorRecibir == true) " Registre la entrada cuando llegue." else " El stock empieza en 0."
        }
    }

    fun abrirProducto(p: Producto) = tarea { productoInv = api!!.ficha(p.productoId) }

    fun cerrarProducto() {
        productoInv = null
        cargarInventario()
    }

    /**
     * Entrada (lo contado), salida (con motivo), abrir paquete o por recibir (administrador).
     * Devuelve por aviso cómo quedó; la ficha se recarga con el stock nuevo.
     */
    fun moverInventario(accion: String, cantidad: BigDecimal?, motivo: String? = null, alTerminar: () -> Unit = {}) {
        val f = productoInv ?: return
        if (cantidad == null || cantidad.signum() < 0 || (cantidad.signum() == 0 && accion != "por-recibir")) {
            error = "Escriba una cantidad válida."; return
        }
        tarea {
            api!!.moverInventario(f.producto.productoId, accion, cantidad, motivo?.trim())
            productoInv = api!!.ficha(f.producto.productoId)
            alTerminar()
            error = when (accion) {
                "entrada" -> "Entrada registrada. Ahora hay ${productoInv!!.producto.stock.cantidad()}."
                "salida" -> "Salida registrada. Quedan ${productoInv!!.producto.stock.cantidad()}."
                "abrir-paquete" -> "Paquete abierto: las unidades pasaron a ${f.paqueteAbreEn ?: "el producto suelto"}."
                else -> if (cantidad.signum() == 0) "Se canceló lo que se esperaba recibir." else "Se esperan ${cantidad.cantidad()} de ${f.producto.nombre}."
            }
        }
    }

    fun desbloquearConteo() {
        val f = productoInv ?: return
        tarea {
            api!!.desbloquearConteo(f.producto.productoId)
            productoInv = api!!.ficha(f.producto.productoId)
            error = "Almacén puede contar de nuevo."
        }
    }

    fun cambiarPrecio(precio: BigDecimal?, minimo: BigDecimal?, alTerminar: () -> Unit) {
        val f = productoInv ?: return
        if (precio == null || precio.signum() <= 0) { error = "Escriba un precio válido."; return }
        if (minimo != null && minimo.signum() < 0) { error = "El mínimo no puede ser negativo."; return }
        tarea {
            api!!.cambiarPrecio(f.producto.productoId, precio, minimo)
            productoInv = api!!.ficha(f.producto.productoId)
            alTerminar()
            error = "Precio guardado."
        }
    }

    // ---------- Caja ----------

    fun cargarCaja() {
        viewModelScope.launch {
            // Si el programa de la PC no maneja caja (versión vieja) no se bloquea la venta.
            caja = try { api?.caja() } catch (e: kotlinx.coroutines.CancellationException) { throw e } catch (_: Exception) { null }
        }
    }

    /** Admin y cajero venden con la caja abierta, como en el programa. */
    val cajaFaltaAbrir: Boolean get() = caja?.abierta == false

    fun abrirCaja(monto: BigDecimal?) {
        if (monto == null || monto.signum() < 0) { error = "Escriba el efectivo con que abre (0 o más)."; return }
        tarea {
            caja = api!!.abrirCaja(monto)
            error = "Caja abierta con RD$ ${monto.dinero()}."
        }
    }

    fun cerrarCaja(monto: BigDecimal?) {
        if (monto == null || monto.signum() < 0) { error = "Escriba el efectivo que entrega (0 o más)."; return }
        tarea {
            cajaCerrada = api!!.cerrarCaja(monto)
            caja = api!!.caja()
            cierres = try { api!!.cierres() } catch (_: com.gbpcolmadonet.app.datos.NoEncontrado) { null }
        }
    }

    fun cargarCierres() {
        viewModelScope.launch {
            cierres = try { api?.cierres() } catch (e: kotlinx.coroutines.CancellationException) { throw e } catch (_: Exception) { null }
        }
    }

    /** El cuadre en texto para WhatsApp (lo busca en la lista; si no está, la vuelve a pedir). */
    fun compartirCuadre(cierreId: Int) = tarea {
        val c = cierres?.firstOrNull { it.cierreId == cierreId }
            ?: api!!.cierres().also { cierres = it }.firstOrNull { it.cierreId == cierreId }
            ?: throw Rechazo("No se encontró el cuadre. Actualice Cuadra POS en la PC.")
        aCompartir = com.gbpcolmadonet.app.logica.textoCuadre(negocio, c)
    }

    // ---------- Comprobantes fiscales ----------

    fun cargarComprobantes() {
        viewModelScope.launch { llamar { comprobantes = api!!.comprobantes() } }
    }

    fun agregarSecuencia(tipo: String, desde: String, hasta: String, vence: LocalDate?, alTerminar: () -> Unit) {
        val d = desde.trim().toLongOrNull()
        val h = hasta.trim().toLongOrNull()
        if (d == null || h == null) { error = "Escriba los números desde y hasta (solo dígitos, sin la letra)."; return }
        tarea {
            api!!.agregarSecuencia(SolicitudSecuencia(tipo, d, h, vence?.toString()))
            comprobantes = api!!.comprobantes()
            error = "Rango de $tipo registrado."
            alTerminar()
        }
    }

    fun activarSecuencia(id: Int, activa: Boolean) = tarea {
        api!!.activarSecuencia(id, activa)
        comprobantes = api!!.comprobantes()
    }

    // ---------- Clientes ----------

    fun buscarClientes(texto: String) {
        cliTexto = texto
        busquedaCli?.cancel()
        busquedaCli = viewModelScope.launch {
            delay(300)
            llamar { listaClientes = api!!.todosLosClientes(texto.trim()) }
        }
    }

    fun cargarClientes() {
        busquedaCli?.cancel()
        busquedaCli = viewModelScope.launch { llamar { listaClientes = api!!.todosLosClientes(cliTexto.trim()) } }
    }

    fun guardarCliente(nombre: String, telefono: String, activo: Boolean) {
        val c = clienteEditado ?: return
        if (nombre.isBlank()) { error = "Escriba el nombre del cliente."; return }
        tarea {
            val guardado = api!!.guardarCliente(c.clienteId.takeIf { it != 0 }, SolicitudCliente(nombre.trim(), telefono.trim().ifEmpty { null }, activo))
            clienteEditado = null
            clientes = emptyList() // la lista para fiar se vuelve a pedir al cobrar
            listaClientes = api!!.todosLosClientes(cliTexto.trim())
            error = if (c.clienteId == 0) "Cliente ${guardado.nombre} registrado." else "Cliente guardado."
        }
    }

    // ---------- Devoluciones ----------

    fun cargarDevoluciones() {
        viewModelScope.launch { llamar { devoluciones = api!!.devoluciones() } }
    }

    fun buscarFactura(numero: String) {
        val id = numero.trim().trimStart('#').toIntOrNull()
        if (id == null || id <= 0) { error = "Escriba el número de la factura."; return }
        tarea { facturaDevolver = api!!.facturaParaDevolver(id) }
    }

    /** Desde el historial (administrador): abre la factura en Devoluciones. */
    fun devolverDeVenta(ventaId: Int) {
        ventaVista = null
        pantalla = Pantalla.Devoluciones
        cargarDevoluciones()
        tarea { facturaDevolver = api!!.facturaParaDevolver(ventaId) }
    }

    fun devolver(linea: LineaVendida, cantidad: BigDecimal?, accion: String, motivo: String, alTerminar: () -> Unit) {
        val f = facturaDevolver ?: return
        val productoId = linea.productoId ?: return
        if (cantidad == null || cantidad.signum() <= 0) { error = "Escriba cuánto devuelve."; return }
        if (motivo.isBlank()) { error = "Escriba el motivo de la devolución."; return }
        tarea {
            val d = api!!.devolver(SolicitudDevolucion(f.ventaId, productoId, cantidad, accion, motivo.trim()))
            facturaDevolver = api!!.facturaParaDevolver(f.ventaId)
            devoluciones = api!!.devoluciones()
            alTerminar()
            error = "Devolución registrada. Reembolso: RD$ ${d.reembolso.dinero()}."
        }
    }

    // ---------- Fiao ----------

    fun buscarDeudores(texto: String) {
        fiaoTexto = texto
        busquedaFiao?.cancel()
        busquedaFiao = viewModelScope.launch {
            delay(300)
            llamar { deudores = api!!.deudores(texto.trim()) }
        }
    }

    fun cargarDeudores() {
        busquedaFiao?.cancel()
        busquedaFiao = viewModelScope.launch { llamar { deudores = api!!.deudores(fiaoTexto.trim()) } }
    }

    fun abrirFiao(clienteId: Int) = tarea { fiaoCliente = api!!.fiaoCliente(clienteId) }

    fun cerrarFiao() {
        fiaoCliente = null
        cargarDeudores()
    }

    /** Abono a una cuenta. Devuelve por aviso el balance que queda. */
    fun abonar(cuentaId: Int, monto: BigDecimal?) {
        val c = fiaoCliente ?: return
        if (monto == null || monto.signum() <= 0) { error = "Escriba cuánto abona."; return }
        tarea {
            val r = api!!.abonar(cuentaId, monto)
            fiaoCliente = api!!.fiaoCliente(c.clienteId)
            error = "Abono de RD$ ${r.monto.dinero()} registrado. " +
                if (r.balanceCliente.signum() <= 0) "${c.nombre} quedó al día." else "Debe RD$ ${r.balanceCliente.dinero()}."
        }
    }

    // ---------- Historial de ventas ----------

    fun cambiarFechaVentas(dias: Long) {
        val nueva = fechaVentas.plusDays(dias)
        if (nueva.isAfter(LocalDate.now())) return
        fechaVentas = nueva
        cargarVentas()
    }

    fun cargarVentas() {
        ventasDia = null
        viewModelScope.launch { llamar { ventasDia = api!!.ventasDelDia(fechaVentas) } }
    }

    fun verVenta(ventaId: Int) = tarea { ventaVista = api!!.venta(ventaId) }

    fun cerrarVenta() { ventaVista = null }

    // ---------- Manejo común de errores ----------

    private fun tarea(bloque: suspend () -> Unit) {
        if (ocupado) return
        viewModelScope.launch {
            ocupado = true
            try { llamar(bloque) } finally { ocupado = false }
        }
    }

    private suspend fun llamar(bloque: suspend () -> Unit) {
        try {
            bloque()
        } catch (e: SinConexion) {
            if (pantalla == Pantalla.Servidor) error = e.message else sinConexion = e.message
        } catch (e: SesionVencida) {
            cerrarSesion()
            error = e.message
        } catch (e: kotlinx.coroutines.CancellationException) {
            throw e
        } catch (e: Exception) {
            error = e.message ?: "Ocurrió un error."
        }
    }
}
