"""Sensibilidad de la nota del turno a los pesos elegidos por el equipo.

Los pesos (queja 2, vuelto 1, abandono 3, lentitud 1) son un supuesto. Este script mide
cuanto cambiaria la calificacion si cada peso subiera o bajara un punto, probando las 256
combinaciones de 0 a 3 fallas de cada tipo.

Uso: python tools/analisis_sensibilidad.py
Los pesos base deben coincidir con Assets/Scripts/Logica/EvaluadorTurno.cs (se comprueba).
"""
import itertools
import pathlib
import re
import sys

FUENTE = pathlib.Path(__file__).parent.parent / "Assets/Scripts/Logica/EvaluadorTurno.cs"
NOMBRES = ["CostoQueja", "CostoErrorVuelto", "CostoAbandono", "CostoVentaLenta"]


def leer_pesos():
    codigo = FUENTE.read_text(encoding="utf-8")
    pesos = []
    for nombre in NOMBRES:
        m = re.search(rf"const int {nombre} = (\d+);", codigo)
        if not m:
            sys.exit(f"No encuentro {nombre} en {FUENTE}")
        pesos.append(int(m.group(1)))
    return tuple(pesos)


def nota(fallas, pesos):
    return max(0, 20 - sum(f * p for f, p in zip(fallas, pesos)))


def calificacion(n):
    return "Excelente" if n >= 18 else "Bien" if n >= 14 else "Regular" if n >= 11 else "Practicar"


def main():
    base = leer_pesos()
    casos = list(itertools.product(range(4), repeat=4))
    print(f"Pesos actuales (queja, vuelto, abandono, lentitud): {base}  ·  {len(casos)} turnos posibles\n")
    print(f"{'Cambio':<24}{'Cambia la calificacion':>24}{'Diferencia media':>20}")
    for i, nombre in enumerate(NOMBRES):
        for delta in (-1, 1):
            if base[i] + delta <= 0:
                continue        # un peso 0 dejaria de medir esa falla
            otros = list(base)
            otros[i] += delta
            cambian = sum(calificacion(nota(c, otros)) != calificacion(nota(c, base)) for c in casos)
            dif = sum(abs(nota(c, otros) - nota(c, base)) for c in casos) / len(casos)
            print(f"{nombre + ' ' + str(base[i]) + ' -> ' + str(otros[i]):<24}"
                  f"{cambian:>12} ({100 * cambian / len(casos):4.1f} %){dif:>17.2f}")


if __name__ == "__main__":
    main()
