# ESPECIFICACIÓN DE CASOS DE USO DEL SISTEMA
## Proyecto: Wompi Shop v2 - E-commerce con Facturación Electrónica

---

## 1. IDENTIFICACIÓN DE ACTORES

| Actor | Tipo | Descripción |
|:---|:---|:---|
| **Cliente Registrado** | Primario | Usuario con cuenta creada que puede ver su historial de compras y facturas. |
| **Cliente Invitado** | Primario | Usuario sin cuenta que realiza una compra rápida proporcionando datos mínimos. |
| **Administrador** | Primario | Personal autorizado que gestiona productos, ventas y clientes desde el panel privado. |
| **SuperAdmin** | Primario | Administrador con privilegios totales: gestión de usuarios, auditoría y configuración. |
| **Pasarela Wompi** | Secundario (Sistema) | Servicio externo que procesa las transacciones financieras con tarjeta. |
| **Servicio de Email** | Secundario (Sistema) | Servicio que envía el comprobante fiscal al correo del cliente tras el pago exitoso. |

---

## 2. DIAGRAMA GENERAL DE CASOS DE USO

```mermaid
flowchart TB
    subgraph ACTORES_IZQUIERDA[" "]
        direction TB
        CI["👤 Cliente Invitado"]
        CR["🔑 Cliente Registrado"]
    end

    subgraph SISTEMA["🏪 Sistema Wompi Shop"]
        direction TB
        UC1["UC-01: Navegar Catálogo de Productos"]
        UC2["UC-02: Gestionar Carrito de Compras"]
        UC3["UC-03: Identificarse en Checkout"]
        UC4["UC-04: Seleccionar Tipo de Documento Fiscal"]
        UC5["UC-05: Procesar Pago con Wompi"]
        UC6["UC-06: Generar DTE Simulado"]
        UC7["UC-07: Enviar Factura por Email"]
        UC8["UC-08: Consultar Historial de Compras"]
        UC9["UC-09: Iniciar Sesión en Panel Admin"]
        UC10["UC-10: Gestionar Productos"]
        UC11["UC-11: Gestionar Categorías"]
        UC12["UC-12: Consultar Ventas"]
        UC13["UC-13: Consultar Clientes"]
        UC14["UC-14: Gestionar Usuarios del Sistema"]
        UC15["UC-15: Consultar Auditoría del Sistema"]
    end

    subgraph ACTORES_DERECHA[" "]
        direction TB
        AD["🔧 Administrador"]
        SA["🛡️ SuperAdmin"]
        WP["💳 Pasarela Wompi"]
        EM["📧 Servicio Email"]
    end

    CI --> UC1
    CI --> UC2
    CI --> UC3
    CR --> UC1
    CR --> UC2
    CR --> UC3
    CR --> UC8

    UC3 --> UC4
    UC4 --> UC5
    UC5 --> WP
    UC5 --> UC6
    UC6 --> UC7
    UC7 --> EM

    AD --> UC9
    AD --> UC10
    AD --> UC11
    AD --> UC12
    AD --> UC13

    SA --> UC9
    SA --> UC10
    SA --> UC11
    SA --> UC12
    SA --> UC13
    SA --> UC14
    SA --> UC15

    style SISTEMA fill:#1a1a2e,stroke:#e94560,color:#fff
```

---

## 3. NARRATIVAS DETALLADAS DE CADA CASO DE USO

---

### UC-01: Navegar Catálogo de Productos

| Campo | Detalle |
|:---|:---|
| **Actores** | Cliente Invitado, Cliente Registrado |
| **Descripción** | El cliente explora los productos disponibles en la tienda sin necesidad de autenticación previa. |
| **Precondición** | El sistema debe tener al menos un producto activo con stock mayor a cero. |
| **Postcondición** | El cliente visualiza los productos y puede seleccionar uno para ver su detalle. |

**Flujo Básico:**
1. El cliente accede a la página principal del sitio web.
2. El sistema muestra los productos destacados organizados por categorías.
3. El cliente selecciona una categoría para filtrar los resultados.
4. El sistema actualiza la vista mostrando solo los productos de esa categoría.
5. El cliente hace clic en un producto para ver su ficha completa (nombre, descripción, precio, imagen, stock disponible).

**Flujo Alterno (FA-01): Sin productos disponibles.**
- Si no existen productos con stock, el sistema muestra el mensaje: "No hay productos disponibles en este momento."

---

### UC-02: Gestionar Carrito de Compras

| Campo | Detalle |
|:---|:---|
| **Actores** | Cliente Invitado, Cliente Registrado |
| **Descripción** | El cliente agrega, modifica o elimina productos en su carrito antes de proceder al pago. |
| **Precondición** | El cliente debe estar visualizando un producto con stock disponible. |
| **Postcondición** | El carrito contiene los artículos seleccionados con cantidades y totales calculados. |

**Flujo Básico:**
1. El cliente hace clic en "Agregar al Carrito" desde la ficha o tarjeta del producto.
2. El sistema valida que el producto tenga stock suficiente.
3. El sistema añade el producto al carrito y actualiza el contador visual (ícono 🛒).
4. El cliente accede al carrito y visualiza: nombre del producto, cantidad, precio unitario, subtotal por línea y total general.
5. El cliente puede modificar la cantidad de un artículo o eliminarlo.
6. El sistema recalcula los totales automáticamente en tiempo real.
7. El cliente hace clic en "Proceder al Pago".

**Flujo Alterno (FA-02): Stock insuficiente.**
- Si la cantidad solicitada supera el stock disponible, el sistema muestra: "Solo quedan X unidades de este producto."

**Flujo Alterno (FA-03): Carrito vacío.**
- Si el cliente intenta proceder al pago con el carrito vacío, el sistema muestra: "Tu carrito está vacío. Agrega productos para continuar."

---

### UC-03: Identificarse en el Checkout

| Campo | Detalle |
|:---|:---|
| **Actores** | Cliente Invitado, Cliente Registrado |
| **Descripción** | El sistema presenta tres opciones de identificación antes de completar la compra. |
| **Precondición** | El carrito debe contener al menos un producto. |
| **Postcondición** | El cliente queda identificado en el sistema y procede a seleccionar el tipo de documento fiscal. |

**Flujo Básico:**
1. El sistema presenta tres opciones al cliente:
   - **Opción A: Iniciar Sesión** → El cliente ingresa email y contraseña.
   - **Opción B: Registrarse** → El cliente ingresa nombre, email, contraseña y teléfono.
   - **Opción C: Continuar como Invitado** → El cliente ingresa solo nombre y email.
2. El sistema valida los datos ingresados.
3. El sistema identifica o crea al cliente en la base de datos.
4. El sistema dirige al cliente a la selección del tipo de documento fiscal.

**Flujo Alterno (FA-04): Credenciales incorrectas (Opción A).**
- Si el email o contraseña no coinciden, el sistema muestra: "Credenciales incorrectas. Verifique sus datos."

**Flujo Alterno (FA-05): Email ya registrado (Opción B).**
- Si el email ya existe como cuenta registrada, el sistema muestra: "Este correo ya tiene una cuenta. ¿Desea iniciar sesión?"

**Flujo Alterno (FA-06): Email de invitado existente (Opción C).**
- Si el email ya existe en la tabla de clientes, el sistema vincula la compra al cliente existente sin crear un duplicado.

---

### UC-04: Seleccionar Tipo de Documento Fiscal

| Campo | Detalle |
|:---|:---|
| **Actores** | Cliente Invitado, Cliente Registrado |
| **Descripción** | El cliente elige entre recibir una Factura (consumidor final) o un Crédito Fiscal (CCF) para su empresa. |
| **Precondición** | El cliente debe haberse identificado exitosamente en el paso anterior (UC-03). |
| **Postcondición** | Los datos fiscales quedan registrados y el sistema calcula el total con o sin IVA desglosado. |

**Flujo Básico:**
1. El sistema presenta dos opciones:
   - **Factura (Consumidor Final)**
   - **Crédito Fiscal (CCF)**
2. El cliente selecciona una opción.
3. El sistema muestra el formulario correspondiente.

**Si elige Factura:**
- Campos requeridos: Nombre completo, Dirección, Teléfono, Email.
- Campo opcional: DUI.
- El IVA se presenta incluido en el precio.

**Si elige Crédito Fiscal (CCF):**
- Campos obligatorios: Razón Social, NIT, NRC, Giro/Actividad Económica, Dirección, Teléfono, Email.
- El sistema calcula y desglosa el IVA (13%) de forma separada.

4. El cliente completa los datos y hace clic en "Continuar".
5. El sistema muestra el resumen del pedido con los datos fiscales y el total a pagar.

**Flujo Alterno (FA-07): Datos fiscales incompletos.**
- Si faltan campos obligatorios (especialmente NIT/NRC en CCF), el sistema resalta los campos faltantes y muestra: "Complete todos los campos obligatorios para continuar."

---

### UC-05: Procesar Pago con Wompi

| Campo | Detalle |
|:---|:---|
| **Actores** | Cliente, Pasarela Wompi |
| **Descripción** | El sistema genera un enlace de pago y redirige al cliente a la pasarela de Wompi para completar la transacción. |
| **Precondición** | Los datos del pedido y datos fiscales deben estar completos. La venta debe existir en estado "Pendiente". |
| **Postcondición** | La venta queda marcada como "Pagada" o "Rechazada" según la respuesta de Wompi. |

**Flujo Básico:**
1. El cliente hace clic en "Pagar con Wompi" desde el resumen del pedido.
2. El sistema registra la venta en Supabase con estado "Pendiente".
3. El sistema se autentica con la API de Wompi mediante OAuth2 (Client Credentials).
4. El sistema genera un enlace de pago enviando: monto total, identificador del comercio y URL de retorno.
5. Wompi responde con la URL del enlace de pago.
6. El sistema redirige al cliente a la interfaz segura de Wompi.
7. El cliente ingresa los datos de su tarjeta y autoriza el pago.
8. Wompi procesa la transacción y redirige al cliente de vuelta al sistema con los parámetros `esAprobada` e `idTransaccion`.
9. El sistema actualiza la venta en Supabase con el estado correspondiente.

**Flujo Alterno (FA-08): Pago rechazado.**
- Si `esAprobada = false`, el sistema muestra: "Tu pago no fue procesado. Puedes intentarlo nuevamente."
- La venta permanece en estado "Pendiente" y no se modifica el stock.
- Se ofrece un botón para reintentar el pago.

**Flujo Alterno (FA-09): Error de comunicación con Wompi.**
- Si la API de Wompi no responde, el sistema muestra: "Servicio de pagos temporalmente no disponible. Intente más tarde."
- Se registra el error en la tabla de auditoría.

---

### UC-06: Generar DTE Simulado (Factura Electrónica)

| Campo | Detalle |
|:---|:---|
| **Actores** | Sistema (Proceso Automático) |
| **Descripción** | Tras un pago exitoso, el sistema genera automáticamente el Documento Tributario Electrónico en formato JSON. |
| **Precondición** | La venta debe estar marcada como "Pagada" y los datos fiscales deben estar completos. |
| **Postcondición** | El DTE queda almacenado en la base de datos vinculado a la venta. |

**Flujo Básico:**
1. El sistema detecta que la venta fue aprobada por Wompi.
2. El sistema descuenta el stock de los productos vendidos.
3. El sistema construye el objeto JSON del DTE con los siguientes campos:
   - `codigoGeneracion`: UUID único generado por el sistema.
   - `numeroControl`: Correlativo con formato `DTE-01-XXXXXXXX-XXXXXXXXXXXX`.
   - `tipoDocumento`: "01" (Factura) o "03" (Crédito Fiscal).
   - `fechaEmision`: Fecha y hora actual.
   - `emisor`: Datos de la empresa (Wompi Shop).
   - `receptor`: Datos del cliente o empresa compradora.
   - `cuerpoDocumento`: Detalle de los productos (cantidad, precio, subtotal).
   - `resumen`: Totales, IVA y monto total a pagar.
4. El sistema aplica un hash SHA-256 al JSON para simular la firma digital.
5. El sistema genera un `selloRecepcion` aleatorio de 40 caracteres (simulando la respuesta de Hacienda).
6. El sistema almacena el DTE completo en la tabla `FacturaElectronica`.

---

### UC-07: Enviar Factura por Email

| Campo | Detalle |
|:---|:---|
| **Actores** | Sistema, Servicio de Email |
| **Descripción** | El sistema envía automáticamente la factura electrónica al correo del cliente tras el pago exitoso. |
| **Precondición** | El DTE debe haberse generado exitosamente (UC-06). |
| **Postcondición** | El cliente recibe en su bandeja de entrada un correo con la representación de su factura. |

**Flujo Básico:**
1. El sistema toma el email del cliente registrado en la venta.
2. El sistema genera una representación gráfica (HTML) de la factura.
3. El sistema envía el correo con el asunto: "Tu Factura Electrónica - Pedido #[VentaId]".
4. El correo incluye: resumen de la compra, datos fiscales y un enlace para ver la factura en línea.

**Flujo Alterno (FA-10): Fallo en envío de email.**
- Si el servicio de correo falla, la venta NO se ve afectada (el DTE ya fue guardado).
- El cliente podrá descargar su factura desde la pantalla de confirmación.

---

### UC-08: Consultar Historial de Compras

| Campo | Detalle |
|:---|:---|
| **Actores** | Cliente Registrado |
| **Descripción** | El cliente con cuenta puede ver todas sus compras anteriores y descargar sus facturas. |
| **Precondición** | El cliente debe haber iniciado sesión en el sistema. |
| **Postcondición** | Se muestra la lista de compras con opción de ver detalle y descargar DTE. |

**Flujo Básico:**
1. El cliente inicia sesión en la tienda.
2. Accede a la sección "Mis Compras" desde su perfil.
3. El sistema muestra una lista con: fecha de compra, número de pedido, total y estado.
4. El cliente puede hacer clic en un pedido para ver el detalle y descargar la factura.

---

### UC-09: Iniciar Sesión en Panel Administrativo

| Campo | Detalle |
|:---|:---|
| **Actores** | Administrador, SuperAdmin |
| **Descripción** | El personal autorizado accede al panel de administración mediante credenciales seguras. |
| **Precondición** | El usuario debe existir en la tabla `Usuario` con un rol de Admin o SuperAdmin. |
| **Postcondición** | Se establece una sesión autenticada y se redirige al dashboard correspondiente. |

**Flujo Básico:**
1. El usuario accede a la URL `/Admin/Login`.
2. El sistema muestra un formulario con campos: Nombre de Usuario y Contraseña.
3. El usuario ingresa sus credenciales.
4. El sistema busca el usuario en la tabla `Usuario` y compara el hash de la contraseña.
5. El sistema verifica que el rol asignado sea Admin (RolId=2) o SuperAdmin (RolId=3).
6. El sistema crea una sesión de autenticación y registra el acceso en la tabla `AuditoriaAcceso`.
7. El sistema redirige al Dashboard (`/Admin`).

**Flujo Alterno (FA-11): Rol de Cliente intenta acceder.**
- Si las credenciales son correctas pero el rol es Cliente (RolId=1), el sistema muestra: "Acceso denegado. No cuenta con los permisos necesarios."

**Flujo Alterno (FA-12): Credenciales incorrectas.**
- El sistema muestra: "Usuario o contraseña incorrectos."

**Flujo Alterno (FA-13): Cuenta desactivada.**
- Si el campo `Activo = 0`, el sistema muestra: "Su cuenta ha sido desactivada. Contacte al administrador."

---

### UC-10: Gestionar Productos (CRUD)

| Campo | Detalle |
|:---|:---|
| **Actores** | Administrador, SuperAdmin |
| **Descripción** | El administrador crea, edita, consulta y elimina productos del catálogo. |
| **Precondición** | El usuario debe tener sesión activa con rol Admin o SuperAdmin. |
| **Postcondición** | Los cambios se reflejan inmediatamente en el catálogo público de la tienda. |

**Flujo Básico (Crear Producto):**
1. El administrador accede al módulo "Productos" desde el panel.
2. Hace clic en "Nuevo Producto".
3. Completa los campos: Nombre, Descripción, Precio, Stock, Categoría e Imagen.
4. Hace clic en "Guardar".
5. El sistema valida los datos y registra el producto en Supabase.
6. El producto aparece inmediatamente en el catálogo de la tienda.

---

### UC-11: Gestionar Categorías

| Campo | Detalle |
|:---|:---|
| **Actores** | Administrador, SuperAdmin |
| **Descripción** | El administrador organiza el catálogo mediante la creación y edición de categorías de productos. |
| **Precondición** | Sesión activa con rol Admin o SuperAdmin. |
| **Postcondición** | Las categorías se actualizan y los productos pueden reasignarse. |

**Flujo Básico:**
1. El administrador accede al módulo "Categorías".
2. Crea una nueva categoría ingresando: Nombre y Descripción.
3. El sistema la registra y queda disponible para asignar productos.

---

### UC-12: Consultar Ventas

| Campo | Detalle |
|:---|:---|
| **Actores** | Administrador, SuperAdmin |
| **Descripción** | El administrador visualiza el historial completo de ventas con filtros y detalles de cada transacción. |
| **Precondición** | Sesión activa con rol Admin o SuperAdmin. |
| **Postcondición** | Se muestra la información solicitada sin modificar los registros. |

**Flujo Básico:**
1. El administrador accede al módulo "Ventas".
2. El sistema muestra una tabla con: Número de Venta, Cliente, Fecha, Total, Estado y Tipo de Documento.
3. El administrador puede filtrar por: rango de fechas, estado (Pendiente/Pagada/Cancelada) o cliente.
4. Al hacer clic en una venta, se muestra el detalle completo con los productos, los datos fiscales y el DTE generado.

---

### UC-13: Consultar Clientes

| Campo | Detalle |
|:---|:---|
| **Actores** | Administrador, SuperAdmin |
| **Descripción** | El administrador consulta la base de datos de clientes y su historial de compras. |
| **Precondición** | Sesión activa con rol Admin o SuperAdmin. |
| **Postcondición** | Se muestra la lista de clientes con sus datos y compras asociadas. |

**Flujo Básico:**
1. El administrador accede al módulo "Clientes".
2. El sistema muestra la lista de clientes con: Nombre, Email, Teléfono y Fecha de Registro.
3. Al hacer clic en un cliente, se muestra su historial de compras y facturas emitidas.

---

### UC-14: Gestionar Usuarios del Sistema

| Campo | Detalle |
|:---|:---|
| **Actores** | SuperAdmin (Exclusivo) |
| **Descripción** | El SuperAdmin crea, edita, activa o desactiva cuentas de usuario con roles específicos. |
| **Precondición** | Sesión activa con rol SuperAdmin (RolId=3). |
| **Postcondición** | El usuario creado o modificado puede (o no) acceder al sistema según su nuevo estado. |

**Flujo Básico:**
1. El SuperAdmin accede al módulo "Usuarios".
2. Ve la lista de usuarios con: Nombre, Email, Rol y Estado (Activo/Inactivo).
3. Puede crear un nuevo usuario ingresando: Nombre, Email, Contraseña y Rol asignado.
4. Puede desactivar una cuenta existente (sin eliminarla, para mantener la trazabilidad).

---

### UC-15: Consultar Auditoría del Sistema

| Campo | Detalle |
|:---|:---|
| **Actores** | SuperAdmin (Exclusivo) |
| **Descripción** | El SuperAdmin revisa el registro de actividades críticas realizadas en el sistema. |
| **Precondición** | Sesión activa con rol SuperAdmin (RolId=3). |
| **Postcondición** | Se muestra el log de eventos sin posibilidad de modificarlos. |

**Flujo Básico:**
1. El SuperAdmin accede al módulo "Auditoría".
2. El sistema muestra una tabla con: Fecha/Hora, Usuario, Acción Realizada, Detalle y Dirección IP.
3. El SuperAdmin puede filtrar por: rango de fechas, usuario o tipo de acción.

---

## 4. MATRIZ DE TRAZABILIDAD: CASOS DE USO vs REQUERIMIENTOS

| Caso de Uso | RF Vinculado | Prioridad MoSCoW |
|:---|:---|:---|
| UC-01: Navegar Catálogo | RF-01 | MUST |
| UC-02: Gestionar Carrito | RF-03, RF-04 | MUST |
| UC-03: Identificarse en Checkout | RF-02 | MUST |
| UC-04: Seleccionar Documento Fiscal | RF-07 | SHOULD |
| UC-05: Procesar Pago Wompi | RF-05, RF-06 | MUST |
| UC-06: Generar DTE | RF-07, RF-08 | SHOULD |
| UC-07: Enviar Factura por Email | RF-09 | COULD |
| UC-08: Historial de Compras | RF-02 | COULD |
| UC-09: Login Admin | RNF-01 | MUST |
| UC-10: Gestionar Productos | RF-01 | MUST |
| UC-11: Gestionar Categorías | RF-01 | SHOULD |
| UC-12: Consultar Ventas | RF-06 | MUST |
| UC-13: Consultar Clientes | RF-02 | SHOULD |
| UC-14: Gestionar Usuarios | RNF-01 | SHOULD |
| UC-15: Auditoría | RNF-01 | COULD |

---

## 5. RELACIONES ENTRE CASOS DE USO

| Tipo de Relación | Origen | Destino | Descripción |
|:---|:---|:---|:---|
| **«include»** | UC-05 (Pago) | UC-06 (DTE) | Todo pago exitoso dispara la generación del DTE. |
| **«include»** | UC-06 (DTE) | UC-07 (Email) | Todo DTE generado dispara el envío por email. |
| **«extend»** | UC-03 (Checkout) | UC-08 (Historial) | Si el cliente se registra, puede acceder a su historial. |
| **«include»** | UC-09 (Login Admin) | UC-15 (Auditoría) | Todo login se registra en la tabla de auditoría. |
