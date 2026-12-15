# GBPColmadoNet
Sistema de Gestión Integral para Colmados y Pequeños Negocios.

Este sistema ha sido diseñado para centralizar la operación de ventas, inventario y gestión de créditos (fíaos) en negocios de venta al detalle. Utiliza una arquitectura desacoplada para garantizar que la lógica de negocio sea independiente de la interfaz de usuario.

<img width="1023" height="674" alt="WhatsApp Image 2026-05-19 at 9 56 47 AM" src="https://github.com/user-attachments/assets/f5cbfb91-65cd-4d1a-bf52-86ad5c39238c" />


# Arquitectura del Software
La estructura del proyecto sigue un patrón de Arquitectura Multinivel (N-Tier), facilitando el mantenimiento y la escalabilidad del sistema:

# **Estructura de la Solución**
```Plaintext
GBPColmadoNet/
├── GBPColmadoNet.Data/           (Acceso a Datos / Entidades)
│   ├── Context/                  <-- Configuración de EF Core
│   ├── Migrations/              <-- Historial de Migraciones
│   └── Models/                   <-- Entidades del Dominio
├── GBPColmadoNet.UI/             (Capa de Presentación - WinForms)
│   ├── Services/                 <-- Lógica de Reglas de Negocio
│   ├── Forms/                    (Módulos Administrativos)
│   │   ├── LoginForm/            <-- Autenticación de Usuarios
│   │   ├── Clientes/             
│   │   │   ├── Cliente/          <-- Gestión de Perfiles
│   │   │   └── CuentasPorCobrar/ <-- Control de Créditos y Fíaos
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

**Reportes:** QuestPDF para tickets y reportes de cierre.

**Excel:** ClosedXML para importar y exportar el inventario (no necesita Office instalado).

**Pruebas:** xUnit para pruebas unitarias de todos los servicios.

# Funcionalidades Clave
**Usuarios y roles:** inicio de sesión con tres roles. **Administrador** ve y configura todo; **Cajero** vende, cobra fiados y cuadra la caja; **Almacén** registra la mercancía que entra y sale.

**Productos y unidad de venta:** cada producto se vende de una sola forma: por **unidad**, por **paquete** (indicando cuántas unidades trae), por **libra** u **onza**. El precio y el stock están en esa unidad. Si un artículo se vende suelto y en paquete, son dos productos.

**Importar y exportar el inventario:** en Productos, el botón **Importar / Exportar** carga productos desde Excel (.xlsx) o texto (.csv, .txt) y guarda el inventario en esos mismos formatos. Incluye una plantilla de Excel con instrucciones.
- Antes de importar se muestra una vista previa con cada fila: si se crea, se actualiza o tiene errores (y por qué). Las filas con errores no se importan.
- Las columnas pueden estar en cualquier orden y con nombres comunes (Código, Descripción, Precio, Existencia...). Son obligatorias Código, Nombre y Precio de venta.
- Las categorías y proveedores que no existan se crean solos. El stock de los productos nuevos entra como saldo inicial en el historial. Si el código ya existe, se actualizan sus datos, pero no su stock.
- Solo el administrador puede importar. La lista **Por pedir** también se puede exportar para enviarla al proveedor.

**Abrir paquete:** un paquete puede vincularse a su producto suelto (el paquete de 12 galletas con la galleta suelta). Al abrirlo se resta un paquete y se suman sus unidades al suelto. Venta rápida lo ofrece sola cuando no alcanzan las unidades sueltas.

**Stock mínimo y Por pedir:** cada producto tiene su stock mínimo (5 si no se indica). La pantalla **Por pedir** lista lo que está en el mínimo o por debajo, por proveedor, con una cantidad sugerida, y el administrador lo pasa a Por recibir. El panel principal avisa del stock crítico según el mínimo de cada producto.

**Mercancía por recibir y conteo a ciegas:** el administrador indica cuánto espera recibir de cada producto; almacén cuenta la mercancía sin ver ese número y la entrada solo se registra si coincide. Después de **3 conteos que no coinciden** la entrada se bloquea, queda en la bitácora y el administrador recibe un aviso en el panel principal para revisarla y desbloquearla.

**Historial de movimientos (kardex):** cada cambio de stock (venta, entrada, salida con motivo, devolución, ajuste, paquete abierto) queda registrado con el stock anterior y el resultante, el usuario y la fecha.

**Módulo de Ventas:** interfaz para el despacho rápido con carrito de compras e ITBIS. Muestra el importe de la cantidad antes de agregarla.

**Venta por peso:** botones rápidos (¼, ½, ¾, 1, 1½ y 2 lb; 1 a 16 oz) y venta **por monto**: se escribe lo que quiere gastar el cliente ("50 pesos de queso") y se calcula el peso, con milésimas de libra.

**Reportes (administrador):** para cualquier período (hoy, esta semana, este mes, mes pasado o fechas libres), un resumen con lo vendido, la ganancia estimada y el margen, el número de ventas y el ticket promedio, las devoluciones y el fiado nuevo contra los abonos cobrados. Incluye seis tablas: ventas por día, productos más vendidos, ventas por categoría, ventas por cajero, inventario valorizado (a costo y a precio de venta) y productos con stock que no se vendieron. Todas se exportan a Excel o CSV. La ganancia es estimada porque usa el precio de compra actual de cada producto.

**Control de Caja:** apertura y cuadre de caja diaria con reporte de cierre.

**Control de Créditos (Fiaos):** saldos pendientes por cliente, límite de crédito y abonos. Un abono no puede ser mayor que la deuda ni aplicarse a una cuenta saldada; el sistema indica cuánto devolver.

**Respaldos:** desde Configuración se hace un respaldo de la base de datos con un clic, y se hace uno automático al cerrar la caja. Se guardan en `C:\GBPColmado\Respaldos` (se puede cambiar, por ejemplo a una memoria USB) y se conservan los 30 más recientes. Copie los respaldos fuera del equipo con regularidad.

**Gestión de Proveedores:** registro y seguimiento de proveedores con historial de compras.

**Devoluciones:** control de mercancía devuelta por clientes o proveedores.

**Bitácora:** registro de auditoría de las operaciones del sistema.

**Configuración:** datos del negocio, ticket, impresora, usuarios y respaldos.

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

Para correr las pruebas: `dotnet test`.

# Resultados de los test

<img width="532" height="564" alt="image" src="https://github.com/user-attachments/assets/08f84df4-d193-4761-beb4-8f4b15687eec" />


