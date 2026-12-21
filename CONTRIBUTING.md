# Cómo contribuir

Guía de trabajo del equipo para que todos sigamos el mismo flujo y el historial de Git
refleje quién hizo qué.

## Flujo de trabajo

1. Actualiza `main`: `git pull`.
2. Crea una rama por tarea: `git switch -c <tipo>/<descripcion-corta>`
   (ej. `feature/pago-yape`, `fix/vuelto-redondeo`, `docs/manual-usuario`).
3. Haz commits pequeños, cada uno con un solo cambio.
4. Antes de subir, corre las validaciones (abajo).
5. Sube la rama y abre un **Pull Request** hacia `main`; otro integrante lo revisa antes de unirlo.

## Mensajes de commit

En español, en primera persona y en presente, diciendo **qué** cambia y, si no es obvio, **por qué**:

```
Corrijo que los clientes se iban a otra caja: ahora usan la caja abierta
Agrego pruebas EditMode del vuelto y la nota del turno
```

- Una línea de título de máximo ~72 caracteres; detalles en el cuerpo si hacen falta.
- No mezcles en un commit cambios de escena, de código y de documentación sin relación.

## Antes de subir cambios

```bash
dotnet test tools/PruebasLogica          # lógica de vuelto y nota
python tools/validar_base_datos.py       # base de datos de productos
```

En Unity: **Window › General › Test Runner**, pestañas **EditMode** y **PlayMode › Run All**.
GitHub Actions corre los dos comandos de arriba en cada push (pestaña **Actions**).

## Reglas del proyecto

- **Dinero siempre en céntimos (`int`)**, nunca en `float`.
- La lógica que se pueda probar sin Unity va en `Assets/Scripts/Logica` (sin `using UnityEngine`) y lleva su prueba en `Assets/Tests/EditMode`.
- Precios nuevos: múltiplos de S/ 0.10 y código EAN-13 válido (la CI lo revisa).
- Sube siempre los `.meta` junto con su archivo.
- Assets pesados (modelos, texturas, audio) van por **Git LFS**.
- Nunca subas tokens ni claves (por ejemplo `Assets/Resources/wit_token.txt`).
- Si agregas un recurso de terceros, regístralo en [CREDITOS.md](CREDITOS.md) con su fuente y licencia.
