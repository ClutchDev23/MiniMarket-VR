# Evaluación, validación y contexto · Cajero XR

> Cómo se comprobó que la solución funciona, qué limitaciones tiene y qué impacto y
> responsabilidades implica. El diseño está en [ARQUITECTURA.md](ARQUITECTURA.md).

## 1. Estrategia de validación

Se combinan cuatro niveles, del más automático al más humano:

| Nivel | Qué valida | Herramienta | Cuándo corre |
|---|---|---|---|
| **1. Pruebas unitarias** | Cálculo de vuelto y nota del turno | NUnit · `Assets/Tests/EditMode` | En Unity (Test Runner) y en cada push (GitHub Actions) |
| **2. Validación de datos** | Integridad de la base de productos | `tools/validar_base_datos.py` · `BaseDatosProductosTests` | En cada push y en Unity |
| **3. Pruebas de integración en el editor** | Venta completa, clientes, balanza, tutorial sin visor | Menú **Tools › Minimarket › … › Pruebas** (guardan fotos en `Logs/`) | Manual, antes de cada build |
| **4. Prueba de usuario en el visor** | Comodidad, legibilidad, flujo real | Meta Quest | Manual, por build |

### Cómo reproducir

```bash
# Pruebas de la lógica (no requiere Unity ni licencia)
dotnet test tools/PruebasLogica

# Integridad de la base de datos
python tools/validar_base_datos.py
```

En Unity: **Window › General › Test Runner › EditMode › Run All**.

## 2. Resultados

| Conjunto | Casos | Resultado |
|---|---|---|
| `CalculadoraVueltoTests` | 22 (incluye barrido de **5 000 montos**, S/ 0.10 → S/ 500.00) | ✅ todos pasan |
| `EvaluadorTurnoTests` | 21 | ✅ todos pasan |
| `validar_base_datos.py` | 90 productos · 11 categorías | ✅ sin errores |
| `BaseDatosProductosTests` (Unity) | 7 | mismas reglas que el script |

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

## 3. Análisis crítico: supuestos y limitaciones

| Supuesto / limitación | Efecto | Mitigación o trabajo futuro |
|---|---|---|
| Los pesos de la nota (−2 queja, −1 vuelto, −3 abandono, −1 lentitud) fueron fijados por el equipo, no calibrados con cajeros reales | La nota es comparable entre turnos, pero no equivale a una evaluación laboral | Validar los pesos con encargados de tiendas; están centralizados como constantes en `EvaluadorTurno` para ajustarlos fácilmente |
| Umbral de venta lenta fijo en 120 s | Un pedido muy grande puede penalizar injustamente | Escalar el umbral según la cantidad de artículos |
| Si un monto no es múltiplo de S/ 0.10, el desglose descarta el resto (redondeo) | Hoy no ocurre (validado), pero un precio mal cargado daría un vuelto imposible | La CI bloquea esos precios; la caja muestra "(redondeo N cts)" |
| El estado de la venta es **estático** para sobrevivir al cambio día/noche | No hay varias cajas activas a la vez | Suficiente para un solo jugador; para multijugador habría que moverlo a un servicio |
| Las pruebas automáticas cubren la lógica pura, no la interacción VR | Errores de física o de UI solo se detectan con las pruebas del editor o en el visor | Agregar pruebas PlayMode de la máquina de estados de la caja |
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
