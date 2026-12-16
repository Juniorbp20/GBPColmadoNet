# Manual de usuario — GBPColmadoNet

Versión 1.1.0 · diciembre de 2026

## Contenido

1. [Qué es GBPColmadoNet](#qué-es-gbpcolmadonet)
2. [Instalación y primer arranque](#instalación-y-primer-arranque)
3. [Iniciar sesión y abrir la caja](#iniciar-sesión-y-abrir-la-caja)
4. [Panel principal y menú](#panel-principal-y-menú)
5. [Venta rápida](#venta-rápida)
6. [Inventario](#inventario)
7. [Clientes y cuentas por cobrar](#clientes-y-cuentas-por-cobrar)
8. [Proveedores](#proveedores)
9. [Cuadre de caja y cerrar sesión](#cuadre-de-caja-y-cerrar-sesión)
10. [Bloqueo por inactividad](#bloqueo-por-inactividad)
11. [Reportes e historial](#reportes-e-historial)
12. [Configuración, usuarios y respaldos](#configuración-usuarios-y-respaldos)
13. [Problemas frecuentes](#problemas-frecuentes)

## Qué es GBPColmadoNet

GBPColmadoNet es el sistema del colmado para vender, controlar el inventario, llevar los fiados y cuadrar la caja desde una sola computadora. Este manual explica cada pantalla paso a paso, con imágenes del programa.

Cada persona entra con su propio usuario. Lo que ve en el menú depende de su rol:

| Rol | Qué hace | Pantallas principales |
| --- | --- | --- |
| Administrador | Controla todo el negocio | Todas, incluidas Reportes, Configuración y Usuarios |
| Cajero | Vende y cuadra su caja | Venta rápida, Cuadre de caja, Clientes, Cuentas por cobrar, historial de ventas |
| Almacén | Recibe y saca mercancía | Entradas y salidas, Productos, Por recibir, Por pedir, Devoluciones, Proveedores |

El administrador y el cajero trabajan con caja: al entrar abren la caja con el efectivo inicial y, para salir, hacen el cuadre.

**Lo que necesita la computadora:** Windows 10 u 11, SQL Server Express instalado (instancia `.\SQLEXPRESS`) y, para el ticket, una impresora configurada en Windows.

## Instalación y primer arranque

El programa prepara la base de datos solo: no hace falta correr comandos. Al abrirlo revisa la base y, si hace falta, la crea o la actualiza.

1. Encienda SQL Server Express (normalmente arranca solo con Windows).
2. Abra GBPColmadoNet.
3. La primera vez se crea la base `GBPColmadoDB` y aparece el inicio de sesión.
4. Si instaló una versión nueva del programa, primero se guarda un respaldo de la base y después se actualiza. Al terminar sale el aviso **Base de datos actualizada** con la carpeta del respaldo.

Mensajes que pueden aparecer al abrir:

| Mensaje | Qué significa | Qué hacer |
| --- | --- | --- |
| Base de datos no disponible | SQL Server está apagado o no responde | Encienda SQL Server y pulse **Reintentar** |
| No se pudo hacer un respaldo antes | Hay que actualizar, pero el respaldo falló | Pulse **No** y revise la carpeta de respaldos; **Sí** actualiza sin respaldo |
| Base de datos sin historial | La base se creó fuera del programa y no se puede actualizar sola | El programa no toca nada; puede abrirlo igual o pedir ayuda técnica |

El logo del negocio se guarda en `C:\GBPColmado\SystemLogo.png` y los respaldos, por defecto, en `C:\GBPColmado\Respaldos`.

## Iniciar sesión y abrir la caja

Cada turno empieza con el usuario y la contraseña. Si quien entra es administrador o cajero y no tiene una caja abierta, el programa pide el efectivo inicial.

![Pantalla de inicio de sesión con el logo del negocio](manual/01-login.jpg)

*Inicio de sesión: usuario, contraseña y el logo del negocio a la izquierda.*

1. Escriba su **Usuario** y su **Contraseña**. Marque **Mostrar contraseña** si quiere ver lo que escribe.
2. Pulse **Iniciar sesión** o la tecla Enter.
3. Si aparece **Apertura de caja**, cuente el efectivo de la gaveta, escríbalo en **Monto inicial en caja (RD$)** y pulse **Abrir caja**.
4. Se abre el panel principal.

![Ventana Apertura de caja con el monto inicial](manual/02-apertura.jpg)

*Apertura de caja: el efectivo con que empieza el turno.*

Si pulsa **Salir** en la apertura de caja, vuelve al inicio de sesión: sin caja abierta no se puede vender. Si el cajero ya tenía una caja abierta de antes (por ejemplo, se fue la luz antes del cuadre), entra directo con esa caja.

## Panel principal y menú

El panel principal muestra cómo va el día de un vistazo. Se actualiza solo y con el botón de la flecha circular, arriba a la derecha.

![Panel principal con tarjetas, gráfico y menú lateral](manual/03-panel.jpg)

*Panel principal del cajero: el menú solo muestra las opciones de su rol.*

- **Tarjetas de arriba:** ventas de hoy, ganancia estimada, fiados pendientes, productos activos y stock crítico.
- **Ventas de los últimos 7 días:** una barra por día.
- **Productos con stock crítico** y **Últimas ventas:** listas cortas. Al hacer clic en stock crítico, administrador y almacén van a **Por pedir**.
- **Aviso de conteos:** solo el administrador lo ve cuando una entrada de mercancía quedó bloqueada por conteos que no coincidieron.

El menú de la izquierda muestra el logo y el nombre del negocio, las opciones del rol y, abajo, el usuario y **Cerrar sesión**. El botón de tres rayas lo hace más angosto; así, pase el ratón sobre un icono para ver su nombre.

## Venta rápida

Venta rápida es la caja registradora: se agregan los productos, se cobra y sale la factura. Cada artículo muestra su precio, el ITBIS que se le suma y el total; el **TOTAL A PAGAR** ya incluye el ITBIS.

![Venta rápida con dos artículos y el cambio calculado](manual/04-venta.jpg)

*Venta de ejemplo: total RD$ 313.88, recibido RD$ 500 y cambio RD$ 186.12.*

1. Ponga la **Cantidad** (por defecto 1).
2. En **Producto o código de barras**, escanee el producto o escriba el código y pulse Enter: se agrega solo. También puede buscarlo por nombre, elegirlo y pulsar **Agregar**.
3. Repita con cada producto. Para quitar uno, selecciónelo y pulse **Quitar artículo** o la tecla Supr.
4. Si hay descuento, escríbalo en **Descuento (RD$)**.
5. Escriba el **Dinero recibido (RD$)**; el programa calcula el **Cambio**.
6. Pulse **Cobrar (F12)**, revise el resumen y confirme. Se guarda la venta y se genera la factura.

**Productos por peso** (libra, onza): debajo del producto aparecen botones rápidos como ¼ lb y ½ lb, y la casilla **Por monto RD$**. Con ella, si el cliente pide "50 pesos de queso", el programa calcula cuánto pesa.

**Venta a crédito (fiado):** elija el cliente en **Cliente** (en lugar de Consumidor Final). Aparece **Tipo de pago**: elija **Crédito** y cobre. La deuda pasa a **Cuentas por cobrar**.

| Tecla | Qué hace |
| --- | --- |
| F2 | Ir a buscar producto |
| F12 | Cobrar |
| Supr | Quitar el artículo seleccionado |

Si un producto no tiene stock suficiente, el programa avisa y no lo agrega. **Cancelar venta** vacía la venta actual.

## Inventario

El stock solo cambia con ventas, entradas, salidas y devoluciones. Cada cambio queda en **Historial > Movimientos de inventario**, con quién lo hizo.

### Productos

En **Inventario > Productos** está la lista completa. Busque por nombre, código o ID; haga doble clic para modificar. Los botones de arriba llevan a **Nuevo producto**, **Modificar**, **Entrada**, **Salida** y **Movimientos**. En **Más** están **Abrir paquete**, **Importar desde Excel o CSV**, **Exportar inventario** y **Descargar plantilla para importar**. **Desactivar** oculta un producto sin borrar su historial, y **Ver inactivos** lo recupera.

![Lista de productos con sus botones](manual/05-productos.jpg)

*Inventario > Productos: costo, precio, stock e ITBIS de cada producto.*

Al crear un producto se llena:

- Código de barras, nombre, categoría y proveedor.
- **Se vende por:** Unidad, Paquete, Libra u Onza.
- **Precio de compra**, **Precio de venta** y **Tasa de ITBIS** (0 %, 10 %, 18 % o 28 %).
- **Stock mínimo:** por debajo de este número el producto sale en stock crítico y en Por pedir.
- **Cantidad esperada:** la mercancía que almacén debe recibir. El stock empieza en 0 y sube cuando almacén registra la entrada.

Mientras escribe los precios, el programa muestra el **ITBIS**, el **Precio final** (precio de venta más ITBIS) y la **Ganancia** (precio de venta menos precio de compra). La ganancia sale en verde si es positiva y en rojo si es cero o negativa.

![Nuevo producto con el ITBIS, el precio final y la ganancia calculados](manual/06-nuevo-producto.jpg)

*Compra a RD$ 30 y venta a RD$ 40 con ITBIS de 18 %: ITBIS RD$ 7.20, precio final RD$ 47.20 y ganancia RD$ 10.00.*

### Por recibir y Entrada de mercancía

La mercancía nueva se recibe con un conteo a ciegas: almacén cuenta sin ver la cantidad que se espera.

1. El administrador indica la **Cantidad esperada** del producto (al crearlo o en **Por recibir > Cambiar cantidad**).
2. Almacén abre **Entradas y salidas**, pulsa **Entrada** y escanea el código.
3. Cuenta la mercancía y escribe la **Cantidad contada**.
4. Pulsa **Guardar**. Si coincide, sube el stock y sale el nuevo total.
5. Si no coincide, no se registra nada y debe contar de nuevo. Tiene 3 intentos.
6. Al tercer fallo la entrada se bloquea. El administrador ve el aviso en el panel, revisa la mercancía y la desbloquea en **Por recibir**.

![Entrada de mercancía con la cantidad contada](manual/07-entrada.jpg)

*Entrada de mercancía: almacén escribe lo que contó, sin ver la cantidad esperada.*

### Salida de mercancía

Para sacar mercancía que no se vende (vencida, dañada, consumo de la casa): busque el producto, escriba la **Cantidad a retirar** y el **Motivo de la salida**, y guarde.

### Por pedir y Abrir paquete

**Por pedir** lista los productos en su stock mínimo o por debajo, agrupados por proveedor; se puede exportar para hacer el pedido. **Pasar a Por recibir** los deja listos para la próxima entrada.

**Abrir paquete** pasa paquetes al producto suelto para venderlos por unidad. Por ejemplo, un paquete de 24 refrescos se convierte en 24 refrescos sueltos.

### Devoluciones

En **Devoluciones > Registrar devolución** se elige la venta, el producto, la cantidad, el motivo y el destino de la mercancía:

| Destino | Efecto en el stock |
| --- | --- |
| Devolver al inventario | Vuelve a sumar al stock |
| Artículo dañado (Desechar) | No vuelve al stock; queda para reportar al proveedor |
| Cambio por artículo nuevo | Sale otra unidad del stock para el cliente |

No se puede devolver más de lo que se compró en esa venta.

## Clientes y cuentas por cobrar

Los fiados se llevan por cliente: cada venta a crédito crea una cuenta por cobrar a nombre del cliente, y cada abono baja su balance. También se puede crear una cuenta a mano con **Nueva cuenta**.

**Registrar un cliente:** en **Clientes > Clientes**, pulse **Nuevo cliente**, llene sus datos y guarde. Haga doble clic en un cliente para modificarlo.

**Cobrar un abono:**

1. Abra **Clientes > Cuentas por cobrar**.
2. Haga doble clic en la cuenta del cliente. Arriba ve la deuda, lo abonado y el balance.
3. Escriba el **Monto del abono (RD$)** y pulse **Registrar abono**.
4. Si el cliente paga más de lo que debe, el programa ofrece saldar la cuenta y le dice cuánto devolver de cambio.

La tarjeta **Fiados pendientes** del panel principal suma lo que deben todos los clientes.

## Proveedores

En **Inventario > Proveedores** se registran las empresas que surten el colmado. Pulse **Nuevo proveedor**, llene los datos y guarde; doble clic para modificar. Cada producto se asocia a un proveedor, y así **Por pedir** agrupa lo que falta por proveedor.

**Historial > Proveedores** muestra los productos de cada proveedor con sus precios y su stock.

## Cuadre de caja y cerrar sesión

El cuadre cierra la caja del turno y termina la sesión: después vuelve el inicio de sesión para el siguiente usuario.

1. Pulse **Cuadre de caja** en el menú.
2. Revise lo **Esperado en caja**: monto inicial, más las ventas en efectivo, más los abonos recibidos. Las ventas a crédito no entran en la caja.
3. Cuente el efectivo y escríbalo en **Efectivo contado en caja (RD$)**.
4. Mire la **Diferencia**: en 0.00 dice **Caja cuadrada**; si no, muestra cuánto sobra o falta.
5. Pulse **Confirmar cuadre**. Se guarda el cuadre, se hace un respaldo de la base y aparece el inicio de sesión.

![Cuadre de caja con un faltante de RD$ 50](manual/08-cuadre.jpg)

*Cuadre con faltante: se esperaban RD$ 2,000 y se contaron RD$ 1,950.*

**Cerrar sesión** (abajo en el menú) también vuelve al inicio de sesión y cierra las ventanas abiertas de ese usuario. Un administrador o cajero con la caja abierta no puede cerrar sesión ni el programa: primero debe hacer el cuadre. Cerrar la ventana principal con la X termina el programa.

## Bloqueo por inactividad

Si nadie usa el programa durante un rato, la pantalla se tapa para que otra persona no venda con la sesión abierta. Por defecto pasa a los 10 minutos; se cambia en **Configuración > Bloquear sin uso (min)**, y 0 lo apaga.

1. Aparece la pantalla **Sistema bloqueado** con el usuario de la sesión.
2. Escriba la contraseña de ese usuario y pulse **Desbloquear**.
3. También puede desbloquear un administrador: cambie el **Usuario** por el suyo y escriba su contraseña.

![Pantalla Sistema bloqueado pidiendo la contraseña](manual/09-bloqueo.jpg)

*Pantalla de bloqueo: tapa todo hasta que se escriba la contraseña.*

El bloqueo no cierra nada: una venta a medias sigue igual al desbloquear. Mover el ratón, hacer clic, escribir o escanear dentro del programa reinicia la cuenta.

## Reportes e historial

**Reportes** (solo administrador) resume un período. Elija **Hoy**, **Esta semana**, **Este mes**, **Mes pasado** o un rango con **Desde** y **Hasta**. Muestra lo vendido, la ganancia estimada y el margen, el ticket promedio, el ITBIS y los descuentos, el fiado nuevo y los abonos, las devoluciones, los productos más vendidos, los productos sin ventas y el inventario valorizado. **Exportar** guarda el reporte en un archivo.

En **Historial**:

| Pantalla | Qué muestra |
| --- | --- |
| Ventas | Ventas por fechas y cliente; doble clic reimprime la factura |
| Movimientos de inventario | Cada cambio de stock y quién lo hizo |
| Clientes | Productos comprados por cada cliente |
| Proveedores | Productos de cada proveedor con precios y stock |

## Configuración, usuarios y respaldos

**Sistema > Configuración** (solo administrador) reúne los datos del negocio y los ajustes del programa. Los cambios se aplican al pulsar **Guardar**.

![Pantalla de Configuración con datos, logo, usuarios y respaldo](manual/10-configuracion.jpg)

*Configuración: todo cabe en una pantalla.*

- **Datos del negocio:** nombre comercial, RNC, teléfono, dirección, ciudad, correo y una descripción corta. El nombre sale en el menú, en el inicio de sesión y en la factura.
- **Ticket e impresión:** impresora por defecto, margen de ganancia sugerido (%), mensaje al pie del ticket y los minutos para el bloqueo.
- **Logo:** **Cambiar logo...** elige una imagen; sale en el menú y en el inicio de sesión.
- **Usuarios:** **Ver usuarios** lista quién tiene acceso; **Nuevo usuario** crea uno con su rol.
- **Respaldo:** muestra el último respaldo. **Respaldar ahora** hace uno al momento, **Abrir carpeta** muestra los archivos y **Cambiar carpeta** elige otra ubicación, por ejemplo una memoria USB o una carpeta de OneDrive.

El programa hace un respaldo solo en cada cuadre de caja y antes de actualizar la base. Guarda los más recientes, borra los viejos y copia el logo junto a ellos.

## Problemas frecuentes

| Problema | Causa | Solución |
| --- | --- | --- |
| Las pantallas salen vacías o no abre | SQL Server está apagado | Encienda el servicio SQL Server (SQLEXPRESS) y pulse Reintentar |
| No deja cerrar sesión ni el programa | La caja está abierta | Haga el cuadre de caja |
| Entrada bloqueada | Se fallaron 3 conteos | El administrador revisa y desbloquea en Por recibir |
| "Sin mercancía por recibir" | El producto no tiene cantidad esperada | El administrador la define en Por recibir |
| Stock insuficiente al vender | No hay suficiente en el inventario | Registre la entrada o use Abrir paquete |
| No aparece una opción en el menú | El rol del usuario no la tiene | Entre con un usuario que tenga ese permiso |
| Olvidó la contraseña | — | Un administrador la cambia en Configuración > Ver usuarios |
| La pantalla quedó bloqueada | Pasaron los minutos sin uso | Escriba su contraseña o la de un administrador |
