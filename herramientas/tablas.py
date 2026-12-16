"""Genera fragmentos de tablas LaTeX a partir del CSV del banco, para no copiar números a mano.

Uso: python3 tablas.py <resultados.csv> <carpeta_salida>
"""
import csv
import math
import sys
from pathlib import Path

ORDEN = ["Burbuja", "Quicksort (pivote último)", "Quicksort (mediana de 3)", "ShellSort", "Radix LSD",
         "Intercalación", "Mezcla Directa", "Mezcla Natural"]
CONDICIONES = ["Aleatorio", "Ordenado", "Inverso"]
TAMANOS = [10_000, 50_000, 100_000]


def miles(valor, decimales=0):
    texto = f"{valor:,.{decimales}f}"
    return texto.replace(",", "\\,")


def leer(ruta):
    datos = {}
    with open(ruta, encoding="utf-8-sig") as archivo:
        for fila in csv.DictReader(archivo):
            datos[(fila["algoritmo"], fila["condicion"], int(fila["tamano"]))] = fila
    return datos


def cpu(datos, algoritmo, condicion, tamano):
    return float(datos[(algoritmo, condicion, tamano)]["tiempo_cpu_ms"])


def tabla_cpu(datos, condicion):
    lineas = []
    for algoritmo in ORDEN:
        tiempos = [cpu(datos, algoritmo, condicion, n) for n in TAMANOS]
        razon = tiempos[2] / tiempos[1] if tiempos[1] > 0 else float("nan")
        celdas = [miles(t, 3) for t in tiempos] + [f"{razon:.2f}"]
        lineas.append(f"{algoritmo} & " + " & ".join(celdas) + r" \\ \hline")
    return "\n".join(lineas)


def tabla_resumen_100k(datos):
    lineas = []
    for algoritmo in ORDEN:
        celdas = [miles(cpu(datos, algoritmo, c, 100_000), 2) for c in CONDICIONES]
        lineas.append(f"{algoritmo} & " + " & ".join(celdas) + r" \\ \hline")
    return "\n".join(lineas)


def tabla_comparaciones(datos):
    n = 100_000
    lineas = []
    for algoritmo in ORDEN:
        valores = [int(datos[(algoritmo, c, n)]["comparaciones"]) for c in CONDICIONES]
        normalizado = valores[0] / (n * math.log2(n))
        celdas = [miles(v) for v in valores] + [f"{normalizado:.3f}"]
        lineas.append(f"{algoritmo} & " + " & ".join(celdas) + r" \\ \hline")
    return "\n".join(lineas)


def tabla_movimientos(datos):
    n = 100_000
    lineas = []
    for algoritmo in ORDEN:
        valores = [int(datos[(algoritmo, c, n)]["movimientos"]) for c in CONDICIONES]
        pasadas = [int(datos[(algoritmo, c, n)]["pasadas"]) for c in CONDICIONES]
        celdas = [miles(v) for v in valores] + [" / ".join(miles(p) for p in pasadas)]
        lineas.append(f"{algoritmo} & " + " & ".join(celdas) + r" \\ \hline")
    return "\n".join(lineas)


def tabla_cpu_contra_real(datos):
    n = 100_000
    lineas = []
    for algoritmo in ORDEN:
        fila = datos[(algoritmo, "Aleatorio", n)]
        tiempo_cpu = float(fila["tiempo_cpu_ms"])
        tiempo_real = float(fila["tiempo_real_ms"])
        diferencia = (tiempo_real - tiempo_cpu) / tiempo_real * 100
        celdas = [miles(tiempo_cpu, 3), miles(tiempo_real, 3), f"{diferencia:.1f}\\,\\%", fila["ejecuciones"]]
        lineas.append(f"{algoritmo} & " + " & ".join(celdas) + r" \\ \hline")
    return "\n".join(lineas)


def main():
    datos = leer(Path(sys.argv[1]))
    salida = Path(sys.argv[2])
    salida.mkdir(parents=True, exist_ok=True)
    for condicion in CONDICIONES:
        (salida / f"tabla-cpu-{condicion.lower()}.tex").write_text(tabla_cpu(datos, condicion), encoding="utf-8")
    (salida / "tabla-resumen-100k.tex").write_text(tabla_resumen_100k(datos), encoding="utf-8")
    (salida / "tabla-comparaciones-100k.tex").write_text(tabla_comparaciones(datos), encoding="utf-8")
    (salida / "tabla-movimientos-100k.tex").write_text(tabla_movimientos(datos), encoding="utf-8")
    (salida / "tabla-cpu-contra-real.tex").write_text(tabla_cpu_contra_real(datos), encoding="utf-8")
    print("Tablas generadas en", salida)


if __name__ == "__main__":
    main()
