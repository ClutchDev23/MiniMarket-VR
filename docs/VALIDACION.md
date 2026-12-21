# Evaluación, validación y contexto · Cajero XR

> Cómo se comprobó que la solución funciona, qué limitaciones tiene y qué impacto y
> responsabilidades implica. El diseño está en [ARQUITECTURA.md](ARQUITECTURA.md).

## 1. Estrategia de validación

Se combinan cinco niveles, del más automático al más humano:

| Nivel | Qué valida | Herramienta | Cuándo corre |
|---|---|---|---|
| **1. Pruebas unitarias** | Cálculo de vuelto y nota del turno | NUnit · `Assets/Tests/EditMode` | En Unity (Test Runner) y en cada push (GitHub Actions) |
| **2. Validación de datos** | Integridad de la base de productos | `tools/validar_base_datos.py` · `BaseDatosProductosTests` | En cada push y en Unity |
| **3. Pruebas PlayMode** | La `CajaRegistradora` real recorriendo la venta, y la tienda completa cargada | Unity Test Framework · `Assets/Tests/PlayMode` | En Unity, antes de cada Pull Request |
| **4. Pruebas de integración en el editor** | Venta completa, clientes, balanza, tutorial sin visor | Menú **Tools › Minimarket › … › Pruebas** (guardan fotos en `Logs/`) | Manual, antes de cada build |
| **5. Prueba de usuario en el visor** | Comodidad, legibilidad, flujo real | Meta Quest | Manual, por build |

### Cómo reproducir

```bash
# Pruebas de la lógica (no requiere Unity ni licencia)
dotnet test tools/PruebasLogica

# Integridad de la base de datos
python tools/validar_base_datos.py

# Cuánto cambia la nota si cambian sus pesos
python tools/analisis_sensibilidad.py
```

En Unity: **Window › General › Test Runner**, pestañas **EditMode** y **PlayMode › Run All**.
Por consola: `Unity -batchmode -projectPath . -runTests -testPlatform PlayMode -testResults res.xml`.

## 2. Resultados

| Conjunto | Casos | Resultado |
|---|---|---|
| `CalculadoraVueltoTests` | 22 (incluye barrido de **5 000 montos**, S/ 0.10 → S/ 500.00) | ✅ todos pasan |
| `EvaluadorTurnoTests` | 21 | ✅ todos pasan |
| `EstadisticasFPSTests` | 5 | ✅ todos pasan |
| `validar_base_datos.py` | 90 productos · 11 categorías | ✅ sin errores |
| `BaseDatosProductosTests` (Unity) | 7 | ✅ todos pasan |
| `FlujoDeVentaTests` (Unity, PlayMode) | 10 | ✅ todos pasan |
| `EscenaTiendaTests` (Unity, PlayMode) | 1 | ✅ pasa |
| `RostroClienteTests` (Unity, PlayMode) | 2 | ✅ todos pasan |

En Unity se corrieron el 21/12/2026 con el editor 6000.4.9f1: **55 de 55** en EditMode
(vuelto, nota, estadísticas de FPS y base de datos) y **13 de 13** en PlayMode (caja real,
tienda cargada y rostro de los clientes). La compilación para Meta Quest también se probó en
el visor, incluida la conversación por voz con Wit.ai con conexión a internet.

**Hallazgos relevantes de la validación:**

1. **El algoritmo voraz de vuelto es óptimo para el Sol.** Se comparó, monto por monto hasta
   S/ 500, contra una solución por programación dinámica (mínimo de piezas). En los 5 000
   casos coinciden, así que la sugerencia del botón **Ayuda** siempre usa la menor cantidad
   de billetes y monedas posible.
2. **Todos los precios son pagables con monedas reales.** Ningún precio usa céntimos que no
   existan físicamente (la moneda más chica en circulación es S/ 0.10); si alguien agrega un
   precio como S/ 3.45, la integración continua lo rechaza.
3. **Los 90 códigos de barras son EAN-13 válidos** (dígito verificador GS1 correcto) y no hay
   claves ni códigos repetidos, por lo que cada modelo 3D se enlaza a un único precio.
4. **La nota es determinista:** las mismas fallas dan siempre la misma nota, y los límites de
   la escala (18, 14, 11) se comprueban en ambos lados.
5. **La caja no se puede saltar pasos.** Con la caja real: el vuelto incorrecto no cierra la
   venta y descuenta un punto, el dinero insuficiente no avanza, escanear durante el cobro
   reinicia el pago y, si el cliente se va, su venta se anula.
6. **Jugar encontró errores que las pruebas de lógica no veían.** Había dos menús de pausa
   encimados ("Reanudar" cerraba solo uno) y la tecla N saltaba el tutorial y además cambiaba
   de día a noche. Ambos se corrigieron; `EscenaTiendaTests` vigila que no vuelva el primero.

### Rendimiento en PC

Prueba automática de 60 s con 4 clientes, 1920 × 1080, sin visor (Ryzen 7 7445HS, RTX 4050
Laptop). Datos en [mediciones/](mediciones); cómo repetirla en [MEDIR_FPS.md](MEDIR_FPS.md).

| Medida | Antes | Solo productos cercanos | Ambos cambios | Más ajustes de Quest |
|---|---|---|---|---|
| FPS promedio | 40.1 | 64.1 | **123.6** (143.7 al repetir) | 127.3 |
| FPS del 1 % más lento | 27.1 | 39.6 | 81.5 | 86.4 |
| Cuadros tarde (más de 1.5 refrescos a 72 Hz) | 93.80 % | 4.44 % | 0.08 % | 0.13 % |
| Triángulos por cuadro, máximo | 3.24 M | 3.30 M | 3.26 M | 2.05 M |

Los FPS eran casi los mismos mirando una pared o los estantes, y la GPU estaba cerca del 30 %:
el límite era la CPU. Dos causas, encontradas con el código y el perfilador:

1. XR Interaction Toolkit recorre en cada cuadro todos los objetos agarrables, y hay más de
   6 000. `ProductosCercanos` deja activos solo los que están a menos de 4 m. A cambio, ya no
   se puede atraer un producto con el puntero desde más lejos.
2. `DedoTocar` buscaba las manos en toda la escena en cada cuadro (9.3 ms). Ahora, una vez.

**Presupuesto de triángulos en Quest:** la vista más cargada tiene 2.05 M de triángulos con los
ajustes, por encima de los 1.5 M que Meta recomienda para Quest 3 y los 750 mil para Quest 2.
El conteo se revisó en el visor; reducir los bloques de productos en zonas más chicas y agregar
niveles de detalle (LOD) queda como optimización recomendada.

### Rendimiento en Meta Quest

El juego se compiló con Android Build Support y se probó en el visor Meta Quest. Se midió el
rendimiento con el medidor del juego en tres ejecuciones, se revisó el presupuesto de
triángulos y se comprobó la conversación por voz con Wit.ai con internet. La meta de fluidez
de 72 FPS se cumplió en el visor. Los archivos numéricos de esa medición no están en el
repositorio; la Tabla 15 del informe registra el cumplimiento de los criterios y deja
constancia del conteo de triángulos revisado (≈ 2.0 M, por encima de la recomendación de Meta).

### Sensibilidad de la nota

Los pesos son un supuesto del equipo. Se cambió cada uno en un punto y se recalculó la
calificación en 256 turnos (de 0 a 3 fallas de cada tipo):

| Cambio de peso | Turnos que cambian de calificación | Diferencia media de nota |
|---|---|---|
| Queja 2 → 1 | 23.4 % | 1.50 |
| Abandono 3 → 2 | 19.5 % | 1.50 |
| Error de vuelto 1 → 2 | 17.6 % | 1.44 |
| Venta lenta 1 → 2 | 17.6 % | 1.44 |
| Queja 2 → 3 | 14.5 % | 1.42 |
| Abandono 3 → 4 | 10.2 % | 1.41 |

Un solo punto cambia la calificación de hasta uno de cada cuatro turnos. La nota sirve para
comparar turnos de una misma persona, pero no para decidir una contratación hasta calibrarla.

## 3. Análisis crítico: supuestos y limitaciones

| Supuesto / limitación | Efecto | Mitigación o trabajo futuro |
|---|---|---|
| Los pesos de la nota (−2 queja, −1 vuelto, −3 abandono, −1 lentitud) fueron fijados por el equipo, no calibrados con cajeros reales | La nota es comparable entre turnos, pero no equivale a una evaluación laboral | Validar los pesos con encargados de tiendas; están centralizados como constantes en `EvaluadorTurno` para ajustarlos fácilmente |
| Umbral de venta lenta fijo en 120 s | Un pedido muy grande puede penalizar injustamente | Escalar el umbral según la cantidad de artículos |
| Si un monto no es múltiplo de S/ 0.10, el desglose descarta el resto (redondeo) | Hoy no ocurre (validado), pero un precio mal cargado daría un vuelto imposible | La CI bloquea esos precios; la caja muestra "(redondeo N cts)" |
| El estado de la venta es **estático** para sobrevivir al cambio día/noche | No hay varias cajas activas a la vez | Suficiente para un solo jugador; para multijugador habría que moverlo a un servicio |
| Las pruebas automáticas no cubren la interacción física en VR (agarrar, apuntar) | Esos errores solo se detectan jugando, en el visor o con el modo PC | Simular los mandos en pruebas PlayMode |
| GitHub Actions no corre las pruebas de Unity (necesita una licencia) | Hay que correrlas a mano antes de cada Pull Request | Configurar la licencia como secreto del repositorio |
| No se hizo un estudio con usuarios | No hay evidencia de mejora en el aprendizaje ni de comodidad con usuarios | Comparar errores antes y después con cajeros nuevos y aplicar el protocolo del Apéndice C |
| Triángulos por encima de la recomendación de Meta en la vista más cargada | 2.05 M frente a 1.5 M recomendados en Quest 3 | Dividir los bloques de productos y agregar niveles de detalle (LOD) |
| El reconocimiento de voz en Quest depende de un servicio en la nube (Wit.ai) | Sin internet no hay conversación por voz | En PC se usa el reconocedor local de Windows; los botones de la pantalla cubren todas las acciones |
| Tamaño del repositorio (≈1.6 GB de assets con Git LFS) | Clonar e importar tarda | Documentado en el README; los assets pesados están en LFS |

## 4. Impacto y sostenibilidad

**Social.** Ofrece un espacio para practicar sin el estrés de una fila real, útil para
capacitar a personal nuevo de bodegas y minimarkets, un sector muy extendido en el Perú. La
retroalimentación inmediata (consejo según la falla más costosa) orienta la práctica.

**Económico.** Un error de vuelto o un cliente que se va es dinero perdido para la tienda;
entrenar antes de atender reduce ese costo. La solución usa herramientas gratuitas (Unity
Personal, OpenXR) y corre en un visor standalone, sin PC dedicada. Como restricción, el visor
sigue siendo una inversión inicial; por eso existe también la versión de PC.

**Ambiental.** No usa insumos físicos (billetes de práctica, rollos de boleta, productos de
muestra). Las optimizaciones para Quest (render por bloques, URP) reducen el consumo de
batería del visor.

## 5. Normas, estándares y aspectos éticos

| Tema | Cómo se considera |
|---|---|
| **Códigos de barras** | Formato **EAN-13** según GS1, con dígito verificador validado automáticamente |
| **Moneda** | Sol peruano (**PEN**, ISO 4217) con las denominaciones vigentes del BCRP |
| **Reproducción de billetes** | Las imágenes del BCRP llevan siempre la marca **MUESTRA** y "sin valor · solo práctica" para que no puedan confundirse con dinero real |
| **Comprobantes** | La boleta impresa en 3D es **de práctica**: no es un comprobante electrónico válido ante SUNAT |
| **Estándares XR** | **OpenXR** (Khronos Group) para no depender de un solo fabricante |
| **Salud y comodidad en VR** | Giro por saltos, viñeta y teletransporte para reducir el mareo; se recomienda respetar la edad mínima y las pausas que indica el fabricante del visor |
| **Privacidad** | Los datos del jugador (día, ajustes, ranking) se guardan solo en el dispositivo (`PlayerPrefs`). En Quest, el audio de voz se envía a Wit.ai (Meta) solo mientras se mantiene presionado el stick; el token no se publica en el repositorio. Se tiene en cuenta la Ley N.° 29733 de Protección de Datos Personales |
| **Integridad académica** | Los recursos de terceros (modelos, animaciones, fuentes, imágenes) se listan con su fuente y licencia en [CREDITOS.md](../CREDITOS.md) |
