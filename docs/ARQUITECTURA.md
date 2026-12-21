# Análisis y diseño de la solución · Cajero XR

> Documento técnico del proyecto **MiniMarket-VR / Cajero XR**. Describe el problema, los
> requisitos, la arquitectura y las decisiones de diseño. La validación está en
> [VALIDACION.md](VALIDACION.md).

## 1. Problema

Un cajero nuevo de minimarket aprende en el puesto de trabajo, con clientes reales esperando:
los errores de vuelto, de cobro o de método de pago cuestan dinero a la tienda y generan
reclamos. No existe un espacio seguro para **practicar el flujo completo de una venta**
(escanear → cobrar → dar vuelto exacto → entregar boleta) bajo presión realista.

**Propuesta:** un simulador en realidad virtual (Meta Quest y PC) donde el usuario atiende a
clientes virtuales en un minimarket peruano, cobra en soles y recibe una **evaluación
objetiva de 0 a 20** al final del turno.

## 2. Requisitos

### 2.1 Requisitos funcionales

| ID | Requisito | Dónde se cumple |
|---|---|---|
| RF-01 | Escanear productos con pistola o escáner manos libres y sumarlos a la venta | `LectorCodigos`, `CajaRegistradora` (paso 1) |
| RF-02 | Corregir la venta: −1, +1, quitar línea, cancelar | `CajaRegistradora` |
| RF-03 | Cobrar en **efectivo** (registrar lo recibido) o con **tarjeta** (POS) | `CajaRegistradora` (pasos 2–3), `ObjetosCaja` |
| RF-04 | Verificar que el **vuelto entregado sea exacto** y sugerir el desglose | `CalculadoraVuelto`, `CajaRegistradora` (paso 4) |
| RF-05 | Precios, códigos y stock desde una base de datos editable | `BaseDatosProductos` + `Resources/BaseDatosProductos.json` |
| RF-06 | Clientes autónomos que eligen productos, hacen fila, pagan y reclaman | `GestorClientes`, `Cliente`, `CarritoCliente` |
| RF-07 | Evaluar el turno con nota 0–20, calificación y consejo | `EvaluadorTurno`, `CajaRegistradora.Evaluar()` |
| RF-08 | Modo examen cronometrado con certificado | `Examen`, `Ranking` |
| RF-09 | Progresión por días con dificultad creciente | `Jornada` |
| RF-10 | Tutorial interactivo y menú de pausa | `Tutorial`, `MenuPausa`, `MainMenu` |
| RF-11 | Interacción por voz con los clientes | `VozJugador`, `VozWit`, `VocesClientes` |
| RF-12 | Jugar sin visor, con teclado y mouse, para probar y demostrar | `ModoPC` |

### 2.2 Requisitos no funcionales

| ID | Requisito | Decisión de diseño |
|---|---|---|
| RNF-01 | **Rendimiento:** objetivo de 72 FPS en Meta Quest (Meta exige 60 como mínimo) | URP, `BloqueProductos` combina las mallas de miles de productos por bloques (`CombineInstance`) para dibujarlos en pocas llamadas, `OptimizacionQuest`, `ProductosCercanos` (solo se agarra lo que está a menos de 4 m); se comprueba con `MedidorFPS` ([guía](MEDIR_FPS.md)) |
| RNF-02 | **Exactitud monetaria:** ningún error de redondeo al cobrar | Todo el dinero se maneja en **céntimos enteros** (`int`), nunca en `float` |
| RNF-03 | **Comodidad (anti-mareo)** | Giro por saltos de 45°, viñeta al moverse, teletransporte (`Comodidad`) |
| RNF-04 | **Multiplataforma XR** | Estándar **OpenXR** + XR Interaction Toolkit: el mismo build sirve para Quest y PC VR |
| RNF-05 | **Mantenibilidad / facilidad de prueba** | Lógica de negocio separada en el ensamblado `MiniMarket.Logica` (sin Unity) con pruebas automáticas |
| RNF-06 | **Persistencia del turno** entre escena de día y de noche | Estado de la venta en variables estáticas de `CajaRegistradora` |
| RNF-07 | **Ética:** dinero de práctica no confundible con dinero real | Billetes y monedas con marca **MUESTRA** y "sin valor · solo práctica" |

## 3. Arquitectura

### 3.1 Vista de módulos

```mermaid
flowchart TB
    subgraph XR["Entrada XR (OpenXR · XRI · XR Hands)"]
        Mandos["Mandos / manos"]
        PC["ModoPC<br/>(teclado y mouse, sin visor)"]
        Voz["Micrófono"]
    end

    subgraph Juego["Capa de juego (MonoBehaviours · Assembly-CSharp)"]
        Lector["LectorCodigos"]
        Caja["CajaRegistradora<br/>(máquina de estados de la venta)"]
        Objetos["ObjetosCaja · CajonDinero<br/>(dinero, POS, boleta 3D)"]
        Gestor["GestorClientes"]
        Cliente["Cliente · CarritoCliente"]
        VozJ["VozJugador · VozWit"]
        Jornada["Jornada · Examen · Ranking"]
        UI["MainMenu · MenuPausa · Tutorial"]
    end

    subgraph Logica["MiniMarket.Logica (C# puro, sin Unity)"]
        Vuelto["CalculadoraVuelto"]
        Eval["EvaluadorTurno"]
    end

    subgraph Datos["Datos"]
        JSON[("BaseDatosProductos.json")]
        Config[("ConfigClientes.asset")]
        Prefs[("PlayerPrefs<br/>día, ajustes, ranking")]
    end

    Mandos --> Lector --> Caja
    PC --> Lector
    Voz --> VozJ --> Cliente
    Caja --> Vuelto
    Caja --> Eval
    Caja <--> Objetos
    Gestor --> Cliente
    Cliente <--> Caja
    Caja --> Jornada
    JSON --> BD["BaseDatosProductos"] --> Caja
    Config --> Gestor
    Jornada --> Prefs
    UI --> Prefs
```

**Principio aplicado:** separación de responsabilidades. Las reglas de negocio que deben ser
exactas (vuelto, nota) viven en un ensamblado independiente
([`Assets/Scripts/Logica`](../Assets/Scripts/Logica)) marcado con `noEngineReferences`; no
pueden depender de Unity y por eso se prueban en milisegundos, incluso fuera del editor
(ver [VALIDACION.md](VALIDACION.md)).

### 3.2 Máquina de estados de la venta

La caja es una máquina de estados finita (`CajaRegistradora.Paso`). Cada transición solo
se permite desde el estado correcto, lo que evita, por ejemplo, entregar vuelto antes de
registrar el pago.

```mermaid
stateDiagram-v2
    [*] --> Escaneando
    Escaneando --> Metodo: COBRAR (hay productos)
    Metodo --> RecibirEfectivo: EFECTIVO
    Metodo --> Tarjeta: TARJETA
    RecibirEfectivo --> EntregarVuelto: CONFIRMAR (recibido > total)
    RecibirEfectivo --> Completada: CONFIRMAR (pago exacto)
    EntregarVuelto --> EntregarVuelto: vuelto incorrecto (error +1)
    EntregarVuelto --> Completada: vuelto exacto
    Tarjeta --> Completada: POS APROBADO
    Metodo --> Escaneando: Atrás
    RecibirEfectivo --> Metodo: Atrás
    Completada --> Escaneando: Siguiente cliente
```

### 3.3 Ciclo de vida del cliente

```mermaid
sequenceDiagram
    participant G as GestorClientes
    participant C as Cliente
    participant J as Jugador (cajero)
    participant K as CajaRegistradora
    G->>C: aparece en la entrada (según Jornada)
    C->>C: toma carrito y recoge N productos
    C->>G: se pone en la fila de la caja abierta
    C->>K: deja productos en la faja
    J->>K: escanea y elige método de pago
    C->>K: entrega dinero / acerca tarjeta
    J->>K: confirma y entrega vuelto
    K-->>C: venta registrada (conforme / con queja)
    C->>C: espera boleta, agradece o reclama, se va
    Note over C: si la paciencia se agota → abandono (−3 en la nota)
```

## 4. Modelo de datos

**Producto** (`Assets/Resources/BaseDatosProductos.json`, 90 productos, 11 categorías):

| Campo | Tipo | Regla |
|---|---|---|
| `codigo` | string | EAN-13 válido (dígito verificador GS1), único |
| `clave` | string | Nombre del objeto en la escena; las copias `x (1)`, `x (2)` heredan el precio. Única |
| `nombre` | string | Lo que se muestra en la caja |
| `categoria` | string | Agrupación (Bebidas, Snacks, …) |
| `precio` | number | Soles, > 0 y múltiplo de S/ 0.10 (la moneda más chica en circulación) |
| `stock` | int | ≥ 0 |

Las reglas se verifican automáticamente con `tools/validar_base_datos.py` y con
`BaseDatosProductosTests` en Unity.

## 5. Decisiones de diseño fundamentadas

| Decisión | Alternativa descartada | Por qué |
|---|---|---|
| Dinero en **céntimos enteros** | `float` en soles | `0.1f + 0.2f ≠ 0.3f` en coma flotante; con enteros la comparación de vuelto es exacta |
| Desglose de vuelto **voraz** (mayor denominación primero) | Programación dinámica | Para el sistema del Sol el voraz es óptimo (sistema *canónico*); se demuestra por prueba exhaustiva contra DP hasta S/ 500. Es O(k) con k = 11 denominaciones |
| Nota por **descuento desde 20** con pesos por gravedad | Puntaje acumulativo | Escala vigesimal conocida por los estudiantes peruanos; el abandono pesa más (−3) porque es una venta perdida |
| **OpenXR** + XRI | SDK propietario de Meta | Estándar abierto de Khronos: portable a otros visores |
| Mallas **combinadas por bloques** | Un `GameObject` por producto con su render | Más de 6 000 productos: sin agrupar, el número de *draw calls* hace inviable el Quest |
| Base de datos en **JSON** dentro de `Resources` | SQLite / servidor | Sin dependencias, funciona offline en el APK y es editable por cualquiera del equipo |
| Modo PC con un **interactor real de XRI** (`ManoPC`) | Simular el agarre moviendo objetos a mano | Productos, billetes y lector reciben los mismos eventos que en el visor, así lo que se prueba en la PC es el mismo código |
| Lógica en ensamblado aparte (`asmdef`) | Todo en `Assembly-CSharp` | Compilación más rápida, dependencias explícitas y pruebas unitarias sin escenas |

## 6. Dificultad progresiva (`Jornada`)

| Parámetro | Fórmula | Día 1 | Día 3 | Día 6 |
|---|---|---|---|---|
| Meta de ventas | `3 + 2·día` | 5 | 9 | 15 |
| Clientes a la vez | `clamp(1 + día, 2, 6)` | 2 | 4 | 6 |
| Factor de intervalo de llegada | `max(0.45, 1.35 − 0.15·(día−1))` | 1.35 | 1.05 | 0.60 |
| Factor de paciencia | `max(0.6, 1.2 − 0.1·(día−1))` | 1.2 | 1.0 | 0.7 |
| Prob. de billete grande | `día ≥ 3 ? min(0.15·(día−2), 0.5) : 0` | 0 | 0.15 | 0.5 |
