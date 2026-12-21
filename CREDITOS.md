# Créditos y recursos de terceros

Cajero XR usa recursos creados por otras personas. Aquí se citan con su fuente y licencia
para respetar la integridad académica. El código propio del equipo está bajo la licencia
MIT (ver [LICENSE](LICENSE)); **los recursos de esta lista conservan su propia licencia**.

> Los recursos comprados o de terceros sin documento de licencia en el repositorio se
> indican así; no se inventa una licencia. Ver el historial con
> `git log --diff-filter=A -- <carpeta>`.

## Motor y paquetes

| Recurso | Uso | Licencia |
|---|---|---|
| Unity 6 · URP · XR Interaction Toolkit · XR Hands · Input System · Test Framework | Motor, render, interacción VR y pruebas | Unity Companion License / Unity Terms of Service |
| OpenXR (Khronos Group) | Estándar de comunicación con el visor | Apache 2.0 (especificación y loader) |
| TextMesh Pro · fuente Liberation Sans | Textos | SIL Open Font License 1.1 (`Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt`) |
| Plantilla `.gitattributes` para Unity | Configuración de Git LFS | MIT · github.com/gitattributes/gitattributes |

## Modelos, animaciones e imágenes

| Recurso | Carpeta | Fuente | Licencia |
|---|---|---|---|
| Personajes y animaciones de los clientes | `Assets/Clientes` | Mixamo (Adobe) · mixamo.com | Libres de regalías para proyectos personales y comerciales (términos de Adobe); no se redistribuyen como archivos sueltos |
| Imágenes de billetes y monedas del Sol | `Assets/Resources/Soles` | Banco Central de Reserva del Perú (BCRP) · bcrp.gob.pe | Imágenes públicas del BCRP; se reproducen solo con fines educativos y siempre con la marca **MUESTRA** (revisar las normas del BCRP sobre reproducción de billetes) |
| Edificio, estantes y mobiliario | `Assets/SuperMarket` | *Supermarket Props 3D Models Collection* (así figura en el README). Asset comprado con licencia; lo agregó Abner Gonzales, 10/10/2026. El comprobante de compra no está en el repositorio. | Licencia comercial del asset comprado (documento no disponible en el repositorio) |
| Modelos y texturas de productos | `Assets/Productos` | Archivo *Super market Models*, exportado desde Blender. Asset comprado; lo agregó Abner Gonzales, 17/10/2026. No se conserva el documento de licencia en el repositorio. | Licencia del asset comprado (documento no disponible) |
| Pistola lectora de códigos | `Assets/pistolitaLectoraDeCodigoXD` | `base.fbx`, exportado desde Blender 4.3. Es un asset externo (no propio); lo agregó Hubert Hilario, 19/10/2026. No se conserva el enlace ni la licencia. | No disponible en el repositorio |
| Cuarto del menú (sprites) | `Assets/MenuRoom/Sprites` | Generados por código por el equipo (`Assets/Editor/MenuBuilder.cs`) | MIT |

## Audio y voz

| Recurso | Carpeta | Fuente | Licencia |
|---|---|---|---|
| Música de fondo | `musica/`, `Assets/Audio/Musica_de-Supermercado.mp3` (el mismo archivo) | La agregó Juan Marlon Ayala Veintemilla. El commit de crédito (`a353c1e`) lleva fecha asignada del 13/10/2026 y se creó el 21/12/2026. El archivo no incluye título ni autor en sus metadatos y no se conserva el enlace de la fuente. | No disponible en el repositorio |
| Efectos: bip, heladera y puerta | `Assets/Audio/*.wav` | Efectos creados por Juan Marlon Ayala Veintemilla; los archivos los subió Hubert Hilario el 12/10/2026. El commit de crédito (`3dc8d86`) lleva fecha asignada del 13/10/2026 y se creó el 21/12/2026. | MIT (trabajo propio del equipo) |
| Sonidos procedurales (monedas, cajón, impresora) | `SonidosProcedurales.cs` | Generados por código por el equipo | MIT |
| Voces de los clientes | `Assets/Resources/Voces` | Grabadas con la voz en español de Windows (*Tools › Minimarket › Clientes › Grabar voces*) | Según los términos de Microsoft para voces del sistema |
| Reconocimiento de voz en Quest | `VozWit.cs` | Wit.ai (Meta) · wit.ai | Términos de servicio de Wit.ai |

> **Fechas asignadas.** Los commits de créditos de música (`a353c1e`) y de efectos de sonido
> (`3dc8d86`) llevan como fecha el 13/10/2026, aunque se crearon el 21/12/2026. Se declara en
> el informe y en la lámina de transparencia de la exposición final.
