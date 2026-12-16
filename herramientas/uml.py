"""Genera los diagramas UML (Graphviz) en negro, divididos por paquete para que sean legibles.

Uso: python3 uml.py <carpeta_salida>
"""
import subprocess
import sys
from html import escape
from pathlib import Path

FUENTE = "Liberation Sans"


def clase(nombre, atributos=(), metodos=(), estereotipo=None, abstracta=False):
    filas = []
    titulo = escape(nombre)
    if abstracta:
        titulo = f"<I>{titulo}</I>"
    cabecera = f"<B>{titulo}</B>"
    if estereotipo:
        cabecera = f"<FONT POINT-SIZE='8'>«{escape(estereotipo)}»</FONT><BR/>{cabecera}"
    filas.append(f"<TR><TD ALIGN='CENTER' BALIGN='CENTER'>{cabecera}</TD></TR>")
    texto_atributos = "<BR ALIGN='LEFT'/>".join(escape(a) for a in atributos)
    filas.append(f"<TR><TD ALIGN='LEFT' BALIGN='LEFT'>{texto_atributos}{'<BR ALIGN=\"LEFT\"/>' if atributos else ' '}</TD></TR>")
    texto_metodos = "<BR ALIGN='LEFT'/>".join(escape(m) for m in metodos)
    filas.append(f"<TR><TD ALIGN='LEFT' BALIGN='LEFT'>{texto_metodos}{'<BR ALIGN=\"LEFT\"/>' if metodos else ' '}</TD></TR>")
    return f"<<TABLE BORDER='0' CELLBORDER='1' CELLSPACING='0' CELLPADDING='3'>{''.join(filas)}</TABLE>>"


def nodo(identificador, etiqueta):
    return f'  {identificador} [label={etiqueta}];'


ENCABEZADO = f"""digraph G {{
  graph [rankdir=BT, fontname="{FUENTE}", fontsize=9, nodesep=0.35, ranksep=0.45, splines=ortho, pad=0.1];
  node [shape=plaintext, fontname="{FUENTE}", fontsize=8.5, color=black, fontcolor=black];
  edge [fontname="{FUENTE}", fontsize=8, color=black, fontcolor=black, arrowsize=0.8];
"""

HERENCIA = "[arrowhead=empty]"
REALIZA = "[arrowhead=empty, style=dashed]"
USA = "[arrowhead=vee, style=dashed]"
ASOCIA = "[arrowhead=vee]"


def referencia(nombre, estereotipo=None, abstracta=False):
    """Clase ya detallada en otro diagrama: solo se muestra su nombre."""
    titulo = escape(nombre)
    if abstracta:
        titulo = f"<I>{titulo}</I>"
    cabecera = f"<B>{titulo}</B>"
    if estereotipo:
        cabecera = f"<FONT POINT-SIZE='8'>«{escape(estereotipo)}»</FONT><BR/>{cabecera}"
    return f"<<TABLE BORDER='0' CELLBORDER='1' CELLSPACING='0' CELLPADDING='4'><TR><TD>{cabecera}</TD></TR></TABLE>>"


def grafo(nodos, aristas, extra="", direccion="BT"):
    return (ENCABEZADO.replace("rankdir=BT", f"rankdir={direccion}")
            + "\n".join(nodos + aristas) + "\n" + extra + "}\n")


def nucleo_interno():
    nodos = [
        nodo("IOrd", clase("IOrdenamientoInterno<T>", (), (
            "+ Nombre : string", "+ EsEstable : bool",
            "+ Ordenar(T[]) : ConteoDeOperaciones",
            "+ Ordenar(T[], IObservadorDePasos<T>)"), "interfaz")),
        nodo("IObs", clase("IObservadorDePasos<T>", (), (
            "+ AlTerminarPaso(int, string,", "      ReadOnlySpan<T>)"), "interfaz")),
        nodo("Base", clase("OrdenamientoInterno<T>", (
            "- _contador : ContadorDeOperaciones", "- _observador : IObservadorDePasos<T>?"), (
            "# OrdenarArreglo(T[]) {abstracto}", "# EsMayor(T, T) : bool", "# EsMenor(T, T) : bool",
            "# Intercambiar(T[], int, int)", "# Asignar(T[], int, T)", "# TerminarPaso(T[], string, ...)"),
            "T : IComparable<T>", abstracta=True)),
        nodo("Contador", clase("ContadorDeOperaciones", ("- _comparaciones : long", "- _movimientos : long", "- _pasadas : int"), (
            "+ RegistrarComparacion()", "+ RegistrarMovimiento()", "+ RegistrarPasada() : int", "+ ObtenerConteo()"), "internal")),
        nodo("Conteo", clase("ConteoDeOperaciones", ("+ Comparaciones : long", "+ Movimientos : long", "+ Pasadas : int"), (), "record struct")),
    ]
    aristas = [
        f"  Base -> IOrd {REALIZA};", f"  Base -> IObs {USA};",
        f"  Contador -> Base [arrowhead=diamond];", f"  Contador -> Conteo {USA};",
    ]
    return grafo(nodos, aristas, "  { rank=same; IOrd; IObs; }\n  { rank=same; Contador; Conteo; }\n")


def algoritmos_internos():
    nodos = [
        nodo("Base", referencia("OrdenamientoInterno<T>", "abstracta", abstracta=True)),
        nodo("Burbuja", clase("OrdenamientoBurbuja<T>", (), (
            "# OrdenarArreglo(T[])", "- RealizarPasada(T[], int) : int"))),
        nodo("Quick", clase("OrdenamientoQuicksort<T>", ("- _estrategia : EstrategiaDePivote",), (
            "# OrdenarArreglo(T[])", "- OrdenarRango(T[], int, int)",
            "- Particionar(T[], int, int) : int", "- ColocarMedianaDeTresAlFinal(...)"))),
        nodo("Estrategia", clase("EstrategiaDePivote", ("UltimoElemento", "MedianaDeTres"), (), "enumeración")),
        nodo("Shell", clase("OrdenamientoShell<T>", (), (
            "+ CalcularSaltos(int) : int[] {estático}", "# OrdenarArreglo(T[])",
            "- OrdenarPorInsercionConSalto(T[], int)"))),
        nodo("Radix", clase("OrdenamientoRadix", (), (
            "# OrdenarArreglo(int[])", "- DistribuirPorDigito(...)",
            "- ConvertirAClave(int, long) : uint"), "hereda con T = int")),
    ]
    aristas = [
        "  Base -> Burbuja [dir=back, arrowtail=empty];",
        "  Base -> Quick [dir=back, arrowtail=empty];",
        "  Base -> Shell [dir=back, arrowtail=empty];",
        "  Base -> Radix [dir=back, arrowtail=empty];",
        f"  Quick -> Estrategia {ASOCIA};",
    ]
    extra = "  { rank=same; Quick; Estrategia; }\n"
    return grafo(nodos, aristas, extra, "LR").replace("splines=ortho", "splines=ortho, ordering=out")


def jerarquia_externa():
    nodos = [
        nodo("IExt", clase("IOrdenamientoExterno", (), (
            "+ Nombre : string", "+ EsEstable : bool", "+ Ordenar(string) : ConteoDeOperaciones",
            "+ Ordenar(string, IObservadorDeArchivos)"), "interfaz")),
        nodo("Base", clase("OrdenamientoExterno", ("- _contador : ContadorDeOperaciones", "- _observador : IObservadorDeArchivos?"), (
            "# OrdenarArchivo(string, EspacioDeTrabajo)", "# EsMenorOIgual(int, int) : bool",
            "~ Transferir(Lector, Escritor)", "~ TransferirHasta(Lector, Escritor, long)",
            "# TerminarPaso(string, archivos, ...)"), abstracta=True)),
        nodo("Fijas", clase("OrdenamientoPorCorridasFijas", (), (
            "# MezclarDesdeLongitud(ruta, espacio, long)",
            "- ParticionarEnCorridasFijas(...)", "- FusionarCorridasFijas(...)"), abstracta=True)),
        nodo("Natural", clase("OrdenamientoMezclaNatural", (), (
            "# OrdenarArchivo(ruta, espacio)", "- ParticionarEnCorridasNaturales(...)",
            "- FusionarCorridasNaturales(...)", "- TransferirYDetectarFinDeCorrida(...)"))),
        nodo("Directa", clase("OrdenamientoMezclaDirecta", (), ("# OrdenarArchivo(ruta, espacio)",))),
        nodo("Intercalacion", clase("OrdenamientoPorIntercalacion", ("- _tamanoDeBloque : int", "- _ordenamientoDeBloques"), (
            "+ IntercalarArchivosOrdenados(a, b, c)",
            "# OrdenarArchivo(ruta, espacio)", "- CrearCorridasIniciales(...)"))),
    ]
    aristas = [
        f"  Base -> IExt {REALIZA};", f"  Fijas -> Base {HERENCIA};", f"  Natural -> Base {HERENCIA};",
        f"  Directa -> Fijas {HERENCIA};", f"  Intercalacion -> Fijas {HERENCIA};",
    ]
    return grafo(nodos, aristas)


def apoyo_externo():
    nodos = [
        nodo("Base", referencia("OrdenamientoExterno", "abstracta", abstracta=True)),
        nodo("Archivo", clase("ArchivoDeEnteros", ("+ BytesPorRegistro = 4",), (
            "+ Escribir(ruta, ReadOnlySpan<int>)", "+ Leer(ruta) : int[]", "+ ContarRegistros(ruta) : long"), "estática")),
        nodo("IObsA", clase("IObservadorDeArchivos", (), ("+ AlTerminarPaso(int, string,", "      IReadOnlyList<ArchivoDeTrabajo>)"), "interfaz")),
        nodo("Espacio", clase("EspacioDeTrabajo", ("+ Carpeta : string", "+ Auxiliar1 : string", "+ Auxiliar2 : string", "+ Temporal : string"), ("+ Dispose()",), "IDisposable")),
        nodo("Lector", clase("LectorDeEnteros", ("- _registrosPorLeer : long",), ("+ HayDato : bool", "+ Actual : int", "+ Avanzar()"), "internal")),
        nodo("Escritor", clase("EscritorDeEnteros", (), ("+ Escribir(int)",), "internal")),
    ]
    aristas = [
        f"  Base -> IObsA {USA};", f"  Base -> Espacio {USA};", f"  Base -> Lector {USA};", f"  Base -> Escritor {USA};",
        f"  Archivo -> Lector {USA};", f"  Archivo -> Escritor {USA};",
    ]
    return grafo(nodos, aristas, "", "LR").replace("splines=ortho", "splines=ortho, ordering=out")


def banco():
    nodos = [
        nodo("Banco", clase("BancoDePruebas", ("- _configuracion", "- _algoritmos", "- _medidor", "- _generador"), (
            "+ Ejecutar(avance) : IReadOnlyList<...>", "- MedirCombinacion(...)", "- Calentar()"))),
        nodo("Config", clase("ConfiguracionDelBanco", ("+ Tamanos", "+ Condiciones", "+ Semilla : int"), (
            "+ Completa {estática}", "+ Rapida {estática}"))),
        nodo("Generador", clase("GeneradorDeDatos", ("- _semilla : int", "- _valorMaximoExclusivo : int"), ("+ Generar(int, CondicionDeDatos)",))),
        nodo("Medidor", clase("MedidorDeTiempo", ("- _ejecucionesMinimas : int", "- _ejecucionesMaximas : int", "- _tiempoMinimoAcumulado"), (
            "+ Medir(IAlgoritmoMedible, int[])",))),
        nodo("IMed", referencia("IAlgoritmoMedible", "interfaz")),
    ]
    aristas = [
        f"  Banco -> Config {ASOCIA};", f"  Banco -> Generador {ASOCIA};", f"  Banco -> Medidor {ASOCIA};",
        f"  Banco -> IMed {ASOCIA};",
    ]
    return grafo(nodos, aristas, "", "LR").replace("splines=ortho", "splines=ortho, ordering=out")


def resultados_banco():
    nodos = [
        nodo("Banco", referencia("BancoDePruebas")),
        nodo("Medidor", referencia("MedidorDeTiempo")),
        nodo("Csv", clase("ExportadorCsv", (), ("+ Exportar(resultados, ruta)", "+ ConvertirATexto(resultados)"), "estática")),
        nodo("Resultado", clase("ResultadoDeMedicion", ("+ Algoritmo : string", "+ Tipo : TipoDeAlgoritmo", "+ Tamano : int", "+ Condicion : CondicionDeDatos", "+ Medicion : Medicion", "+ ResultadoCorrecto : bool"), (), "record")),
        nodo("Medicion", clase("Medicion", ("+ TiempoRealMs : double", "+ TiempoCpuMs : double", "+ Ejecuciones : int", "+ Conteo : ConteoDeOperaciones"), (), "record")),
    ]
    aristas = [
        f"  Banco -> Resultado {USA};", f"  Csv -> Resultado {USA};",
        f"  Resultado -> Medicion {ASOCIA};", f"  Medidor -> Medicion {USA};",
    ]
    extra = "  { rank=same; Banco; Csv; Medidor; }\n"
    return grafo(nodos, aristas, extra, "TB")


def adaptadores():
    nodos = [
        nodo("IMed", clase("IAlgoritmoMedible", (), (
            "+ Nombre : string", "+ Tipo : TipoDeAlgoritmo", "+ Preparar(int[])",
            "+ Ejecutar() : ConteoDeOperaciones", "+ ObtenerResultado() : int[]"), "interfaz")),
        nodo("MedInt", clase("AlgoritmoInternoMedible", ("- _algoritmo : IOrdenamientoInterno<int>", "- _copiaDeTrabajo : int[]?"), (), "adaptador")),
        nodo("MedExt", clase("AlgoritmoExternoMedible", ("- _algoritmo : IOrdenamientoExterno", "- _rutaDelArchivo : string"), (), "adaptador")),
        nodo("Catalogo", clase("CatalogoDeAlgoritmos", (), ("+ CrearInternos()", "+ CrearExternos()", "+ CrearMedibles()"), "estática")),
    ]
    aristas = [
        f"  MedInt -> IMed {REALIZA};", f"  MedExt -> IMed {REALIZA};",
        f"  Catalogo -> MedInt {USA};", f"  Catalogo -> MedExt {USA};",
    ]
    return grafo(nodos, aristas)


def consola_menu():
    nodos = [
        nodo("App", clase("AplicacionDeConsola", ("- _contexto : ContextoDeConsola",), ("+ Ejecutar(string[]) : int",))),
        nodo("Menu", clase("MenuPrincipal", ("- _opciones : IReadOnlyList<...>",), ("+ Ejecutar()", "- EjecutarSinDetenerElMenu(...)"))),
        nodo("Args", clase("ModoPorArgumentos", (), ("+ Ejecutar(string[]) : int",))),
        nodo("Ctx", referencia("ContextoDeConsola", "record")),
        nodo("IOp", clase("IOpcionDeMenu", (), ("+ Titulo : string", "+ Ejecutar()"), "interfaz")),
        nodo("Ejecutor", clase("EjecutorDeBanco", (), ("+ Ejecutar(configuracion)", "+ Exportar(resultados, ruta)"))),
        nodo("Ops", clase("Opciones concretas", (
            "OpcionOrdenarLista", "OpcionTrazaPasoAPaso", "OpcionIntercalarArchivos",
            "OpcionBancoDePruebas", "OpcionDemostracionAutomatica"), ())),
    ]
    aristas = [
        f"  App -> Menu {ASOCIA};", f"  App -> Args {ASOCIA};", f"  App -> Ctx {ASOCIA};",
        f"  Menu -> IOp {ASOCIA};", f"  Args -> Ejecutor {USA};",
        "  IOp -> Ops [dir=back, arrowtail=empty, style=dashed];",
        "  Ejecutor -> Ops [dir=back, arrowtail=vee, style=dashed];",
    ]
    return grafo(nodos, aristas, "", "TB")


def consola_contexto():
    nodos = [
        nodo("Ctx", clase("ContextoDeConsola", ("+ Entrada : EntradaDeUsuario", "+ Salida : TextWriter", "+ Vista : VistaDeArreglo", "+ Algoritmos"), (), "record")),
        nodo("Entrada", clase("EntradaDeUsuario", (), ("+ LeerEnteroEnRango(...) : int", "+ LeerListaDeEnteros(...) : int[]", "+ Confirmar(string) : bool"))),
        nodo("Vista", clase("VistaDeArreglo", (), ("+ Mostrar(ReadOnlySpan<int>)",))),
        nodo("IAlg", clase("IAlgoritmoDeConsola", (), ("+ Ordenar(int[])", "+ OrdenarMostrandoPasos(int[])"), "interfaz")),
        nodo("AlgInt", clase("AlgoritmoInternoDeConsola", (), ("+ AlTerminarPaso(...)",), "también IObservadorDePasos<int>")),
        nodo("AlgExt", clase("AlgoritmoExternoDeConsola", (), ("+ AlTerminarPaso(...)",), "también IObservadorDeArchivos")),
    ]
    aristas = [
        f"  Ctx -> Entrada {ASOCIA};", f"  Ctx -> Vista {ASOCIA};", f"  Ctx -> IAlg {ASOCIA};",
        "  IAlg -> AlgInt [dir=back, arrowtail=empty, style=dashed];",
        "  IAlg -> AlgExt [dir=back, arrowtail=empty, style=dashed];",
    ]
    extra = "  { rank=same; Entrada; Vista; IAlg; AlgInt; AlgExt; }\n"
    aristas = [a.replace("];", ", constraint=false];") if "IAlg -> Alg" in a else a for a in aristas]
    return grafo(nodos, aristas, extra, "LR").replace("splines=ortho", "splines=ortho, ordering=out")


def flujo_mezcla_directa():
    return f"""digraph G {{
  graph [rankdir=TB, fontname="{FUENTE}", fontsize=11, nodesep=0.7, ranksep=0.4, pad=0.05, splines=line];
  node [shape=box, fontname="{FUENTE}", fontsize=11, color=black, fontcolor=black, penwidth=0.8, width=1.8];
  edge [fontname="{FUENTE}", fontsize=9, color=black, arrowsize=0.7];
  F0 [label="F (original)\\n5  3  8  1  9  2  7"];
  P1 [label="F1:  5 | 8 | 9 | 7\\nF2:  3 | 1 | 2"];
  F1 [label="F (corridas de 2)\\n3 5 | 1 8 | 2 9 | 7"];
  P2 [label="F1:  3 5 | 2 9\\nF2:  1 8 | 7"];
  F2 [label="F (corridas de 4)\\n1 3 5 8 | 2 7 9"];
  P3 [label="F1:  1 3 5 8\\nF2:  2 7 9"];
  F3 [label="F (ordenado)\\n1 2 3 5 7 8 9"];
  {{ rank=same; F0; P1; }}
  {{ rank=same; F1; P2; }}
  {{ rank=same; F2; P3; }}
  F0 -> F1 -> F2 -> F3 [style=invis, weight=10];
  F0 -> P1 [label="partir (corridas de 1)"]; P1 -> F1 [label=" fusionar"];
  F1 -> P2 [label="partir (corridas de 2)"]; P2 -> F2 [label=" fusionar"];
  F2 -> P3 [label="partir (corridas de 4)"]; P3 -> F3 [label=" fusionar"];
}}
"""


def generar(carpeta):
    carpeta.mkdir(parents=True, exist_ok=True)
    diagramas = {
        "uml-nucleo-interno": nucleo_interno(),
        "uml-algoritmos-internos": algoritmos_internos(),
        "uml-jerarquia-externa": jerarquia_externa(),
        "uml-apoyo-externo": apoyo_externo(),
        "uml-banco": banco(),
        "uml-resultados-banco": resultados_banco(),
        "uml-adaptadores": adaptadores(),
        "uml-consola-menu": consola_menu(),
        "uml-consola-contexto": consola_contexto(),
        "flujo-mezcla-directa": flujo_mezcla_directa(),
    }
    for nombre, fuente in diagramas.items():
        ruta_dot = carpeta / f"{nombre}.dot"
        ruta_dot.write_text(fuente, encoding="utf-8")
        subprocess.run(["dot", "-Tpdf", str(ruta_dot), "-o", str(carpeta / f"{nombre}.pdf")], check=True)
        subprocess.run(["dot", "-Tpng", "-Gdpi=110", str(ruta_dot), "-o", str(carpeta / f"{nombre}.png")], check=True)
    print("Diagramas generados en", carpeta)


if __name__ == "__main__":
    generar(Path(sys.argv[1]))
