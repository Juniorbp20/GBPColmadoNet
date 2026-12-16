# Cuadra POS
Sistema de punto de venta e inventario para colmados y pequeños negocios (código fuente: GBPColmadoNet).

Este sistema ha sido diseñado para centralizar la operación de ventas, inventario y gestión de créditos (fiaos) en negocios de venta al detalle. Utiliza una arquitectura desacoplada para garantizar que la lógica de negocio sea independiente de la interfaz de usuario.

![Panel principal: ventas del día, ganancia estimada, fiados pendientes, stock crítico y ventas de los últimos 7 días](docs/capturas/panel-principal.png)

> Las capturas usan datos de ejemplo de un colmado ficticio.

📖 **[Manual de usuario](docs/MANUAL.md)**: cómo usar cada pantalla paso a paso, con imágenes.

# Capturas

| Inicio de sesión | Venta rápida (con venta por peso) |
| --- | --- |
| ![Inicio de sesión](docs/capturas/login.png) | ![Venta rápida con botones de peso y venta por monto](docs/capturas/venta-rapida.png) |
| **Productos** | **Por pedir** |
| ![Lista de productos](docs/capturas/productos.png) | ![Productos en su stock mínimo, por proveedor](docs/capturas/por-pedir.png) |
| **Reportes** | **Importar inventario** |
| ![Reportes con resumen del período y productos más vendidos](docs/capturas/reportes.png) | ![Vista previa de una importación con filas nuevas, a actualizar y con errores](docs/capturas/importar.png) |


# Arquitectura del Software
La estructura del proyecto sigue un patrón de Arquitectura Multinivel (N-Tier), facilitando el mantenimiento y la escalabilidad del sistema:

# **Estructura de la Solución**
```Plaintext
GBPColmadoNet/
├── GBPColmadoNet.Android/        (App Android en Kotlin + Jetpack Compose)
├── GBPColmadoNet.Api/            (Servidor para apps: Android, web)
│   ├── Endpoints/                <-- Rutas: estado, login, productos, ventas, panel, reportes
│   └── Seguridad/                <-- Tokens de sesión (JWT) y roles
├── GBPColmadoNet.Core/           (Reglas del negocio, compartidas)
│   └── Services/                 <-- Ventas, inventario, kardex, fiados, reportes...
├── GBPColmadoNet.Data/           (Acceso a Datos / Entidades)
│   ├── Context/                  <-- Configuración de EF Core
│   ├── Migrations/              <-- Historial de Migraciones
│   └── Models/                   <-- Entidades del Dominio
├── GBPColmadoNet.UI/             (Capa de Presentación - WinForms)
│   ├── Services/                 <-- Respaldos, actualización de la base e inactividad
│   ├── Forms/                    (Módulos Administrativos)
│   │   ├── LoginForm/            <-- Autenticación de Usuarios
│   │   ├── Clientes/             
│   │   │   ├── Cliente/          <-- Gestión de Perfiles
│   │   │   └── CuentasPorCobrar/ <-- Control de créditos y fiaos
│   │   ├── Configuracion/        <-- Usuarios, Roles y Ajustes
│   │   ├── Historial/            <-- Ventas, clientes, proveedores, bitácora y movimientos de inventario
│   │   ├── Inventario/           
│   │   │   ├── FormsInventario/  <-- Productos, entradas/salidas y abrir paquete
│   │   │   ├── PorRecibir/       <-- Mercancía por recibir y lista de lo que hay que pedir
│   │   │   └── Devoluciones/     <-- Gestión de Mercancía Devuelta
│   │   ├── Proveedor/            <-- Registro de Suplidores
│   │   ├── Reportes/             <-- Reportes de ventas, ganancias e inventario
│   │   ├── Ventas/               <-- Facturación, Apertura y Cuadre de Caja
│   │   └── MainForm.cs           <-- Panel Principal Categorizado
│   └── Program.cs                <-- Inyección de Dependencias
└── GBPColmadoNet.Tests/          (Capa de Pruebas Unitarias)
    └── *.cs                     <-- Pruebas de Servicios
```

# Tecnologías y Herramientas
**Lenguaje:** C# (.NET 10.0)

**Interfaz:** Windows Forms para una experiencia de escritorio ágil.

**Persistencia:** Entity Framework Core con SQL Server Express.

**PDF:** QuestPDF para tickets y reportes de cierre.

**Excel:** ClosedXML para importar y exportar el inventario (no necesita Office instalado).

**Pruebas:** xUnit para pruebas unitarias de todos los servicios.

# Funcionalidades Clave
**Usuarios y roles:** inicio de sesión con tres roles. **Administrador** ve y configura todo; **Cajero** vende, cobra fiados y cuadra la caja; **Almacén** registra la mercancía que entra y sale.

**Productos y unidad de venta:** cada producto se vende de una sola forma: por **unidad**, por **paquete** (indicando cuántas unidades trae), por **libra** u **onza**. El precio y el stock están en esa unidad. Si un artículo se vende suelto y en paquete, son dos productos.

**Importar y exportar el inventario:** en Productos, el menú **Más ▾** carga productos desde Excel (.xlsx) o texto (.csv, .txt) y guarda el inventario en esos mismos formatos. Incluye una plantilla de Excel con instrucciones.
- Antes de importar se muestra una vista previa con cada fila: si se crea, se actualiza o tiene errores (y por qué). Las filas con errores no se importan.
- Las columnas pueden estar en cualquier orden y con nombres comunes (Código, Descripción, Precio, Existencia...). Son obligatorias Código, Nombre y Precio de venta.
- Las categorías y proveedores que no existan se crean solos. El stock de los productos nuevos entra como saldo inicial en el historial. Si el código ya existe, se actualizan sus datos, pero no su stock.
- Solo el administrador puede importar. La lista **Por pedir** también se puede exportar para enviarla al proveedor.

**Abrir paquete:** un paquete puede vincularse a su producto suelto (el paquete de 12 galletas con la galleta suelta). Al abrirlo se resta un paquete y se suman sus unidades al suelto. Venta rápida lo ofrece sola cuando no alcanzan las unidades sueltas.

**Stock mínimo y Por pedir:** cada producto tiene su stock mínimo (5 si no se indica). La pantalla **Por pedir** lista lo que está en el mínimo o por debajo, por proveedor, con una cantidad sugerida, y el administrador lo pasa a Por recibir. El panel principal avisa del stock crítico según el mínimo de cada producto.

**Mercancía por recibir y conteo a ciegas:** el administrador indica cuánto espera recibir de cada producto; almacén cuenta la mercancía sin ver ese número y la entrada solo se registra si coincide. Después de **3 conteos que no coinciden** la entrada se bloquea, queda en la bitácora y el administrador recibe un aviso en el panel principal para revisarla y desbloquearla.

**Historial de movimientos (kardex):** cada cambio de stock (venta, entrada, salida con motivo, devolución, ajuste, paquete abierto) queda registrado con el stock anterior y el resultante, el usuario y la fecha.

**Venta rápida:** despacho con lector de código de barras o búsqueda por nombre, carrito, ITBIS por producto, descuento, cambio y ticket. La factura se ve e imprime dentro del programa, en una ventana que se cierra al imprimir (también al reimprimir desde el historial); no abre el visor de PDF de Windows. Muestra el importe de la cantidad antes de agregarla. Atajos: F2 buscar, F12 cobrar, Supr quitar artículo.

**Venta por peso:** botones rápidos (¼, ½, ¾, 1, 1½ y 2 lb; 1 a 16 oz) y venta **por monto**: se escribe lo que quiere gastar el cliente ("50 pesos de queso") y se calcula el peso, con milésimas de libra.

**Reportes (administrador):** para cualquier período (hoy, esta semana, este mes, mes pasado o fechas libres), un resumen con lo vendido, la ganancia estimada y el margen, el número de ventas y el ticket promedio, las devoluciones y el fiado nuevo contra los abonos cobrados. Incluye seis tablas: ventas por día, productos más vendidos, ventas por categoría, ventas por cajero, inventario valorizado (a costo y a precio de venta) y productos con stock que no se vendieron. Todas se exportan a Excel, CSV o TXT. La ganancia es estimada porque usa el precio de compra actual de cada producto.

**Control de Caja:** apertura y cuadre de caja diaria con reporte de cierre.

**Control de créditos (fiaos):** saldos pendientes por cliente, límite de crédito y abonos. Un abono no puede ser mayor que la deuda ni aplicarse a una cuenta saldada; el sistema indica cuánto devolver.

**Respaldos:** desde Configuración se hace un respaldo de la base de datos con un clic, y se hace uno automático al cerrar la caja. Se guardan en `C:\GBPColmado\Respaldos` (se puede cambiar, por ejemplo a una memoria USB) y se conservan los 30 más recientes. Copie los respaldos fuera del equipo con regularidad.

**Proveedores:** registro de proveedores con su historial.

**Devoluciones:** devolución de artículos de una venta, con reembolso y retorno al stock.

**Historial y bitácora:** consulta de ventas (con reimpresión del ticket), clientes, proveedores y movimientos de inventario, y un registro de auditoría de las operaciones importantes.

**Configuración:** datos del negocio, ticket, impresora, usuarios, comprobantes fiscales y respaldos.

**Comprobantes fiscales (NCF):** en Configuración → Comprobantes fiscales se registran los rangos que autoriza la DGII (B02 consumo, B01 crédito fiscal) con su fecha de vencimiento. Al cobrar siempre se pregunta por el comprobante (B02 por defecto; B01 pide el RNC o la cédula y la razón social) y el sistema pone el próximo número, sin repetirlo aunque cobren dos cajas a la vez. La factura imprime el tipo, el NCF, "Válido hasta" y los datos del cliente. El panel avisa cuando quedan menos de 50 números o el rango vence en menos de 30 días. Sin rangos disponibles, la pregunta avisa que no hay números y la venta sale sin comprobante.

# Instalación
1. Instale **SQL Server Express** y el **SDK de .NET 10**.
2. Revise la cadena de conexión en `GBPColmadoNet.UI/App.config` (por defecto `Server=.\SQLEXPRESS;Database=GBPColmadoDB;Trusted_Connection=True`).
3. Ejecute la aplicación:

```powershell
dotnet run --project GBPColmadoNet.UI
```

Al abrir, la aplicación crea la base de datos si no existe y aplica los cambios que traiga cada versión nueva. Si la base ya tiene datos, antes guarda un respaldo en `C:\GBPColmado\Respaldos`. Si no puede conectarse a SQL Server, lo avisa y deja reintentar.

Si prefiere hacerlo a mano, sigue funcionando:

```powershell
dotnet ef database update --project GBPColmadoNet.Data --startup-project GBPColmadoNet.Data
```

El logo del negocio se guarda en `C:\GBPColmado\SystemLogo.png` y se copia junto a cada respaldo.

**Publicar una versión de Windows (Release automático):** el flujo `.github/workflows/release.yml` publica solo. Cada vez que llega a `master` un cambio del programa, del servidor, de `Core` o de `Data`, lee `<Version>` de `GBPColmadoNet.UI/GBPColmadoNet.UI.csproj`. Si esa versión todavía no tiene Release, compila el programa y el servidor, crea la etiqueta `vX.Y.Z` en ese mismo commit y publica `CuadraPOS-Windows-vX.Y.Z.zip`. Si ya está publicada, no hace nada. Para sacar una versión nueva basta con subir `<Version>` y fusionar el PR: no hace falta crear etiquetas. Una etiqueta `vX.Y.Z` subida a mano solo se publica si coincide con `<Version>` de ese commit; así una etiqueta creada desde una carpeta o rama vieja falla en vez de publicar código viejo.

# API para aplicaciones (Android, web)
`GBPColmadoNet.Api` es un servidor que deja usar el sistema desde otras aplicaciones, como una app de Android. Usa la misma base de datos y las mismas reglas que el programa de escritorio, y puede correr en una PC de la red local o en la nube. La app **no guarda datos**: si no llega al servidor, o el servidor no llega a la base de datos, no funciona.

**Encenderlo desde el programa (recomendado):** en **Configuración → Servidor para la app Android**:
- **Encender el servidor automáticamente al iniciar Windows:** al marcarlo, el servidor se enciende de una vez y desde entonces arranca solo, en segundo plano y sin ventana, cada vez que se inicia sesión en la PC. Al desmarcarlo deja de arrancar solo. No pide permisos de administrador.
- **Encender ahora:** lo enciende sin reiniciar la PC.
- **Permitir en el Firewall:** abre el puerto 5080 para redes privadas (Windows pide permiso de administrador). La red Wi-Fi de la PC debe estar como **Privada**.
- Muestra si está encendido y en qué dirección (por ejemplo `192.168.1.25:5080`).

El servidor viaja con el programa en la carpeta `Api` del instalador y usa la misma base de datos que el programa.

**Ponerlo en marcha a mano (desde el código fuente):**
1. En `GBPColmadoNet.Api/appsettings.json`, revise `ConnectionStrings:GBPColmado` (por defecto, la misma base del programa).
2. Ponga en `Jwt:Clave` una clave secreta de al menos 32 caracteres. Sin ella, las sesiones se cierran cada vez que se reinicia el servidor.
3. Arránquelo:

```powershell
dotnet run --project GBPColmadoNet.Api
```

Queda escuchando en el puerto 5080 de todas las tarjetas de red: desde un teléfono en la misma red se usa la IP de la PC, por ejemplo `http://192.168.1.10:5080`. Permita ese puerto en el Firewall de Windows. En la nube, publíquelo siempre con **HTTPS**.

**Rutas:**

| Ruta | Quién | Qué hace |
| --- | --- | --- |
| `GET /api/estado` | Cualquiera | Si el servidor y la base de datos responden (503 si no hay base), con el nombre de la PC y del negocio. La app lo consulta antes de dejar entrar y para encontrar el servidor en la red. |
| `POST /api/auth/login` | Cualquiera | Usuario y contraseña del programa → token de sesión (12 horas). Máximo 10 intentos por minuto. |
| `GET /api/productos?buscar=` | Todos | Productos activos por nombre o código, con precio final. |
| `GET /api/productos/codigo/{codigo}` | Todos | Un producto por código de barras. |
| `GET /api/productos/por-pedir` | Admin, Almacén | Lo que está en su stock mínimo o por debajo. |
| `GET /api/clientes?buscar=&todos=` | Todos | Clientes activos (con `todos=true`, también los inactivos). |
| `POST /api/clientes`, `PUT /api/clientes/{id}` | Todos | Registrar o editar un cliente (nombre, teléfono, activo). |
| `POST /api/ventas` | Admin, Cajero | Registra una venta con las reglas de Venta rápida. |
| `GET /api/ventas?fecha=`, `/api/ventas/{id}` | Admin, Cajero | Ventas de un día y su detalle. El cajero solo ve las suyas. |
| `GET /api/fiao?buscar=`, `/api/fiao/{clienteId}` | Admin, Cajero | Quién debe y sus cuentas pendientes con los últimos abonos. |
| `POST /api/fiao/abonos` | Admin, Cajero | Abono a una cuenta (no más que su balance). |
| `GET /api/caja`, `POST /api/caja/abrir`, `/api/caja/cerrar` | Admin, Cajero | Apertura y cuadre de caja con las cuentas del programa. |
| `GET /api/caja/cierres?dias=7` | Admin, Cajero | Cuadres cerrados recientes (el cajero, solo los suyos). |
| `GET /api/ncf/disponibles` | Admin, Cajero | Tipos de comprobante fiscal que se pueden poner al cobrar. La venta acepta `tipoNcf`, `rncCliente` y `razonSocial`. |
| `GET /api/ncf`, `POST /api/ncf`, `POST /api/ncf/{id}/activa` | Admin | Rangos de NCF: ver, registrar y activar o desactivar. |
| `GET /api/inventario/{id}`, `/api/inventario/por-recibir` | Admin, Almacén | Ficha del producto con sus movimientos; lo que se espera recibir. Almacén no ve cuánto se espera (cuenta a ciegas). |
| `GET /api/inventario/catalogos`, `POST /api/inventario/productos` | Admin, Almacén | Crear un producto con las reglas de Crear producto (stock en 0; categoría y proveedor nuevos se crean). |
| `POST /api/inventario/{id}/entrada`, `/salida`, `/abrir-paquete` | Admin, Almacén | Entrada contada (3 intentos), salida con motivo, abrir paquetes. |
| `POST /api/inventario/{id}/por-recibir`, `/desbloquear`, `PUT /precio` | Admin | Lo que se espera recibir, desbloquear el conteo, precio y mínimo. |
| `GET /api/devoluciones`, `/api/devoluciones/venta/{id}`, `POST /api/devoluciones` | Admin, Almacén | Devoluciones de una factura: al inventario, cambio o desechar; nunca más de lo vendido. |
| `GET /api/panel` | Admin | Lo mismo que el panel principal. |
| `GET /api/reportes/resumen`, `/por-dia`, `/por-hora`, `/productos` | Admin | Reportes de un período (`?desde=2026-12-01&hasta=2026-12-31`). |

Las demás rutas piden el token en la cabecera `Authorization: Bearer <token>`. En una venta, la app solo manda el producto y la cantidad. El precio y el ITBIS los pone el servidor, y la venta queda a nombre del usuario del token.

# App Android
`GBPColmadoNet.Android` es la app para el teléfono, en Kotlin con Jetpack Compose. Trabaja siempre contra la API: no guarda ventas ni productos en el teléfono, y si pierde el servidor se bloquea hasta que vuelva.

- **Servidor:** al abrir, la app busca sola la API en el Wi-Fi del teléfono (prueba cada dirección de la red en el puerto 5080) y muestra los servidores que encuentra con el nombre del negocio y de la PC; se toca uno para conectarse. También se puede escribir la dirección a mano (por ejemplo `192.168.1.10`; si no se pone puerto, usa el 5080) o la de un servidor en la nube. Si no aparece, revise que la API esté encendida y que el puerto 5080 esté permitido en el Firewall de Windows.
- **Inicio de sesión** con los usuarios del programa. Cada rol ve sus secciones en la barra de abajo, como en el menú del programa.
- **Venta rápida** (Admin, Cajero): buscar por nombre o código, escanear con la cámara, venta por peso (botones ¼ a 2 lb y por monto RD$), carrito, descuento, cobro en efectivo con cambio o a crédito a un cliente, con comprobante fiscal (B02 o B01 con RNC) si el negocio los usa. Pide la caja abierta para cobrar. La factura se puede compartir por WhatsApp u otra app.
- **Caja** (Admin, Cajero): abrir con el monto inicial y cuadrar al final, con faltante o sobrante. El cuadre se comparte por WhatsApp; el administrador ve los cuadres de todos los cajeros de la semana.
- **Fiao** (Admin, Cajero): quién debe y cuánto, sus cuentas y abonos, y un recordatorio por WhatsApp con el balance.
- **Ventas del día** (Admin, Cajero): facturas de cualquier día con su detalle.
- **Inventario** (Admin, Almacén): por pedir, por recibir y todo; ficha con stock y movimientos; entrada contada, salida, abrir paquete; crear productos (si se escanea un código que no existe, ofrece registrarlo). El administrador también define lo que se espera recibir, desbloquea conteos y cambia precio y mínimo.
- **Devoluciones** (Admin, Almacén): por número de factura, sin pasar de lo vendido.
- **Clientes** (todos): registrar, editar y desactivar.
- **Panel** (Admin): lo del día, stock crítico, avisos de comprobantes fiscales, reportes de hoy, 7 días o el mes con lo más vendido, y gráficas de ventas por día y por hora (al tocar una barra se ve su monto).
- **Aviso de stock** (Admin, Almacén): al entrar, si hay productos agotados o por pedir, la app lo dice y lleva a la lista; la pestaña Inventario muestra cuántos son.
- **Comprobantes fiscales** (Admin, en Más): rangos de NCF, cuántos quedan, registrar uno nuevo y desactivarlo.

**Instalar el APK:** descárguelo de la sección [Releases](https://github.com/Juniorbp20/GBPColmadoNet/releases) en el teléfono, ábralo y permita "instalar apps de origen desconocido". El teléfono debe estar en el mismo Wi-Fi que la PC de la API.

**Compilarla:** abra la carpeta `GBPColmadoNet.Android` en Android Studio y pulse Run con el teléfono conectado por USB (con la depuración USB activada). Desde la consola:

```powershell
cd GBPColmadoNet.Android
.\gradlew.bat assembleRelease
```

El APK queda en `app/build/outputs/apk/release/app-release.apk`. Está firmado con la clave de depuración de la PC que lo compila: sirve para instalarlo directo, pero para publicarlo en Play Store hay que firmarlo con una clave propia.

**Publicar una versión (Release automático):** el flujo `.github/workflows/android-release.yml` publica solo. Cada vez que llega a `master` un cambio de la app, lee `versionName`; si esa versión todavía no tiene Release, corre las pruebas, compila el APK firmado, crea la etiqueta `android-vX.Y.Z` y publica el Release. Si la versión ya está publicada, no hace nada. Para sacar una versión nueva:

1. Suba `versionCode` (+1) y `versionName` en `GBPColmadoNet.Android/app/build.gradle.kts`.
2. Escriba las notas en `GBPColmadoNet.Android/notas-version/X.Y.Z.md` (opcional; sin ellas GitHub las arma con los PR fusionados).
3. Fusione el PR. No hace falta crear etiquetas: en unos minutos aparece el Release y los teléfonos reciben el aviso de actualización.

También puede ejecutarse a mano desde Actions → "Android - Publicar Release" → Run workflow, o subiendo una etiqueta `android-vX.Y.Z` (debe coincidir con `versionName`).

**Actualización automática en los teléfonos:** desde la 1.1.1, la app revisa los Releases `android-v*` de este repositorio cada vez que se abre (como mucho cada 30 minutos). Si hay una versión más nueva con su APK, muestra las notas y, al tocar **Actualizar**, lo descarga y abre el instalador de Android (el usuario confirma; la primera vez Android pide permitir "instalar apps desconocidas"). Los Releases en borrador o marcados como preliminares no se ofrecen. Para que se instale encima, el APK debe ir firmado con la misma clave del colmado.

**Clave de firma del colmado (una sola vez):** para que cada versión se instale encima de la anterior, todas deben firmarse con la misma clave. Créela en la PC y guárdela en un lugar seguro: si se pierde, los teléfonos tendrán que desinstalar la app para instalar la siguiente versión.

```powershell
keytool -genkeypair -keystore colmado.jks -alias colmado -keyalg RSA -keysize 2048 -validity 10000
[Convert]::ToBase64String([IO.File]::ReadAllBytes("colmado.jks")) | Set-Clipboard
```

Luego, en GitHub: Settings → Secrets and variables → Actions → New repository secret, cree `ANDROID_KEYSTORE_BASE64` (lo copiado), `ANDROID_KEYSTORE_PASSWORD`, `ANDROID_KEY_ALIAS` (`colmado`) y `ANDROID_KEY_PASSWORD`. Sin esos secretos el flujo publica igual, pero firmado con una clave de prueba distinta cada vez. Nunca suba `colmado.jks` al repositorio.

# Pruebas
El proyecto `GBPColmadoNet.Tests` tiene 273 pruebas automáticas (xUnit, con una base de datos en memoria) que cubren los servicios: ventas, venta por peso, inventario y kardex, conteo a ciegas, paquetes, stock mínimo, importación y exportación, fiados y abonos, respaldos, panel principal, reportes y la API (inicio de sesión, permisos por rol y ventas). Para correrlas:

```powershell
dotnet test
```

La app Android tiene sus propias pruebas: las secciones de cada rol, las cuentas del carrito, la venta por peso, la búsqueda del servidor en la red, el permiso de red local de Android 17, la actualización desde GitHub y que la app abra sin cerrarse en Android 8, 11, 14 y 16 (con Robolectric, sin teléfono). Se corren con `.\gradlew.bat testDebugUnitTest` dentro de `GBPColmadoNet.Android`.


