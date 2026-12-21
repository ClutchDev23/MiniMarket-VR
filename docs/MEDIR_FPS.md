# Cómo medir los FPS

El juego trae un medidor (`MedidorFPS`). Descarta los primeros 10 segundos, que son de carga,
y guarda dos archivos: `fps_FECHA.csv` (una fila por segundo) y `fps_FECHA_resumen.txt`.

## Qué se mide y qué se espera

| Dato | Para qué sirve | Valor esperado en Quest |
|---|---|---|
| FPS promedio | Fluidez general | 72 (Meta exige 60 como mínimo) |
| FPS del 1 % más lento | Tirones, que son los que marean | Cerca de 72, nunca bajo 60 |
| Cuadros tarde | Cuadros que perdieron un refresco | Menos de 1 % |
| Triángulos por cuadro | Carga de la GPU | Menos de 1.5 M en Quest 3 y 750 mil en Quest 2 |

Fuentes: [requisito VRC.Quest.Performance.1](https://developers.meta.com/horizon/resources/vrc-quest-performance-1/)
y [comparación de visores](https://developers.meta.com/vr/resources/device-optimization-comparison/) de Meta.

## En el Meta Quest

**Hace falta:** el visor, un cable USB-C de datos, el modo desarrollador activado en la app
Meta Horizon del celular y, en Unity Hub, el módulo **Android Build Support** (con OpenJDK y
SDK/NDK) instalado en la versión del editor.

1. En Unity: **Tools › Minimarket › Build Quest APK (medir FPS)**.
2. Conectar el visor, aceptar la depuración USB dentro del visor e instalar:
   `adb install -r Builds/Quest/MiniMarketVR.apk`
3. Entrar a la tienda y jugar un turno normal de 5 minutos. No hay que apretar nada.
4. Quitarse el visor. Con eso se guarda la medición.
5. Copiar los archivos a la PC:
   `adb pull /sdcard/Android/data/com.abner.minimarketvr/files/ mediciones`

Repetir **tres veces** y anotar el modelo de visor. Conviene hacerlo en el día 1 (2 clientes)
y en el día 6 (6 clientes), que es el caso más pesado.

El APK para medir es el mismo juego; para entregar, usar **Build Quest APK**, que no mide.

## En la PC

- Jugando: **F3** empieza y **F3** termina.
- Automático, 60 segundos dando una vuelta completa, con 4 clientes y sin límite de FPS:

```powershell
.\Builds\PC\CajeroXR.exe -medirfps
```

Agregar `-opti` para activar las optimizaciones del Quest, o `-sincercanos` para apagar
`ProductosCercanos`, y comparar. El ejecutable se crea con
**Tools › Minimarket › Build PC**. Los archivos quedan en
`%USERPROFILE%\AppData\LocalLow\DefaultCompany\Intento 0_2`.

Las mediciones hechas están en [mediciones/](mediciones) y se explican en [VALIDACION.md](VALIDACION.md).

**El resultado de la PC no reemplaza al del visor:** la GPU es distinta y el visor dibuja la
escena para cada ojo. La medición en el visor Meta Quest se realizó con este protocolo en tres
ejecuciones. Los archivos numéricos de esas ejecuciones no están en el repositorio; el
cumplimiento de la meta en el visor se registra en la Tabla 15 del informe.
