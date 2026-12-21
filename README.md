<div align="center">

<img src="docs/img/pasillo.jpg" alt="Pasillo del minimarket lleno de productos" width="100%">

<br>

# 🛒 Cajero XR

### Aprende a ser cajero de un minimarket… en realidad virtual.

Escanea productos, cobra en efectivo o con tarjeta, devuelve el vuelto exacto<br>
y atiende a clientes que hacen fila, pagan y se quejan si te equivocas.

<br>

![Unity](https://img.shields.io/badge/Unity-6000.4.9f1-111111?style=for-the-badge&logo=unity&logoColor=white)
![Meta Quest](https://img.shields.io/badge/Meta_Quest-APK-0467DF?style=for-the-badge&logo=meta&logoColor=white)
![PC](https://img.shields.io/badge/PC-Windows-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![OpenXR](https://img.shields.io/badge/OpenXR-1.16.1-5586A4?style=for-the-badge)
![Licencia](https://img.shields.io/badge/Licencia-MIT-22C55E?style=for-the-badge)
[![Validacion](https://github.com/ClutchDev23/MiniMarket-VR/actions/workflows/validacion.yml/badge.svg)](https://github.com/ClutchDev23/MiniMarket-VR/actions/workflows/validacion.yml)

<br>

[**Qué es**](#-qué-es) &nbsp;·&nbsp;
[**Cómo se cobra**](#-cómo-se-cobra) &nbsp;·&nbsp;
[**Lo nuevo**](#-lo-nuevo) &nbsp;·&nbsp;
[**Capturas**](#-capturas) &nbsp;·&nbsp;
[**Controles**](#-controles) &nbsp;·&nbsp;
[**Instalación**](#-instalación) &nbsp;·&nbsp;
[**Herramientas**](#-herramientas-del-editor) &nbsp;·&nbsp;
[**Pruebas**](#-pruebas-y-validación) &nbsp;·&nbsp;
[**Documentación**](#-documentación) &nbsp;·&nbsp;
[**Roadmap**](#-roadmap)

</div>

<br>

## ✨ Qué es

**Cajero XR** es un simulador en realidad virtual hecho en **Unity 6** para **practicar el trabajo de cajero** sin presión: escaneas, cobras y das vuelto como en una tienda de verdad, con clientes que llegan solos y te dicen cuando algo salió mal. También se puede jugar solo por diversión.

<table>
<tr>
<td width="33%" valign="top">

### 🏪 Tienda llena
Más de **6 000 productos** con su **tamaño real**, refrigeradoras y cubículos incluidos, todos se pueden agarrar y escanear. Se dibujan por bloques para que el Quest aguante.

</td>
<td width="33%" valign="top">

### 🧾 Caja con pasos
Escaneo con pistola, **efectivo o tarjeta (POS)**, billetes y monedas de **Perú** y **vuelto verificado** por la caja.

</td>
<td width="33%" valign="top">

### 🧑‍🤝‍🧑 Clientes reales
Entran, eligen productos, **hacen fila**, te dicen cómo pagan y **reclaman** si les cobras de más o te equivocas.

</td>
</tr>
<tr>
<td valign="top">

### 💲 Base de datos
**90 productos** con código de barras, categoría, **precio en soles** y stock, en un JSON fácil de editar.

</td>
<td valign="top">

### 🤲 Manos y mandos
Agarra con los **controladores** o con tus **manos** (XR Hands). Camina con joystick o **moviendo los brazos**.

</td>
<td valign="top">

### 🌙 Día y noche
La tienda pasa del día a la noche; la **venta en curso y el turno se conservan** al cambiar.

</td>
</tr>
<tr>
<td valign="top">

### 💵 Dinero, POS y boleta en 3D
El cliente deja sus **billetes y monedas** en la bandeja, acerca su **tarjeta al POS** y al final sale una **boleta impresa** que se puede agarrar.

</td>
<td valign="top">

### 🗣️ Clientes que hablan
Saludan, dicen cómo pagan y reclaman **con voz** (sonido 3D). Y tú les puedes **hablar**: *"¿cómo va a pagar?"*, *"¿algo más?"*, *"gracias"*.

</td>
<td valign="top">

### 🛒 Carritos
Los clientes toman un **carrito**, lo empujan por los pasillos con sus productos dentro y en la caja los **sacan uno por uno**.

</td>
</tr>
<tr>
<td valign="top">

### 📊 Evaluación del turno
Resumen con ventas, tiempo promedio, errores de vuelto, quejas y clientes perdidos, con una **nota de 0 a 20**.

</td>
<td valign="top">

### 📳 Vibración y sonidos
El mando **vibra** al escanear y agarrar. Suenan las **monedas**, el **cajón**, la **impresora** y los productos al caer.

</td>
<td valign="top">

### 🏷️ Letrero Cajero XR
La fachada y el **menú principal** tienen ahora la misma identidad que la tienda: naranja, blanco y gris.

</td>
</tr>
</table>


<br>

## 🧾 Cómo se cobra

Arriba de la pantalla de la caja siempre dice **en qué paso estás**. El orden es este:

```mermaid
flowchart LR
    A["🔫 1. Escanear<br/>productos"] --> B{"💬 2. ¿Cómo paga<br/>el cliente?"}
    B -- "💵 Efectivo" --> C["3. Marcar lo que<br/>te dio el cliente"]
    C --> D["4. Devolver el<br/>vuelto exacto"]
    B -- "💳 Tarjeta" --> E["3. Enviar al POS<br/>y esperar APROBADO"]
    D --> F(["✅ Venta completada"])
    E --> F
    F --> G["Siguiente cliente"]
```

| Paso | Qué haces | Botones |
|:---:|---|---|
| **1** | Acerca la pistola a cada producto y aprieta el **gatillo**. Cada bip suma 1 unidad. | **−1 · +1 · Quitar · Cancelar venta** para corregir. Luego **COBRAR ›** |
| **2** | Mira la burbuja del cliente: *"Con tarjeta, por favor"* o *"En efectivo. Aquí tienes S/ 50"*. | **EFECTIVO** o **TARJETA** |
| **3** 💵 | Marca los billetes y monedas que te dio. | **S/ 200 … S/ 0.10 · Exacto · Borrar** → **CONFIRMAR ›** |
| **4** 💵 | Marca el vuelto que le devuelves. La caja revisa que sea **exacto**. | Billetes y monedas · **Ayuda** · **Borrar** → **ENTREGAR VUELTO** |
| **3** 💳 | El cliente acerca la tarjeta: *Procesando… → APROBADO*. | **ENVIAR AL POS** |
| ✅ | El cliente se despide (o reclama si algo salió mal). | **Siguiente cliente** |

> [!NOTE]
> Mientras cobras, en el mostrador pasa lo mismo en 3D: el cliente deja su dinero en la **bandeja**, el vuelto que marcas aparece al otro lado y, al terminar, la **impresora** saca la boleta de práctica. Con el botón **Resumen del turno** ves tu nota.

> [!TIP]
> Si no sabes cómo armar el vuelto, el botón **Ayuda** te sugiere qué billetes y monedas dar.<br>
> Ejemplo: vuelto de **S/ 23.60** → 1 × S/ 20 · 1 × S/ 2 · 1 × S/ 1 · 1 × S/ 0.50 · 1 × S/ 0.10.


<br>

## 🆕 Lo nuevo

<table>
<tr>
<td width="50%"><img src="docs/img/pantalla_xr.jpg" alt="Pantalla de la caja rediseñada estilo XR"></td>
<td width="50%"><img src="docs/img/mostrador.jpg" alt="Mostrador nuevo en L con faja y monitor"></td>
</tr>
<tr>
<td align="center"><sub><b>Pantalla estilo XR</b> · relieve, marco luminoso y botones que reaccionan al apuntarlos</sub></td>
<td align="center"><sub><b>Mostrador nuevo en L</b> · faja que mueve los productos, monitor de 27", cajón de dinero</sub></td>
</tr>
<tr>
<td width="50%"><img src="docs/img/escaner.jpg" alt="Escáner manos libres"></td>
<td width="50%"><img src="docs/img/ofertas.jpg" alt="Pantallas de ofertas interactivas"></td>
</tr>
<tr>
<td align="center"><sub><b>Escáner manos libres</b> · basta pasar el producto por delante</sub></td>
<td align="center"><sub><b>Ofertas interactivas</b> · pantallas digitales que se pueden tocar</sub></td>
</tr>
<tr>
<td width="50%"><img src="docs/img/tutorial.jpg" alt="Tutorial interactivo"></td>
<td width="50%"><img src="docs/img/billetes.jpg" alt="Billetes y monedas de soles con marca MUESTRA"></td>
</tr>
<tr>
<td align="center"><sub><b>Tutorial interactivo</b> · cada paso se completa haciéndolo</sub></td>
<td align="center"><sub><b>Soles del BCRP</b> · siempre con la marca MUESTRA</sub></td>
</tr>
</table>

- 🧍 **Clientes más naturales**: animaciones de Mixamo para caminar, esperar, hablar, mirar, **empujar el carrito**, **agarrar del estante**, saludar, mirar el celular en la fila y agradecer con el pulgar.
- 💵 **Cajón de dinero** que se abre al cobrar en efectivo; el pago entra volando y el vuelto sale de sus compartimentos.
- 📱 **POS tipo celular Android** para que el cliente acerque su tarjeta.
- 🧾 **Entrega de boleta**: el cliente espera su comprobante, lo pide si tardas y te agradece.
- 🌀 **Anti-mareo**: viñeta al moverse, giro por saltos y teletransporte.
- 🏪 Los clientes van siempre a **la caja abierta** (las cajas 2 y 3 están cerradas).

<br>

## 📸 Capturas

<table>
<tr>
<td width="50%"><img src="docs/img/pantalla.jpg" alt="Pantalla de la caja con la venta completada"></td>
<td width="50%"><img src="docs/img/caja.jpg" alt="Cliente esperando en la caja con sus productos en la banda"></td>
</tr>
<tr>
<td align="center"><sub><b>Pantalla de la caja</b> · venta completada y vuelto entregado</sub></td>
<td align="center"><sub><b>Vista del cajero</b> · el cliente deja sus productos en la banda</sub></td>
</tr>
<tr>
<td width="50%"><img src="docs/img/burbuja.jpg" alt="Cliente saludando con una burbuja de diálogo"></td>
<td width="50%"><img src="docs/img/cliente.jpg" alt="Cliente caminando por el pasillo"></td>
</tr>
<tr>
<td align="center"><sub><b>Clientes que hablan</b> · saludan, dicen cómo pagan y reclaman</sub></td>
<td align="center"><sub><b>Pasillos llenos</b> · productos de tamaño real</sub></td>
</tr>
</table>


<br>

## 🎮 Controles

> La primera vez que entras a la tienda aparece un **tutorial interactivo**: los dos mandos en 3D muestran qué botón usar (se ilumina y se mueve) y cada paso se completa haciéndolo. Se puede repetir desde el menú de pausa → **Tutorial**.

| Acción | 🎮 Controladores | 🤲 Manos |
|---|---|---|
| **Agarrar** | Tocar el objeto y apretar **Grip** | Tocar el objeto y cerrar la mano |
| **Escanear** | Pasa el producto frente al **escáner manos libres** del mostrador (o usa la pistola con el **gatillo**) | Pasa el producto frente al escáner |
| **Pulsar la pantalla** | Apuntar con el rayo y apretar el **gatillo** | Apuntar y pellizcar |
| **Caminar** | Joystick izquierdo | Estirar los brazos y moverlos |
| **Girar** | Joystick derecho a los lados (saltos de 45°, anti-mareo) | Girar el cuerpo |
| **Teletransporte** | Joystick derecho **hacia adelante**, apunta al piso y **suelta** | — |
| **Tocar botones con el dedo** | Mantén el **gatillo** y toca la pantalla con el índice | Tocar con el dedo |
| **Pausa** | Botón **☰** (mando izquierdo) o **B** · **Escape** en PC | — |
| **Hablar a un cliente** | Di una frase corta: *"hola"*, *"¿cómo va a pagar?"*, *"¿algo más?"*, *"gracias"*. En PC / Link basta con decirla; en el Quest solo, **mantén el stick izquierdo** mientras hablas (Wit.ai) | Mantén **V** y habla (con Wit.ai) |

### ⌨️ Sin visor (PC)

Si no hay un visor conectado, la tienda se juega con teclado y mouse. Sirve para probar cambios o mostrar el proyecto en una laptop; en el Quest no cambia nada.

| Acción | Tecla |
|---|---|
| **Empezar** | Clic dentro del juego |
| **Caminar** | **W A S D** (con **Shift**, más rápido) |
| **Mirar y girar** | Mouse |
| **Agarrar / soltar** | **E**, apuntando con el punto blanco |
| **Escanear** | Con la pistola en la mano, clic sobre el producto |
| **Tocar la pantalla** | Clic sobre el botón |
| **Pausa** | **Escape** |
| **Saltar un paso del tutorial** | **N** |
| **Mostrar u ocultar la ayuda** | **F1** |


<br>

## 🛠️ Tecnologías

| | Tecnología | Versión | Para qué |
|:---:|---|---|---|
| 🟦 | **Unity** | `6000.4.9f1` | Motor del juego |
| 🟩 | **URP** | `17.4.0` | Render optimizado para Quest |
| 🥽 | **XR Interaction Toolkit** | `3.4.1` | Agarrar, rayos, UI en VR |
| 🌐 | **OpenXR** | `1.16.1` | Soporte para Meta Quest |
| 🤲 | **XR Hands** | `1.7.3` | Seguimiento de manos |
| 🎮 | **Input System** | `1.19.0` | Entrada de mandos y teclado |
| 🧍 | **Mixamo** | — | Personajes y animaciones de los clientes |

## 🗂️ Estructura

```text
MiniMarket-VR/
├─ Assets/
│  ├─ Scenes/          Menu · MinimarketXR_Full (día) · MinimarketXR_Night (noche)
│  ├─ Scripts/         Caja, clientes, base de datos, lector, menú, locomoción…
│  │  └─ Logica/       Vuelto y nota del turno en C# puro (MiniMarket.Logica)
│  ├─ Tests/EditMode/  Pruebas NUnit de la lógica y de la base de datos
│  ├─ Editor/          Herramientas de Tools › Minimarket
│  ├─ Resources/       BaseDatosProductos.json · ConfigClientes.asset
│  ├─ Clientes/        Personajes, animaciones, Animator y camino horneado
│  ├─ Productos/       Modelos y texturas de los productos
│  └─ SuperMarket/     Edificio, estantes y mobiliario
├─ docs/              Arquitectura, validación y capturas del README
├─ tools/             Validador de la base de datos y pruebas fuera de Unity
├─ .github/workflows/ Integración continua (GitHub Actions)
├─ Packages/           Dependencias
└─ ProjectSettings/    Ajustes del proyecto
```

<details>
<summary><b>🧩 Scripts principales</b></summary>
<br>

| Script | Qué hace |
|---|---|
| `CajaRegistradora` | Pantalla de la caja: escaneo, efectivo, vuelto, POS y ventas del turno |
| `BaseDatosProductos` | Lee el JSON de productos y busca el precio por nombre |
| `LectorCodigos` | La pistola: lee el producto más cercano al apretar el gatillo |
| `GestorClientes` | Hace entrar clientes, maneja la fila y carga el camino |
| `Cliente` | Compra, hace fila, paga y revisa que le cobres bien |
| `ProductoEstante` | Producto quieto en el estante hasta que lo agarras |
| `BloqueProductos` | Dibuja miles de productos en pocas llamadas |
| `AlternarDiaNoche` | Cambia entre la escena de día y la de noche |
| `MainMenu` · `MenuPausa` | Menú principal y menú de pausa en VR |
| `ObjetosCaja` | Bandeja de dinero, POS y impresora de boletas en 3D |
| `CarritoCliente` | El carrito que empuja cada cliente |
| `AvatarJugador` | Tu cuerpo en primera persona: polo blanco, baggy negro, zapatillas blancas, reloj, piel trigueña; brazos con IK hacia tus manos y piernas que caminan |
| `Tutorial` | Tutorial interactivo: mandos 3D animados que muestran cada botón y pasos que se cumplen jugando |
| `VocesClientes` · `VozJugador` · `VozWit` | Voces de los clientes y reconocimiento de voz del jugador (Windows o Wit.ai en el Quest) |
| `Haptica` · `SonidosProcedurales` | Vibración de los mandos y sonidos hechos por código |
| `ArmSwingLocomotion` | Caminar moviendo los brazos |
| `CalculadoraVuelto` · `EvaluadorTurno` | Lógica pura (sin Unity) del vuelto exacto y de la nota 0–20, con pruebas automáticas |

</details>


<br>

## 🚀 Instalación

> [!IMPORTANT]
> El repositorio usa **Git LFS** para modelos, texturas y audio. Instálalo antes de clonar: <https://git-lfs.com>

```bash
git lfs install
git clone https://github.com/ClutchDev23/MiniMarket-VR.git
```

1. Abre la carpeta con **Unity 6000.4.9f1** desde Unity Hub (*Add › Add project from disk*).
2. Espera la primera importación ☕ (tarda un rato).
3. Abre **`Menu`** y dale ▶️ Play para el flujo completo, o **`MinimarketXR_Full`** para ir directo a la tienda.

### 📦 Build

| Plataforma | Cómo |
|---|---|
| 🥽 **Meta Quest** | **Tools › Minimarket › Build Quest APK** (IL2CPP + ARM64) |
| 🖥️ **PC** | **Tools › Minimarket › Build PC** (queda en `Builds/PC/CajeroXR.exe`) |

> [!NOTE]
> En *Build Profiles* el orden de escenas es **Menu**, **MinimarketXR_Full** y **MinimarketXR_Night**.

## 🧰 Herramientas del editor

Todo vive en el menú **Tools › Minimarket**:

| Menú | Herramienta | Para qué |
|---|---|---|
| **Productos** | Llenar tienda | Llena los estantes con productos de tamaño real, todos agarrables |
| | Verificar Precios | Avisa si a algún producto le falta precio |
| | Abrir Base de Datos | Abre `BaseDatosProductos.json` para editar precios |
| **Clientes** | 1 · Configurar personajes | Prepara los `.fbx` de Mixamo (rig, texturas, animaciones) |
| | 2 · Hornear camino | Rehace el camino de los clientes si mueves estantes |
| | 3 · 4 · 5 · Pruebas | Traer un cliente o simular al cajero sin visor |
| | 6 · Grabar voces | Graba las frases de los clientes con la voz en español de Windows |
| **Caja** | 1 · 2 · 3 · Pruebas | Escanear y cobrar de prueba en Play |
| | 4 · Prueba completa con fotos | Hace una venta entera y guarda fotos en `Logs/` |
| | 5 · Foto de billetes y monedas | Pone todos los billetes y monedas y les toma una foto |
| **Tutorial** | Empezar de nuevo · Siguiente paso · Foto | Para probar el tutorial sin visor |
| **Voz** | Configurar Wit.ai | Guarda el token de Wit.ai para hablar con los clientes en el Quest |
| **Letrero** | Poner letrero Cajero XR | Pone el letrero nuevo en la fachada (día y noche) |
| **Menu** | Rehacer menú con estilo de la tienda | Rehace el cuarto y el menú principal con los colores de la tienda |
| **Git** | Subir cambios a main | Trae los commits preparados en `Logs/cambios.bundle` y los sube |

<details>
<summary><b>💲 Cambiar precios o agregar productos</b></summary>
<br>

Edita `Assets/Resources/BaseDatosProductos.json`. El campo `clave` debe ser el **nombre del objeto en la escena** (por ejemplo `chips 3`); las copias `chips 3 (1)`, `chips 3 (2)`… usan el mismo precio.

```json
{
  "codigo": "7750000000014",
  "clave": "alcohol 1",
  "nombre": "Vino Tinto 750 ml",
  "categoria": "Licores",
  "precio": 32.9,
  "stock": 32
}
```

</details>

<details>
<summary><b>🧍 Ajustar a los clientes</b></summary>
<br>

En `Assets/Resources/ConfigClientes.asset` puedes cambiar cuántos clientes entran a la vez, cada cuánto llegan, cuántos productos llevan, la probabilidad de que paguen con tarjeta, su altura (1.72 m) y su velocidad.

> En Quest conviene **no pasar de 3–4 clientes** a la vez.

</details>


<br>

## 🧪 Pruebas y validación

La lógica que tiene que ser exacta (vuelto y nota del turno) está separada en el ensamblado **`MiniMarket.Logica`** y tiene pruebas automáticas. La base de datos de productos también se valida.

| Qué | Cómo correrlo |
|---|---|
| Pruebas en Unity (vuelto, nota, estadísticas de FPS, base de datos) | **Window › General › Test Runner › EditMode › Run All** |
| La venta con la caja real y la tienda cargada | **Test Runner › PlayMode › Run All** |
| Sensibilidad de la nota a sus pesos | `python tools/analisis_sensibilidad.py` |
| Pruebas de la lógica sin Unity | `dotnet test tools/PruebasLogica` |
| Base de datos de productos | `python tools/validar_base_datos.py` |
| Integración continua | GitHub Actions corre la base de datos y la lógica en cada push |

> [!NOTE]
> Se comprueban los 5 000 montos de vuelto de S/ 0.10 a S/ 500 y que la sugerencia del botón **Ayuda** siempre use la menor cantidad de billetes y monedas. Detalles y resultados en [docs/VALIDACION.md](docs/VALIDACION.md).

## 📚 Documentación

| Documento | Contenido |
|---|---|
| [docs/ARQUITECTURA.md](docs/ARQUITECTURA.md) | Problema, requisitos, arquitectura, máquina de estados de la venta, modelo de datos y decisiones de diseño |
| [docs/VALIDACION.md](docs/VALIDACION.md) | Estrategia de pruebas, resultados, limitaciones, impacto, normas y ética |
| [Informe final](docs/entrega/Informe_Final_CajeroXR.docx) | Informe completo en formato APA 7 |
| [Informe final (PDF)](docs/entrega/Informe_Final_CajeroXR.pdf) | Versión PDF del informe final |
| [Presentación](docs/entrega/Exposicion_Final_CajeroXR.pptx) | Diapositivas según la rúbrica y las sesiones, con notas para quien expone |
| [Medir FPS](docs/MEDIR_FPS.md) | Cómo medir el rendimiento en Meta Quest y en PC |
| [docs/EQUIPO.md](docs/EQUIPO.md) | Quién hizo qué, forma de trabajo e integridad académica |
| [CONTRIBUTING.md](CONTRIBUTING.md) | Flujo de ramas, mensajes de commit y validaciones antes de subir |
| [CREDITOS.md](CREDITOS.md) | Fuente y licencia de los recursos de terceros |
| [LICENSE](LICENSE) | Licencia MIT del código del equipo |

<br>

## 🗺️ Roadmap

**✅ Listo**

- [x] Menú VR y cuarto del menú
- [x] Modo PC con teclado y mouse, sin visor
- [x] Locomoción con joystick y moviendo los brazos
- [x] Ciclo de día y noche
- [x] Base de datos de productos con precios
- [x] Lector de códigos y caja registradora
- [x] Cobro en efectivo con vuelto verificado y con tarjeta (POS)
- [x] Clientes que compran, hacen fila y pagan
- [x] Tienda llena con productos de tamaño real
- [x] Lógica de venta corregida (pago que cambia, cliente que se va, doble escaneo, stock)
- [x] Cubículos y refrigeradoras llenos
- [x] Evaluación del turno con nota de 0 a 20
- [x] Dinero, POS, tarjeta y boleta en 3D
- [x] Clientes con voz, carritos y conversación por voz (PC)
- [x] Vibración y sonidos de la caja
- [x] Menú de pausa con el botón ☰ y menú principal con el estilo de la tienda

**🔧 Pendiente**

- [x] Billetes y monedas con la imagen del BCRP (anverso y reverso), siempre con la marca **MUESTRA** y "sin valor · solo práctica"
- [x] Conversación por voz en el Quest sin PC con Wit.ai, el servicio de voz de Meta (pide el token en *Tools → Minimarket → Voz → Configurar Wit.ai*)
- [x] Mostrador nuevo en L con faja, monitor, escáner manos libres y cajón de dinero
- [x] Animaciones naturales de Mixamo para los clientes
- [x] Pantalla de caja rediseñada estilo XR
- [x] Opciones anti-mareo y teletransporte
- [ ] Bolsas al final de la faja
- [ ] Ranking con el mejor puntaje en el menú
- [ ] Modo realidad mixta (passthrough + detección de planos)
- [ ] Multijugador con varias cajas
- [ ] Supervisor que guía la capacitación
- [ ] Optimizar más para Quest (~1.6 M triángulos)

<br>

## 👥 Autores

<table>
<tr>
<td align="center" width="20%">
<b>Abner Gonzales Alcarraz</b><br>
<sub>Juego e interacción</sub>
</td>
<td align="center" width="20%">
<b>Hubert Hilario Gomez</b><br>
<sub>Base y ambiente</sub>
</td>
<td align="center" width="20%">
<b>Juan Marlon Ayala Veintemilla</b><br>
<sub>Ambientación y sonido</sub>
</td>
<td align="center" width="20%">
<b>Jesus Pezo Ramirez</b><br>
<sub>Pruebas del juego</sub>
</td>
<td align="center" width="20%">
<b>Edward Pittman Medina</b><br>
<sub>Calidad y documentación</sub>
</td>
</tr>
</table>

## 🙏 Créditos

- Modelos 3D de la tienda: *Supermarket Props 3D Models Collection*
- Música de fondo, efectos de sonido y ambientación: Juan Marlon Ayala Veintemilla
- Personajes y animaciones: [Mixamo](https://www.mixamo.com)
- Unity 6 · OpenXR · XR Interaction Toolkit

<br>

<div align="center">

Distribuido bajo la **licencia MIT**.

<sub>Hecho con ☕ y mucho VR · <b>Cajero XR © 2026</b></sub>

</div>
