"""Valida Assets/Resources/BaseDatosProductos.json (la base de datos de la caja).

Mismas reglas que BaseDatosProductosTests (Unity), pero sin abrir Unity:
  - moneda "S/" y lista de productos no vacia
  - campos obligatorios llenos
  - precio > 0 y multiplo de S/ 0.10 (se puede pagar con monedas reales)
  - stock >= 0
  - clave y codigo unicos
  - codigo EAN-13 con digito verificador correcto (GS1)

Uso:  python tools/validar_base_datos.py [ruta.json]
Sale con codigo 1 si encuentra errores (lo usa la integracion continua).
"""
import json
import sys
from collections import Counter
from pathlib import Path

RUTA = Path(__file__).resolve().parent.parent / "Assets" / "Resources" / "BaseDatosProductos.json"


def ean13_valido(codigo: str) -> bool:
    if len(codigo) != 13 or not codigo.isdigit():
        return False
    suma = sum(int(codigo[i]) * (1 if i % 2 == 0 else 3) for i in range(12))
    return (10 - suma % 10) % 10 == int(codigo[12])


def validar(datos: dict) -> list[str]:
    errores = []
    if datos.get("moneda") != "S/":
        errores.append(f"moneda deberia ser 'S/', es {datos.get('moneda')!r}")
    productos = datos.get("productos") or []
    if not productos:
        errores.append("no hay productos")
    for p in productos:
        clave = p.get("clave", "?")
        for campo in ("codigo", "clave", "nombre", "categoria"):
            if not str(p.get(campo, "")).strip():
                errores.append(f"{clave}: falta '{campo}'")
        cent = round(float(p.get("precio", 0)) * 100)
        if cent <= 0:
            errores.append(f"{clave}: precio invalido {p.get('precio')}")
        elif cent % 10:
            errores.append(f"{clave}: S/ {p['precio']} no se puede pagar con monedas (minimo S/ 0.10)")
        if int(p.get("stock", 0)) < 0:
            errores.append(f"{clave}: stock negativo")
        if not ean13_valido(str(p.get("codigo", ""))):
            errores.append(f"{clave}: codigo EAN-13 invalido {p.get('codigo')!r}")
    for campo, normal in (("clave", lambda v: v.strip().lower()), ("codigo", str)):
        rep = [v for v, n in Counter(normal(str(p.get(campo, ""))) for p in productos).items() if n > 1]
        if rep:
            errores.append(f"{campo} repetido: {', '.join(rep)}")
    return errores


def main() -> int:
    ruta = Path(sys.argv[1]) if len(sys.argv) > 1 else RUTA
    datos = json.loads(ruta.read_text(encoding="utf-8-sig"))
    errores = validar(datos)
    productos = datos.get("productos") or []
    if errores:
        print(f"[X] {len(errores)} error(es) en {ruta.name}:")
        for e in errores:
            print("   -", e)
        return 1
    categorias = Counter(p["categoria"] for p in productos)
    print(f"[OK] {ruta.name}: {len(productos)} productos validos en {len(categorias)} categorias")
    for cat, n in sorted(categorias.items()):
        print(f"     {cat:<12} {n:>3}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
