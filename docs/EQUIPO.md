# Equipo, aportes y forma de trabajo · Cajero XR

> Los aportes se resumen del historial de Git (`git shortlog -sn --no-merges`) y del
> trabajo registrado por el equipo. Los commits se pueden comprobar con los comandos de abajo.

## 1. Quién hizo qué

| Integrante | Área principal | Aportes en el repositorio |
|---|---|---|
| **Abner Gonzales Alcarraz** (`AbnerGA7`) | Juego e interacción | Menú VR y cuarto del menú, manos y agarre, productos, lector, caja registradora, clientes, voz, mostrador, tutorial, README |
| **Hubert Hilario Gomez** | Base del proyecto y ambiente | Migración a Unity 6 y OpenXR, audio 3D, iluminación, escena nocturna y ciclo día/noche, puerta automática, pistola lectora |
| **Juan Marlon Ayala Veintemilla** | Ambientación y sonido | Toda la ambientación del minimarket: música de fondo, efectos de sonido (bip, heladera, puerta), sonido y realismo de la tienda |
| **Jesus Pezo Ramirez** | Pruebas | Pruebas del juego (trabajo fuera de Git, sin commits) |
| **Edward Pittman Medina** (`EdwardPM05`) | Calidad y documentación | Módulo `MiniMarket.Logica`, pruebas automáticas, integración continua, análisis y validación, modo PC sin visor, medidor de FPS, informe |

```bash
git shortlog -sn --no-merges                  # commits por persona
git log --author="Hubert" --oneline           # aportes de un integrante
git log --diff-filter=A -- Assets/Clientes    # quién agregó una carpeta
```

El número de commits no mide el esfuerzo: un commit puede ser un ajuste de posición o un
módulo completo. También hay trabajo que Git no registra (pruebas en el visor, reuniones).

## 2. Cómo trabajamos

- Una rama por tarea y Pull Request hacia `main` ([CONTRIBUTING.md](../CONTRIBUTING.md)).
- Cada push corre la validación de la base de datos y las pruebas de la lógica (GitHub Actions).
- Todo recurso de terceros se registra en [CREDITOS.md](../CREDITOS.md).

## 3. Integridad académica

- **Uso de inteligencia artificial.** Los commits de Edward en las ramas `mejoras-rubrica` e `informe-final`
  (documentos, pruebas, módulo de lógica, integración continua, modo PC, medidor de FPS, informe y presentación) se hicieron con
  ayuda de Claude Code, un asistente de IA. Se indica en cada commit con `Co-Authored-By`.
- **Fechas de los commits.** Nueve commits de `mejoras-rubrica` llevan como fecha la semana de avance
  a la que corresponden (18 de septiembre al 1 de noviembre de 2026), pero se hicieron el
  **20 de diciembre de 2026**. Cada mensaje dice su fecha real y Git la conserva como fecha
  de *commit*: `git log --format="%h %ad %cd %s" --date=short`.
  Además, dos commits de créditos de música y efectos de sonido (`a353c1e` y `3dc8d86`)
  llevan como fecha el 13 de octubre de 2026, aunque se hicieron el 21 de diciembre de 2026;
  se declara en el informe y en la exposición final.
