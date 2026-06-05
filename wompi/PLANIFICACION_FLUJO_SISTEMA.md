# Flujo Completo del Sistema - Wompi Shop v2 (Actualizado)

---

## 1. FLUJO DEL CLIENTE: PASO A PASO

### Fase 1: Navegación Libre (Sin Login)
El cliente entra a la tienda y puede navegar, ver productos y agregar al carrito sin ninguna restricción.

```mermaid
flowchart TD
    A["🌐 Cliente entra a la tienda"] --> B["Navega por categorías"]
    B --> C["Ve un producto que le gusta"]
    C --> D["Hace clic en 'Agregar al Carrito' 🛒"]
    D --> E{"¿Quiere seguir comprando?"}
    E -->|Sí| B
    E -->|No, va al carrito| F["Revisa su carrito"]
    F --> G["Hace clic en 'Proceder al Pago'"]
    G --> H["⬇️ FASE 2: Identificación"]

    style A fill:#0d7377,color:#fff
    style G fill:#e94560,color:#fff
```

---

### Fase 2: Las 3 Opciones de Identificación
Cuando el cliente hace clic en **"Proceder al Pago"**, el sistema le muestra una pantalla con 3 opciones:

```mermaid
flowchart TD
    A["Cliente hace clic en 'Proceder al Pago'"] --> B{"¿Cómo desea continuar?"}
    
    B -->|Opción 1| C["🔑 INICIAR SESIÓN"]
    B -->|Opción 2| D["📝 REGISTRARSE"]
    B -->|Opción 3| E["👤 CONTINUAR COMO INVITADO"]

    C --> C1["Ingresa Email y Contraseña"]
    C1 --> C2["Se cargan sus datos automáticamente"]
    C2 --> F["⬇️ FASE 3"]

    D --> D1["Ingresa: Nombre, Email, Contraseña, Teléfono"]
    D1 --> D2["Se crea su cuenta en el sistema"]
    D2 --> F

    E --> E1["Ingresa solo: Nombre y Email"]
    E1 --> E2["No se crea cuenta, solo se registra como cliente"]
    E2 --> F

    F["Selección de tipo de factura"]

    style C fill:#0f3460,color:#fff
    style D fill:#533483,color:#fff
    style E fill:#0d7377,color:#fff
```

#### ¿Qué pasa con cada opción?

| Opción | Datos que pide | ¿Se crea cuenta? | Ventaja para el cliente |
|:---|:---|:---|:---|
| **Iniciar Sesión** | Email + Contraseña | No, ya existe | Sus datos se llenan solos, ve historial de compras |
| **Registrarse** | Nombre, Email, Contraseña, Teléfono | Sí | Podrá ver sus compras futuras y sus facturas |
| **Invitado** | Solo Nombre y Email | No (solo registro en tabla Cliente) | Compra rápida sin compromiso |

---

### Fase 3: Selección del Tipo de Documento Fiscal
Después de identificarse, el cliente elige qué tipo de factura necesita:

```mermaid
flowchart TD
    A["Cliente ya se identificó"] --> B{"¿Qué tipo de documento necesita?"}

    B -->|Para consumidor final| C["📄 FACTURA"]
    B -->|Para empresa| D["📋 CRÉDITO FISCAL (CCF)"]

    C --> C1["Campos requeridos:"]
    C1 --> C2["• Nombre completo
    • DUI (opcional)
    • Dirección
    • Teléfono
    • Email"]

    D --> D1["Campos requeridos:"]
    D1 --> D2["• Razón Social (nombre empresa)
    • NRC (Número de Registro)
    • NIT
    • Giro o Actividad Económica
    • Dirección de la empresa
    • Teléfono
    • Email"]

    C2 --> E["⬇️ FASE 4: Resumen y Pago"]
    D2 --> E

    style C fill:#e94560,color:#fff
    style D fill:#0f3460,color:#fff
```

#### Diferencia entre Factura y CCF:

| Campo | Factura (Consumidor Final) | CCF (Crédito Fiscal) |
|:---|:---:|:---:|
| Nombre / Razón Social | ✅ | ✅ |
| Email | ✅ | ✅ |
| Teléfono | ✅ | ✅ |
| Dirección | ✅ | ✅ |
| DUI | Opcional | ❌ |
| NIT | ❌ | ✅ **Obligatorio** |
| NRC | ❌ | ✅ **Obligatorio** |
| Giro / Actividad Económica | ❌ | ✅ **Obligatorio** |
| IVA desglosado en factura | No (IVA incluido) | Sí (IVA separado: 13%) |

---

### Fase 4: Resumen del Pedido y Pago
El sistema muestra un resumen completo antes de pagar:

```
╔══════════════════════════════════════════════╗
║           RESUMEN DE TU PEDIDO               ║
╠══════════════════════════════════════════════╣
║  Producto              Cant.   Subtotal      ║
║  ─────────────────────────────────────────   ║
║  Laptop Dell 15"         1     $750.00       ║
║  Mouse Logitech          2      $50.00       ║
║  ─────────────────────────────────────────   ║
║                                              ║
║  Tipo: Crédito Fiscal (CCF)                  ║
║  Razón Social: Tobars S.A. de C.V.           ║
║  NRC: 123456-7                               ║
║  NIT: 0614-123456-001-2                      ║
║                                              ║
║  Subtotal:                          $800.00  ║
║  IVA (13%):                         $104.00  ║
║  TOTAL:                             $904.00  ║
║                                              ║
║         [ 💳 PAGAR CON WOMPI ]               ║
╚══════════════════════════════════════════════╝
```

Al hacer clic en **"Pagar con Wompi"**:
1. El sistema crea la venta en estado "Pendiente".
2. Genera el enlace de pago en Wompi.
3. Redirige al cliente a la pasarela de Wompi.

---

### Fase 5: Después del Pago (Post-Pago)
Wompi redirige al cliente de vuelta al sistema.

```mermaid
flowchart TD
    A["Wompi devuelve al cliente al sistema"] --> B{"¿El pago fue exitoso?"}
    
    B -->|✅ Sí, Aprobado| C["El sistema ejecuta:"]
    C --> C1["1. Marca la venta como 'Pagada'"]
    C1 --> C2["2. Descuenta el stock"]
    C2 --> C3["3. Genera el JSON del DTE (Factura o CCF)"]
    C3 --> C4["4. Aplica firma Hash SHA-256"]
    C4 --> C5["5. Almacena en base de datos"]
    C5 --> D["Pantalla de Confirmación"]
    D --> D1["✅ Muestra la factura en pantalla"]
    D --> D2["📧 Envía la factura por email"]
    D --> D3["⬇️ Opción de descargar PDF"]

    B -->|❌ No, Rechazado| E["Pantalla de Error"]
    E --> E1["'Tu pago fue rechazado'"]
    E1 --> E2["Botón: 'Intentar de nuevo'"]
    E2 --> A

    style C fill:#0d7377,color:#fff
    style E fill:#e94560,color:#fff
```

#### Lo que el cliente recibe al final:
- ✅ Pantalla de confirmación con todos los datos de la factura.
- 📧 Email automático con el comprobante adjunto.
- ⬇️ Botón para descargar la representación gráfica.

---

## 2. FLUJO DEL ADMIN: ¿CÓMO INICIA SESIÓN?

### Paso a Paso del Login del Admin

```mermaid
flowchart TD
    A["El Admin va a la URL: /Admin/Login"] --> B["Ve formulario de login"]
    B --> C["Ingresa su Usuario y Contraseña"]
    C --> D{"El sistema valida en la tabla Usuario"}
    
    D -->|"Credenciales correctas + Rol = Admin"| E["✅ Redirige al Dashboard /Admin"]
    D -->|"Credenciales correctas + Rol = SuperAdmin"| F["✅ Redirige al Dashboard con menú completo"]
    D -->|"Credenciales correctas + Rol = Cliente"| G["❌ Acceso denegado: 'No tiene permisos'"]
    D -->|"Credenciales incorrectas"| H["❌ 'Usuario o contraseña incorrectos'"]

    E --> I["Ve el panel con módulos de Admin"]
    F --> J["Ve el panel con módulos de Admin + SuperAdmin"]
    G --> B
    H --> B

    style E fill:#0d7377,color:#fff
    style F fill:#533483,color:#fff
    style G fill:#e94560,color:#fff
    style H fill:#e94560,color:#fff
```

### ¿Cómo funciona técnicamente?

1. **URL exclusiva:** El admin accede por `/Admin/Login` (los clientes nunca ven esta URL).
2. **Formulario:** Pide `NombreUsuario` y `Contraseña`.
3. **Validación:**
   - El sistema busca en la tabla `Usuario` por `NombreUsuario`.
   - Compara el hash de la contraseña ingresada con el `PasswordHash` almacenado.
   - Verifica que el `RolId` sea de `Admin (2)` o `SuperAdmin (3)`.
   - Si el rol es `Cliente (1)`, le niega el acceso al panel.
4. **Sesión:** Si todo es correcto, se crea una sesión/cookie de autenticación.
5. **Menú dinámico:** Según el rol, el sistema muestra u oculta opciones del menú.

### ¿Cómo se crean las cuentas de Admin?

| Escenario | Quién lo hace | Cómo |
|:---|:---|:---|
| **Primer SuperAdmin** | Se crea directo en la base de datos (INSERT manual) | Es el "Dios" del sistema |
| **Nuevos Admins** | El SuperAdmin desde el panel `/Admin/Usuarios` | Formulario: Nombre, Email, Contraseña, Rol |
| **Clientes** | Se auto-registran en la tienda al comprar | Nunca tienen acceso al panel |

---

## 3. RESUMEN VISUAL COMPLETO

```mermaid
flowchart TB
    START["🌐 Cliente entra a WompiShop.com"] --> NAV["Navega productos"]
    NAV --> CART["Agrega al carrito 🛒"]
    CART --> BTN["Clic en 'Proceder al Pago'"]

    BTN --> OPT{"3 Opciones"}
    OPT --> LOGIN["🔑 Iniciar Sesión"]
    OPT --> REG["📝 Registrarse"]
    OPT --> GUEST["👤 Invitado"]

    LOGIN --> TIPO
    REG --> TIPO
    GUEST --> TIPO

    TIPO{"Tipo de Documento"}
    TIPO --> FAC["📄 Factura"]
    TIPO --> CCF["📋 Crédito Fiscal"]

    FAC --> DATOS["Completa datos fiscales"]
    CCF --> DATOS

    DATOS --> RESUMEN["Resumen del pedido"]
    RESUMEN --> WOMPI["💳 Pago en Wompi"]
    WOMPI --> OK{"¿Exitoso?"}
    OK -->|Sí| CONFIRMA["✅ Factura generada + enviada por email"]
    OK -->|No| RETRY["❌ Intentar de nuevo"]
    RETRY --> WOMPI

    style START fill:#1a1a2e,color:#fff
    style CONFIRMA fill:#0d7377,color:#fff
    style RETRY fill:#e94560,color:#fff
```
