"""Genera las gráficas en blanco y negro a partir del CSV del banco de pruebas.

Uso: python3 graficas.py <resultados.csv> <carpeta_salida>
"""
import csv
import math
import sys
from collections import defaultdict
from pathlib import Path

import matplotlib

matplotlib.use("Agg")
import matplotlib.pyplot as plt  # noqa: E402
from matplotlib.ticker import FuncFormatter  # noqa: E402

plt.rcParams.update({
    "font.family": "Liberation Sans",
    "font.size": 9,
    "axes.edgecolor": "black",
    "axes.labelcolor": "black",
    "xtick.color": "black",
    "ytick.color": "black",
    "text.color": "black",
    "axes.linewidth": 0.6,
    "grid.color": "black",
    "grid.linewidth": 0.3,
    "grid.alpha": 0.35,
    "legend.frameon": True,
    "legend.edgecolor": "black",
    "legend.fancybox": False,
    "savefig.dpi": 300,
})

ESTILOS = {
    "Burbuja": dict(linestyle="-", marker="o", markerfacecolor="black"),
    "Quicksort (pivote último)": dict(linestyle="--", marker="s", markerfacecolor="white"),
    "Quicksort (mediana de 3)": dict(linestyle="-.", marker="^", markerfacecolor="black"),
    "ShellSort": dict(linestyle=":", marker="D", markerfacecolor="white"),
    "Radix LSD": dict(linestyle="-", marker="x", markerfacecolor="black"),
    "Intercalación": dict(linestyle="--", marker="v", markerfacecolor="black"),
    "Mezcla Directa": dict(linestyle="-.", marker="*", markerfacecolor="white"),
    "Mezcla Natural": dict(linestyle=":", marker="P", markerfacecolor="black"),
}
ORDEN = list(ESTILOS)


def leer(ruta):
    datos = defaultdict(dict)
    with open(ruta, encoding="utf-8-sig") as archivo:
        for fila in csv.DictReader(archivo):
            clave = (fila["algoritmo"], fila["condicion"])
            datos[clave][int(fila["tamano"])] = fila
    return datos


def formato_miles(valor, _):
    return f"{int(valor):,}".replace(",", " ")


def grafica_por_condicion(datos, condicion, campo, etiqueta_y, salida):
    figura, ejes = plt.subplots(figsize=(6.3, 3.9))
    for algoritmo in ORDEN:
        serie = datos.get((algoritmo, condicion))
        if not serie:
            continue
        tamanos = sorted(serie)
        valores = [max(float(serie[t][campo]), 1e-3) for t in tamanos]
        ejes.plot(tamanos, valores, color="black", linewidth=1.0, markersize=5,
                  markeredgecolor="black", markeredgewidth=0.8, label=algoritmo,
                  **ESTILOS[algoritmo])
    ejes.set_yscale("log")
    ejes.set_xlabel("Número de registros (n)")
    ejes.set_ylabel(etiqueta_y)
    ejes.xaxis.set_major_formatter(FuncFormatter(formato_miles))
    ejes.set_xticks([10_000, 50_000, 100_000])
    ejes.grid(True, which="major")
    ejes.legend(loc="center left", bbox_to_anchor=(1.01, 0.5), fontsize=8)
    figura.tight_layout()
    figura.savefig(salida)
    plt.close(figura)


def grafica_crecimiento_comparaciones(datos, salida):
    """Comparaciones con datos aleatorios contra las curvas de referencia n² y n log n."""
    figura, ejes = plt.subplots(figsize=(6.3, 3.9))
    for algoritmo in ORDEN:
        serie = datos.get((algoritmo, "Aleatorio"))
        tamanos = sorted(serie)
        valores = [int(serie[t]["comparaciones"]) for t in tamanos]
        ejes.plot(tamanos, valores, color="black", linewidth=1.0, markersize=5,
                  markeredgecolor="black", markeredgewidth=0.8, label=algoritmo,
                  **ESTILOS[algoritmo])
    referencia = [10_000, 50_000, 100_000]
    ejes.set_xscale("log")
    ejes.set_yscale("log")
    ejes.set_xlabel("Número de registros (n), escala logarítmica")
    ejes.set_ylabel("Comparaciones (escala logarítmica)")
    ejes.set_xticks(referencia)
    ejes.xaxis.set_major_formatter(FuncFormatter(formato_miles))
    ejes.grid(True, which="major")
    ejes.legend(loc="center left", bbox_to_anchor=(1.01, 0.5), fontsize=8)
    figura.tight_layout()
    figura.savefig(salida)
    plt.close(figura)


def grafica_teorica(salida):
    """Curvas teóricas de crecimiento para el documento comparativo."""
    figura, ejes = plt.subplots(figsize=(6.0, 3.4))
    n = [2 ** k for k in range(4, 18)]
    curvas = [
        ("n (lineal: Radix con d fijo, mejor caso de Burbuja y Mezcla Natural)", [x for x in n], "-", "o"),
        ("n·log2(n) (Quicksort promedio, mezclas)", [x * math.log2(x) for x in n], "--", "s"),
        ("n^1.5 (peor caso de Shell con Knuth)", [x ** 1.5 for x in n], "-.", "^"),
        ("n² (Burbuja, peor caso de Quicksort)", [x * x for x in n], ":", "D"),
    ]
    for etiqueta, valores, estilo, marcador in curvas:
        ejes.plot(n, valores, color="black", linestyle=estilo, marker=marcador, markersize=3.5,
                  markerfacecolor="white", linewidth=1.0, label=etiqueta)
    ejes.set_xscale("log", base=2)
    ejes.set_yscale("log")
    ejes.set_xlabel("n (escala logarítmica base 2)")
    ejes.set_ylabel("Operaciones (escala logarítmica)")
    ejes.grid(True, which="major")
    ejes.legend(loc="lower right", fontsize=7.5)
    figura.tight_layout()
    figura.savefig(salida)
    plt.close(figura)


def main():
    ruta_csv = Path(sys.argv[1])
    carpeta = Path(sys.argv[2])
    carpeta.mkdir(parents=True, exist_ok=True)
    datos = leer(ruta_csv)
    for condicion, sufijo in [("Aleatorio", "aleatorio"), ("Ordenado", "ordenado"), ("Inverso", "inverso")]:
        grafica_por_condicion(datos, condicion, "tiempo_cpu_ms", "Tiempo de CPU (ms, escala logarítmica)",
                              carpeta / f"cpu-{sufijo}.pdf")
    grafica_crecimiento_comparaciones(datos, carpeta / "comparaciones-aleatorio.pdf")
    grafica_teorica(carpeta / "crecimiento-teorico.pdf")
    print("Gráficas generadas en", carpeta)


if __name__ == "__main__":
    main()
