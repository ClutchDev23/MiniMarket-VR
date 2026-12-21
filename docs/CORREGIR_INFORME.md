# Corregir el informe final y lo que falta del juego

Guía para Marlon. Tiene tres partes: el informe (secciones 1 a 4 y 7), la animación de los carritos (sección 5) y el video (sección 6).
El informe que se corrige es `docs/entrega/Informe_Final_CajeroXR.docx`.

**Qué se pide en el informe:** que el informe esté redactado en párrafos y no como lista de 1, 2, 3, 4, y que el texto quede
bien alineado en la hoja. Los párrafos ya están escritos abajo: solo hay que copiarlos y pegarlos.

## Antes de empezar

```powershell
git switch entrega-final
```

```powershell
git pull
```

Trabajar siempre en Word, no en Google Docs ni en el navegador. Mientras Marlon edita el Word, nadie más debe
cambiarlo: Git no puede juntar dos versiones de un `.docx`.

## 1. Alineación y formato

Hoy todo el texto está alineado a la izquierda y el borde derecho queda disparejo.

- [ ] **Párrafos:** justificados (`Ctrl + J`), con sangría en la primera línea e interlineado doble. No centrarlos: un párrafo
  largo centrado se lee mal.
- [ ] **Títulos principales** (Resumen, Introducción, Marco teórico, etc.): centrados y en negrita.
- [ ] **Subtítulos:** a la izquierda y en negrita.
- [ ] **Figuras:** centradas. **Tablas:** centradas y dentro de los márgenes.
- [ ] **Número, título y nota de cada tabla o figura:** a la izquierda, como pide APA.
- [ ] **Referencias:** a la izquierda y con sangría francesa. No justificarlas, porque los enlaces largos dejan huecos.
- [ ] **Letra:** Times New Roman 12 en todo el texto.

APA 7 recomienda alinear a la izquierda. Se usa justificado porque así lo pidió el equipo; si el docente exige APA estricto,
dejar los párrafos a la izquierda.

## 2. Pasar las listas a párrafos

Son cinco secciones con 28 puntos numerados. En cada una: borrar la lista completa, pegar el texto y revisar que Word no le ponga
número (si lo pone, `Ctrl + Z` una vez).

### 2.1 Introducción › Objetivos específicos

- [ ] Reemplazar los 5 puntos por:

> El primer objetivo específico es diseñar un entorno inmersivo y cómodo que reproduzca un minimarket con productos, precios en
> soles y clientes autónomos. Sobre ese entorno se busca implementar la venta de principio a fin, en efectivo y con tarjeta, con
> verificación exacta del vuelto, así como una evaluación de 0 a 20 que explique en qué falló la persona.
>
> Además, se propone validar con pruebas automáticas las reglas de cobro y la integridad de los datos. Por último, se busca
> analizar de forma crítica las limitaciones, el impacto y las responsabilidades del proyecto.

### 2.2 Metodología › Procedimiento de validación

- [ ] Reemplazar los 6 puntos por:

> La validación empezó por la lógica del juego. Se aplicaron pruebas unitarias al vuelto, la nota y las estadísticas de
> rendimiento, con el criterio de que todas debían aprobarse. Luego se comparó el vuelto sugerido con el de un método de
> programación dinámica en 5 000 montos, sin aceptar ninguna diferencia. También se revisaron los datos de los 90 productos para
> comprobar que no hubiera códigos inválidos, códigos repetidos ni precios imposibles de pagar.
>
> Después se probó el juego en conjunto, con pruebas de integración sobre la caja real y la tienda cargada en Unity, que también
> debían aprobarse en su totalidad. A esto se sumó un análisis de sensibilidad de los pesos de la nota, para conocer cuánto
> depende la calificación de los supuestos del equipo.
>
> Finalmente, se midió el rendimiento. Para el visor se fijó como criterio alcanzar 72 FPS con menos de 1 % de cuadros tarde. En
> computadora, la medición se usó para comparar configuraciones.

La frase que está antes de la lista ("Se definieron seis comprobaciones…") se queda, pero debe terminar en punto y no en dos puntos.

### 2.3 Conclusiones

- [ ] Reemplazar los 6 puntos por:

> Se desarrolló un simulador que cubre la venta completa, desde el escaneo hasta el vuelto, con un entorno a escala real, clientes
> autónomos y opciones para reducir el mareo. La verificación del vuelto es exacta, porque trabaja con céntimos enteros, y su
> sugerencia fue óptima en los 5 000 montos evaluados.
>
> La evaluación de 0 a 20 explica en qué falló la persona, pero depende de pesos que todavía deben calibrarse. Las pruebas
> automáticas cubren las reglas de cobro, los datos y la venta con la caja real; aun así, jugar siguió siendo necesario para
> encontrar errores de interfaz.
>
> Medir permitió encontrar y corregir dos causas de lentitud. En computadora, el promedio pasó de 40.1 a 123.6 FPS y los cuadros
> que llegan tarde bajaron de 93.80 % a 0.08 %. En el visor Meta Quest, el promedio fue de **[COMPLETAR]** FPS, frente a una meta
> de 72.
>
> En conjunto, el proyecto muestra que la solución es viable en lo técnico. Su efecto en el aprendizaje de los cajeros aún debe
> comprobarse con usuarios.

El dato de **[COMPLETAR]** sale de los archivos del Quest (sección 3).

### 2.4 Recomendaciones

- [ ] Reemplazar los 5 puntos por:

> Antes de usar el simulador con personas, se recomienda repetir la medición de rendimiento en Meta Quest con el protocolo del
> Apéndice B. Con el rendimiento confirmado, conviene realizar una prueba piloto con cajeros nuevos y comparar sus errores antes y
> después de practicar.
>
> También se recomienda acordar los pesos de la nota con encargados de tienda y repetir el análisis de sensibilidad, para que la
> calificación refleje lo que una tienda considera grave. En cuanto a los recursos de terceros, se deben conservar los comprobantes
> de compra y las licencias. Como mejora futura, se puede evaluar una versión en realidad mixta que coloque la caja virtual sobre
> una mesa real.

### 2.5 Apéndice B. Protocolo para medir los FPS en Meta Quest

- [ ] Reemplazar los 6 puntos por:

> Para preparar la medición se activa el modo desarrollador del visor y se instala en Unity el módulo Android Build Support. Luego
> se crea el instalador con la opción Tools > Minimarket > Build Quest APK (medir FPS), se conecta el visor por USB y se instala el
> archivo con adb install.
>
> Con el juego instalado, se juega un turno normal de cinco minutos en el día 1 y otro en el día 6, y cada uno se repite tres
> veces. Al quitarse el visor, la medición se guarda. Después se copian los archivos con adb pull y se registran los resultados en
> la Tabla 15, junto con el modelo del visor.

## 3. Resultados de rendimiento

El informe debe contar lo mismo que la lámina 13 de la exposición final ("Medir nos permitió triplicar los FPS en PC").

| Detalle de la lámina | Dónde está en el informe | Estado |
|---|---|---|
| Gráfico de FPS por segundo, antes y después | Figura 8 | Listo |
| De 40 a 124 FPS, con cuatro clientes | Sección Rendimiento y Tabla 10 | Listo |
| De 94 % a 0.1 % de cuadros tarde | Sección Rendimiento y Tabla 10 | Listo (agregado el 21/12) |
| Dos causas: 6 000 productos y buscar las manos | Sección Rendimiento | Listo |
| Medido también en el Quest | Sección Rendimiento, Conclusiones y Tabla 15 | **Faltan los números** |

El informe afirma que se midió en el Quest, pero la **Tabla 15 está vacía**. Es lo primero que puede preguntar el docente.

- [ ] Copiar los archivos `fps_..._resumen.txt` y `fps_....csv` del visor a `docs/mediciones/`. Usar nombres claros, por ejemplo
  `quest_1_dia1_resumen.txt`.
- [ ] Llenar la Tabla 15 con esos archivos y escribir el modelo del visor.
- [ ] En **Rendimiento**, reemplazar la frase "La medición en el visor Meta Quest se hizo con el medidor del juego." por:

> En el visor Meta Quest **[modelo]** se midió con el mismo medidor, en **[cantidad]** ejecuciones. El promedio fue de **[X]** FPS,
> el 1 % más lento llegó a **[X]** FPS y el **[X]** % de los cuadros llegó tarde. La Tabla 15 muestra el detalle.

- [ ] En `docs/VALIDACION.md`, poner los mismos números donde dice que el detalle "se presenta en la exposición".

Usar solo los números de los archivos. Si no aparecen, escribir en el informe, los PPT y `docs/VALIDACION.md` que falta medir en el visor.

## 4. Datos por confirmar

- [ ] **Efectos de sonido:** `CREDITOS.md` dice que los creó Marlon, pero en Git los subió Hubert el 12/10. Confirmar entre los dos.
- [ ] **Tienda y productos:** ahora dice que se compraron. Que Abner lo confirme y tenga el comprobante a mano.
- [ ] **Fechas de commits:** el informe declara nueve commits de Edward con fecha asignada. Los commits `420c8ff` y `3ac82a8`
  (créditos de música y sonidos) figuran con fecha 13/10, pero están después de otros del 21/12. Si también llevan una fecha
  asignada, declararlo en **Trabajo colaborativo** y en la lámina "Transparencia".

## 5. Animación de mover los carritos

Pedido de Abner. El juego ya tiene una animación de empujar (`Assets/Clientes/Animaciones/NatPush.fbx`), pero no se ve como alguien
que lleva un carrito.

| Qué se ve hoy | Cómo debe verse |
|---|---|
| El cliente camina muy agachado, como si empujara algo pesado | De pie, apenas inclinado hacia adelante |
| Las manos van por debajo del asa | Las dos manos sobre el asa |
| Al detenerse suelta el carrito y queda metido dentro | Sigue detrás del carrito |

**Cambiar la animación**

- [ ] En [Mixamo](https://www.mixamo.com), buscar `cart` o `push` y elegir una en la que la persona camine de pie con los brazos al frente.
- [ ] Descargarla en **FBX for Unity**, **Without Skin** y, si aparece la opción, con **In Place** marcado.
- [ ] Reemplazar `NatPush.fbx` con el mismo nombre y sin borrar su `.meta`.
- [ ] En Unity: **Tools › Minimarket › Clientes › 1 - Configurar personajes y animaciones**.

**Arreglar el carrito al detenerse**

- [ ] En `Assets/Scripts/CarritoCliente.cs`, función `Distancia`: conservar al detenerse la distancia que tenía al caminar y subir el
  mínimo de `0.25f` a cerca de `0.55f`.

**Revisar**

- [ ] En la tienda, con **Tools › Minimarket › Clientes › 3 - Traer un cliente ahora (prueba)**: caminando, girando y en la fila. Mirar
  sobre todo a la niña y a la abuela, y que el carrito no choque con el cliente de adelante.
- [ ] Correr las pruebas de Unity: deben seguir en 13 de 13 (PlayMode) y 55 de 55 (EditMode).

Si queda tiempo: las ruedas no giran, porque el carrito es una sola pieza. Habría que separarlas en Blender. No es urgente.

## 6. Video del juego

Pedido de Abner. Todavía no hay ningún video en el proyecto. Sirve como demostración y como respaldo si el juego falla al exponer.

- [ ] Terminar primero la animación del carrito, para que salga en el video.
- [ ] Grabar de 2 a 3 minutos en horizontal, 1920 × 1080 y con sonido. En el visor se graba con la opción de grabar de la cámara del
  Quest; en PC, con `Windows + Alt + R`.

| Tiempo | Qué mostrar |
|---|---|
| 0:00 – 0:15 | Menú y entrada a la tienda |
| 0:15 – 0:40 | Clientes caminando y empujando sus carritos |
| 0:40 – 1:30 | Una venta completa: escanear, cobrar en efectivo y dar el vuelto |
| 1:30 – 1:50 | El cliente te mira y habla |
| 1:50 – 2:10 | Pago con tarjeta |
| 2:10 – 2:30 | Nota final con el consejo |

- [ ] Subirlo a Google Drive o a YouTube como **No listado**, y probar el enlace desde otra cuenta. No subir el video a GitHub: pesa mucho.
- [ ] Poner el enlace en `README.md` y en el Apéndice D del informe.
- [ ] Llevar una copia en la laptop y en un USB, por si no hay internet.

## 7. Exportar el PDF y subir

El PDF actual (`Informe_Final_CajeroXR.pdf`) salió mal: todas las hojas dicen "1", faltan márgenes y el índice no coincide. Se
exportó desde un navegador.

- [ ] En Word: clic derecho en el índice › **Actualizar campos** › **Actualizar toda la tabla**.
- [ ] **Archivo › Guardar como › PDF**.
- [ ] Abrir el PDF y revisar que las páginas estén numeradas en orden, que el índice coincida, que ninguna tabla o figura se separe de
  su título y que no quede ningún **[COMPLETAR]** ni **[X]**.
- [ ] Buscar en el PDF que no quede ninguna lista de 1, 2, 3, 4.
- [ ] Subir los cambios y abrir un pull request de `entrega-final` a `main`:

```powershell
git add docs README.md CREDITOS.md Assets/Scripts/CarritoCliente.cs Assets/Clientes
```

```powershell
git commit -m "Corrijo el informe y la animacion de los carritos"
```

```powershell
git push
```
