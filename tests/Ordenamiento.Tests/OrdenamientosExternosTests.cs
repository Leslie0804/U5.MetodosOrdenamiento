using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Externos;
using Ordenamiento.Core.Internos;
using Ordenamiento.Tests.Soporte;

namespace Ordenamiento.Tests;

/// <summary>
/// Pruebas de los tres ordenamientos externos sobre archivos reales en una carpeta temporal.
/// </summary>
public sealed class OrdenamientosExternosTests : IDisposable
{
    private readonly CarpetaTemporal _carpeta = new();

    /// <summary>Borra la carpeta temporal de la clase de prueba. O(archivos creados).</summary>
    public void Dispose() => _carpeta.Dispose();

    // ----- Casos comunes a los tres algoritmos -----

    /// <summary>CP-27: un archivo vacío se acepta y sigue vacío.</summary>
    [Theory(DisplayName = "CP-27 Archivo vacío")]
    [MemberData(nameof(Algoritmos.NombresDeExternos), MemberType = typeof(Algoritmos))]
    public void ArchivoVacio_QuedaVacio(string algoritmo)
    {
        Assert.Empty(OrdenarEnArchivo(algoritmo, []));
    }

    /// <summary>CP-28: un archivo de un registro no cambia.</summary>
    [Theory(DisplayName = "CP-28 Un registro")]
    [MemberData(nameof(Algoritmos.NombresDeExternos), MemberType = typeof(Algoritmos))]
    public void UnRegistro_NoCambia(string algoritmo)
    {
        Assert.Equal(new[] { 42 }, OrdenarEnArchivo(algoritmo, [42]));
    }

    /// <summary>CP-29: 5 000 registros aleatorios quedan igual que con Array.Sort.</summary>
    [Theory(DisplayName = "CP-29 Cinco mil registros aleatorios contra referencia")]
    [MemberData(nameof(Algoritmos.NombresDeExternos), MemberType = typeof(Algoritmos))]
    public void DatosAleatorios_CoincidenConReferencia(string algoritmo)
    {
        int[] datos = Algoritmos.Aleatorios(5_000);

        Assert.Equal(Algoritmos.OrdenadosComoReferencia(datos), OrdenarEnArchivo(algoritmo, datos));
    }

    /// <summary>CP-30: un archivo ya ordenado se conserva.</summary>
    [Theory(DisplayName = "CP-30 Archivo ya ordenado")]
    [MemberData(nameof(Algoritmos.NombresDeExternos), MemberType = typeof(Algoritmos))]
    public void DatosOrdenados_SeConservan(string algoritmo)
    {
        int[] datos = Enumerable.Range(1, 777).ToArray();

        Assert.Equal(datos, OrdenarEnArchivo(algoritmo, datos));
    }

    /// <summary>CP-31: un archivo en orden inverso se ordena.</summary>
    [Theory(DisplayName = "CP-31 Archivo en orden inverso")]
    [MemberData(nameof(Algoritmos.NombresDeExternos), MemberType = typeof(Algoritmos))]
    public void DatosInversos_SeOrdenan(string algoritmo)
    {
        int[] datos = Enumerable.Range(1, 777).Reverse().ToArray();

        Assert.Equal(Enumerable.Range(1, 777).ToArray(), OrdenarEnArchivo(algoritmo, datos));
    }

    /// <summary>CP-32: repetidos, negativos y extremos de int.</summary>
    [Theory(DisplayName = "CP-32 Repetidos, negativos y extremos")]
    [MemberData(nameof(Algoritmos.NombresDeExternos), MemberType = typeof(Algoritmos))]
    public void RepetidosNegativosYExtremos_SeOrdenan(string algoritmo)
    {
        int[] datos = [5, int.MinValue, -3, 5, int.MaxValue, 0, -3, 5];

        Assert.Equal(new[] { int.MinValue, -3, -3, 0, 5, 5, 5, int.MaxValue }, OrdenarEnArchivo(algoritmo, datos));
    }

    /// <summary>CP-33: un archivo que no existe se rechaza con FileNotFoundException.</summary>
    [Theory(DisplayName = "CP-33 Archivo inexistente")]
    [MemberData(nameof(Algoritmos.NombresDeExternos), MemberType = typeof(Algoritmos))]
    public void ArchivoInexistente_LanzaExcepcion(string algoritmo)
    {
        IOrdenamientoExterno ordenamiento = Algoritmos.CrearExterno(algoritmo);

        Assert.Throws<FileNotFoundException>(() => ordenamiento.Ordenar(_carpeta.Archivo("no-existe.bin")));
    }

    /// <summary>CP-34: un archivo cuyo tamaño no es múltiplo de 4 bytes se rechaza.</summary>
    [Theory(DisplayName = "CP-34 Archivo dañado")]
    [MemberData(nameof(Algoritmos.NombresDeExternos), MemberType = typeof(Algoritmos))]
    public void ArchivoDanado_LanzaExcepcion(string algoritmo)
    {
        string ruta = _carpeta.Archivo("danado.bin");
        File.WriteAllBytes(ruta, [1, 0, 0, 0, 2, 0]);
        IOrdenamientoExterno ordenamiento = Algoritmos.CrearExterno(algoritmo);

        Assert.Throws<InvalidOperationException>(() => ordenamiento.Ordenar(ruta));
    }

    /// <summary>CP-35: una ruta vacía se rechaza con ArgumentException.</summary>
    [Theory(DisplayName = "CP-35 Ruta vacía")]
    [MemberData(nameof(Algoritmos.NombresDeExternos), MemberType = typeof(Algoritmos))]
    public void RutaVacia_LanzaExcepcion(string algoritmo)
    {
        IOrdenamientoExterno ordenamiento = Algoritmos.CrearExterno(algoritmo);

        Assert.Throws<ArgumentException>(() => ordenamiento.Ordenar("   "));
    }

    /// <summary>CP-36: la carpeta temporal con F1 y F2 se borra al terminar.</summary>
    [Theory(DisplayName = "CP-36 Se borran los archivos de trabajo")]
    [MemberData(nameof(Algoritmos.NombresDeExternos), MemberType = typeof(Algoritmos))]
    public void ArchivosDeTrabajo_SeBorranAlTerminar(string algoritmo)
    {
        string ruta = _carpeta.Archivo("datos.bin");
        ArchivoDeEnteros.Escribir(ruta, Algoritmos.Aleatorios(10_000));
        var observador = new ObservadorDeCarpetas();

        Algoritmos.CrearExterno(algoritmo).Ordenar(ruta, observador);

        Assert.NotEmpty(observador.Carpetas);
        Assert.All(observador.Carpetas, carpeta => Assert.False(Directory.Exists(carpeta)));
    }

    // ----- Comportamiento propio de cada método -----

    /// <summary>CP-37: Mezcla Directa hace ⌈log2 n⌉ pasadas (1 000 registros: 10).</summary>
    [Fact(DisplayName = "CP-37 Mezcla Directa: log2(n) pasadas")]
    public void MezclaDirecta_HaceLogaritmoDeNPasadas()
    {
        ConteoDeOperaciones conteo = OrdenarYContar(new OrdenamientoMezclaDirecta(), Algoritmos.Aleatorios(1_000));

        Assert.Equal(10, conteo.Pasadas);
    }

    /// <summary>CP-38: Mezcla Natural detecta un archivo ordenado en una lectura: 0 fusiones y n-1 comparaciones (mejor caso O(n)).</summary>
    [Fact(DisplayName = "CP-38 Mezcla Natural: mejor caso O(n)")]
    public void MezclaNatural_ArchivoOrdenado_NoFusiona()
    {
        ConteoDeOperaciones conteo = OrdenarYContar(new OrdenamientoMezclaNatural(), Enumerable.Range(0, 1_000).ToArray());

        Assert.Equal(0, conteo.Pasadas);
        Assert.Equal(999, conteo.Comparaciones);
    }

    /// <summary>CP-39: con orden inverso cada corrida natural mide 1, así que Mezcla Natural necesita ⌈log2 n⌉ fusiones.</summary>
    [Fact(DisplayName = "CP-39 Mezcla Natural: peor caso con orden inverso")]
    public void MezclaNatural_OrdenInverso_HaceLogaritmoDeNPasadas()
    {
        ConteoDeOperaciones conteo = OrdenarYContar(new OrdenamientoMezclaNatural(), Enumerable.Range(0, 1_000).Reverse().ToArray());

        Assert.Equal(10, conteo.Pasadas);
    }

    /// <summary>CP-40: Intercalación hace 1 pasada de corridas iniciales más ⌈log2(n/M)⌉ intercalaciones (1 000 / 100: 1 + 4).</summary>
    [Fact(DisplayName = "CP-40 Intercalación: corridas iniciales más log2(n/M) pasadas")]
    public void Intercalacion_HaceMenosPasadasQueMezclaDirecta()
    {
        var intercalacion = new OrdenamientoPorIntercalacion(100, new OrdenamientoRadix());

        ConteoDeOperaciones conteo = OrdenarYContar(intercalacion, Algoritmos.Aleatorios(1_000));

        Assert.Equal(5, conteo.Pasadas);
    }

    /// <summary>CP-41: Intercalación funciona con un método de bloques distinto (Quicksort).</summary>
    [Fact(DisplayName = "CP-41 Intercalación con bloques ordenados por Quicksort")]
    public void Intercalacion_ConOtroMetodoDeBloques_Ordena()
    {
        var intercalacion = new OrdenamientoPorIntercalacion(64, new OrdenamientoQuicksort<int>(EstrategiaDePivote.MedianaDeTres));
        int[] datos = Algoritmos.Aleatorios(1_000);
        string ruta = _carpeta.Archivo("bloques.bin");
        ArchivoDeEnteros.Escribir(ruta, datos);

        intercalacion.Ordenar(ruta);

        Assert.Equal(Algoritmos.OrdenadosComoReferencia(datos), ArchivoDeEnteros.Leer(ruta));
        Assert.False(intercalacion.EsEstable);
    }

    /// <summary>CP-42: intercalar dos archivos ordenados produce uno ordenado con todos los registros.</summary>
    [Fact(DisplayName = "CP-42 Intercalar dos archivos ordenados")]
    public void IntercalarArchivosOrdenados_UneAmbos()
    {
        string rutaA = _carpeta.Archivo("A.bin");
        string rutaB = _carpeta.Archivo("B.bin");
        string rutaC = _carpeta.Archivo("C.bin");
        ArchivoDeEnteros.Escribir(rutaA, [1, 4, 4, 9]);
        ArchivoDeEnteros.Escribir(rutaB, [2, 4, 10]);

        ConteoDeOperaciones conteo = new OrdenamientoPorIntercalacion().IntercalarArchivosOrdenados(rutaA, rutaB, rutaC);

        Assert.Equal(new[] { 1, 2, 4, 4, 4, 9, 10 }, ArchivoDeEnteros.Leer(rutaC));
        Assert.Equal(7, conteo.Movimientos);
    }

    /// <summary>CP-43: si un archivo de entrada no está ordenado, la intercalación lo detecta.</summary>
    [Fact(DisplayName = "CP-43 Intercalar un archivo desordenado")]
    public void IntercalarArchivoDesordenado_LanzaExcepcion()
    {
        string rutaA = _carpeta.Archivo("A.bin");
        string rutaB = _carpeta.Archivo("B.bin");
        ArchivoDeEnteros.Escribir(rutaA, [1, 9, 3]);
        ArchivoDeEnteros.Escribir(rutaB, [2, 4]);
        var intercalacion = new OrdenamientoPorIntercalacion();

        var error = Assert.Throws<InvalidOperationException>(
            () => intercalacion.IntercalarArchivosOrdenados(rutaA, rutaB, _carpeta.Archivo("C.bin")));

        Assert.Contains("no está ordenado", error.Message);
    }

    /// <summary>CP-44: el destino no puede ser uno de los archivos de entrada.</summary>
    [Fact(DisplayName = "CP-44 Destino igual a una entrada")]
    public void IntercalarConDestinoIgualAEntrada_LanzaExcepcion()
    {
        string rutaA = _carpeta.Archivo("A.bin");
        string rutaB = _carpeta.Archivo("B.bin");
        ArchivoDeEnteros.Escribir(rutaA, [1, 2]);
        ArchivoDeEnteros.Escribir(rutaB, [3, 4]);
        var intercalacion = new OrdenamientoPorIntercalacion();

        Assert.Throws<ArgumentException>(() => intercalacion.IntercalarArchivosOrdenados(rutaA, rutaB, rutaA));
    }

    /// <summary>CP-45: un tamaño de bloque menor que 1 se rechaza.</summary>
    [Fact(DisplayName = "CP-45 Bloque de tamaño 0")]
    public void Intercalacion_BloqueCero_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new OrdenamientoPorIntercalacion(0, new OrdenamientoRadix()));
    }

    /// <summary>Escribe los datos en un archivo, lo ordena con el algoritmo indicado y devuelve el contenido final. O(costo del algoritmo).</summary>
    /// <param name="algoritmo">Nombre del algoritmo externo.</param>
    /// <param name="datos">Datos de entrada.</param>
    /// <returns>Contenido del archivo ordenado.</returns>
    private int[] OrdenarEnArchivo(string algoritmo, int[] datos)
    {
        string ruta = _carpeta.Archivo($"{Guid.NewGuid():N}.bin");
        ArchivoDeEnteros.Escribir(ruta, datos);
        Algoritmos.CrearExterno(algoritmo).Ordenar(ruta);
        return ArchivoDeEnteros.Leer(ruta);
    }

    /// <summary>Ordena los datos en un archivo y devuelve las operaciones contadas. O(costo del algoritmo).</summary>
    /// <param name="ordenamiento">Instancia del algoritmo.</param>
    /// <param name="datos">Datos de entrada.</param>
    /// <returns>Operaciones contadas.</returns>
    private ConteoDeOperaciones OrdenarYContar(IOrdenamientoExterno ordenamiento, int[] datos)
    {
        string ruta = _carpeta.Archivo($"{Guid.NewGuid():N}.bin");
        ArchivoDeEnteros.Escribir(ruta, datos);
        ConteoDeOperaciones conteo = ordenamiento.Ordenar(ruta);
        Assert.Equal(Algoritmos.OrdenadosComoReferencia(datos), ArchivoDeEnteros.Leer(ruta));
        return conteo;
    }
}
