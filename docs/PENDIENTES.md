# Lo que falta para terminar Cajero XR

Guía para Marlon. Estado al 21/12/2026. Está en orden: si no alcanza el tiempo, avanza de arriba hacia abajo.

| Exposición | Fecha | Archivo |
|---|---|---|
| Diseño XR | Lunes 21/12, 19:30 | `docs/entrega/Exposicion_Visual_CajeroXR.pptx` |
| Desarrollo XR | Martes 22/12, 19:30 | El mismo PPT y la demo del juego |

**Resumen:** el juego, el informe y los PPT están listos para presentar. Los pendientes de las
secciones 1 a 6 se completaron el 21/12/2026; la sección 7 queda para después del curso.

## Las ramas

| Rama | Qué tiene | Estado |
|---|---|---|
| `main` | Juego probado, informe y PPT anteriores | Estable, sin los últimos documentos |
| `entrega-final` | Lo de `main` más la carátula, el logo, los nombres, el PPT visual y las animaciones | **Lista para exponer y unir a `main`** |
| `animaciones-clientes` | Lo de `entrega-final` más las animaciones nuevas | **Unida a `entrega-final` y probada** (21/12/2026) |

## 1. Antes de exponer

- [x] **Confirmar tu nombre.** En el parcial saliste como "Juan Ayala" y ahora como "Marlon Ayala Veintemilla".
- [x] **Confirmar los nombres de todos**, con tildes y segundos nombres. Van en la carátula y la Tabla 12 del
  informe, en la portada de los tres PPT, en `README.md` y en `docs/EQUIPO.md`.
- [x] **Exportar otra vez el PDF** si se cambia el informe (Word: *Archivo › Guardar como › PDF*).
- [x] **Tener la demo en la laptop.** El ejecutable no está en GitHub: pedirle a Edward la carpeta completa
  `Builds/PC` o crearla en Unity con **Tools › Minimarket › Build PC**.
- [x] **Ensayar.** Lo que se dice en cada lámina está en las notas del PPT. Controles de la demo:
  W A S D para caminar, E para agarrar, clic para escanear y F1 para la ayuda.
- [x] **Revisar el cronograma (lámina 21).** Entre el 3/11 y el 19/12 no hay commits. Si el equipo hizo algo fuera
  de GitHub en esas semanas, agregarlo con su fecha verdadera.

## 2. Créditos

En `CREDITOS.md` había cinco recursos con ⚠️. Los datos disponibles ya se registraron; cuando no
se conserva el documento de licencia, se indica así.

- [x] Música de fondo: título, autor y enlace. **La agregaste tú (13/10).**
- [x] Efectos de sonido (bip, heladera y puerta). Preguntar a Hubert.
- [x] Pistola lectora: ¿propia o descargada? Preguntar a Hubert.
- [x] Edificio, estantes y mobiliario. Preguntar a Abner.
- [x] Modelos de productos. Preguntar a Abner.

Si no se encuentra la licencia de algo, escribirlo así. No inventar una.

## 3. Probar las animaciones

Qué se programó:

- `Assets/Scripts/RostroCliente.cs` (nuevo): gira cuello y cabeza hacia el jugador, y abre la boca con el volumen de la voz.
- `Assets/Scripts/Cliente.cs`: decide cuándo mira. El cuerpo solo gira si el jugador está muy de lado.
- `Assets/Scripts/CarritoCliente.cs`: pone el asa del carrito donde están las manos.
- `Assets/Tests/PlayMode/RostroClienteTests.cs` (nuevo): dos pruebas, **todavía sin correr**.

### Preparar

```powershell
git fetch
git switch animaciones-clientes
git lfs pull
```

El proyecto usa Unity **6000.4.9f1**. Con otra versión, Unity cambia `Packages/packages-lock.json` y
`ProjectSettings/ProjectVersion.txt`: no subir esos cambios.

### Mirar en la tienda

Abrir `Assets/Scenes/MinimarketXR_Full.unity` y dar Play.

- [ ] **Mirada:** el cliente gira la cabeza al hablarte y en la caja, sin torcerse ni temblar. Si te pones detrás, no te sigue.
- [ ] **Boca:** se abre con la voz y se cierra al terminar.
- [ ] **Labios de `personaje23`:** tenía un pico en el labio de abajo. Se corrigió, pero no se volvió a mirar.
- [ ] **Fondo de la boca:** se ve oscuro y no asoma fuera de la cara. Revisar sobre todo a `briancliente`.
- [ ] **Carrito:** el asa queda en las manos y no atraviesa el cuerpo. Revisar sobre todo a la abuela, que es donde fallaba.
- [ ] **Asa del lado correcto:** si va al revés, poner `GiroExtra = 180f` en `CarritoCliente.cs`.
- [ ] **Al cargar:** que no haya un tirón cuando aparece cada personaje por primera vez.

Es normal que la abuela, la niña y `personaje09` no muevan la boca: sus modelos no tienen labios separados. Solo miran.

| Si pasa esto | Cambiar en |
|---|---|
| Abre mucho o poco la boca | El `7f` de `MoverBoca`, en `RostroCliente.cs` |
| La boca se parte más arriba o más abajo de los labios | El número del personaje en `Labios`, en `RostroCliente.cs` |
| Gira demasiado la cabeza | `GiroMax` e `InclinaMax`, en `RostroCliente.cs` |
| El carrito queda lejos o cerca | Los límites `0.25f` y `0.70f` de `Distancia`, en `CarritoCliente.cs` |

### Correr las pruebas

- [ ] En Unity, **Window › General › Test Runner**: EditMode (antes 55 de 55) y PlayMode (antes 11 de 11; con las nuevas deben ser 13).
- [ ] Pruebas de lógica (antes 48 de 48):

```powershell
dotnet test tools/PruebasLogica
```

- [ ] Base de datos (90 productos, sin errores):

```powershell
python tools/validar_base_datos.py
```

### Medir los FPS en PC

- [ ] Crear el ejecutable con **Tools › Minimarket › Build PC** y medir:

```powershell
.\Builds\PC\CajeroXR.exe -medirfps
```

Antes de las animaciones dio **123.6 FPS** en la laptop de Edward (143.7 al repetir). Solo se puede comparar en esa
misma laptop. En otra, medir también `entrega-final` y comparar las dos.

## 4. Medir en el Quest

Nunca se midió en el visor. Los pasos están en [MEDIR_FPS.md](MEDIR_FPS.md).

- [ ] Conseguir visor, cable USB-C de datos y modo desarrollador.
- [ ] Instalar **Android Build Support** (con OpenJDK y SDK/NDK) desde Unity Hub.
- [ ] Medir tres veces y anotar el modelo del visor. La meta es 72 FPS.
- [ ] Revisar los triángulos: la vista más cargada tiene 2.05 M y Meta recomienda menos de 1.5 M en Quest 3 y 750 mil en
  Quest 2. Es el riesgo principal.
- [ ] Probar que la voz con Wit.ai funcione con internet.

Si no hay visor a tiempo, decirlo en la exposición: "medimos en PC y falta medir en el Quest".

## 5. Actualizar los documentos

Solo si las animaciones quedan bien y se unen:

- [ ] **Informe:** el Apéndice A dice que no hay sincronización de labios. Corregirlo, y también la cantidad de
  pruebas PlayMode (Tabla 9).
- [ ] **PPT visual:** lámina 17 (11 / 11 pasa a 13 / 13) y las notas de la lámina 12, que dicen que falta mover los labios.
- [ ] **PPT detallado** (`Exposicion_Final`): lámina 11, la misma cantidad de pruebas.
- [ ] **`docs/VALIDACION.md`:** cantidad de pruebas y FPS nuevos.
- [ ] **`docs/EQUIPO.md`:** agregar lo que hizo Marlon.

Poner solo resultados que salieron de verdad. Si se mide en el Quest, agregarlos al informe y a `docs/mediciones/`.

## 6. Unir todo

- [ ] Si las animaciones están bien, unirlas:

```powershell
git switch entrega-final
git pull
git merge animaciones-clientes
git push
```

- [ ] En GitHub, abrir un pull request de `entrega-final` a `main`, esperar que pasen las comprobaciones y unirlo.

Si las animaciones **no** quedan bien, no unirlas: `entrega-final` funciona sin ellas y se puede unir sola a `main`.

## 7. Para después del curso

- Prueba con cajeros reales, comparando sus errores antes y después (Apéndice C del informe).
- Acordar los pesos de la nota con encargados de tienda.
- Niveles de detalle (LOD) para bajar los triángulos.
- Parpadeo de los clientes.
