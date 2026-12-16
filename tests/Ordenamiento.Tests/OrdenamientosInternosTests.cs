using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Internos;
using Ordenamiento.Tests.Soporte;

namespace Ordenamiento.Tests;

/// <summary>
/// Pruebas comunes a los cinco ordenamientos internos (teorías que se repiten para cada uno)
/// y pruebas específicas del comportamiento de cada algoritmo.
/// </summary>
public class OrdenamientosInternosTests
{
    // ----- Casos comunes a los cinco algoritmos -----

    /// <summary>CP-01: un arreglo vacío se acepta y queda vacío.</summary>
    [Theory(DisplayName = "CP-01 Arreglo vacío")]
    [MemberData(nameof(Algoritmos.NombresDeInternos), MemberType = typeof(Algoritmos))]
    public void ArregloVacio_QuedaVacio(string algoritmo)
    {
        int[] datos = [];

        Algoritmos.CrearInterno(algoritmo).Ordenar(datos);

        Assert.Empty(datos);
    }

    /// <summary>CP-02: un solo elemento no cambia.</summary>
    [Theory(DisplayName = "CP-02 Un elemento")]
    [MemberData(nameof(Algoritmos.NombresDeInternos), MemberType = typeof(Algoritmos))]
    public void UnElemento_NoCambia(string algoritmo)
    {
        int[] datos = [42];

        Algoritmos.CrearInterno(algoritmo).Ordenar(datos);

        Assert.Equal(new[] { 42 }, datos);
    }

    /// <summary>CP-03: dos elementos al revés se intercambian.</summary>
    [Theory(DisplayName = "CP-03 Dos elementos invertidos")]
    [MemberData(nameof(Algoritmos.NombresDeInternos), MemberType = typeof(Algoritmos))]
    public void DosElementosInvertidos_SeOrdenan(string algoritmo)
    {
        int[] datos = [9, 4];

        Algoritmos.CrearInterno(algoritmo).Ordenar(datos);

        Assert.Equal(new[] { 4, 9 }, datos);
    }

    /// <summary>CP-04: 1 000 datos aleatorios quedan igual que con Array.Sort.</summary>
    [Theory(DisplayName = "CP-04 Mil datos aleatorios contra referencia")]
    [MemberData(nameof(Algoritmos.NombresDeInternos), MemberType = typeof(Algoritmos))]
    public void DatosAleatorios_CoincidenConReferencia(string algoritmo)
    {
        int[] datos = Algoritmos.Aleatorios(1_000);
        int[] esperado = Algoritmos.OrdenadosComoReferencia(datos);

        Algoritmos.CrearInterno(algoritmo).Ordenar(datos);

        Assert.Equal(esperado, datos);
    }

    /// <summary>CP-05: datos ya ordenados se conservan.</summary>
    [Theory(DisplayName = "CP-05 Datos ya ordenados")]
    [MemberData(nameof(Algoritmos.NombresDeInternos), MemberType = typeof(Algoritmos))]
    public void DatosOrdenados_SeConservan(string algoritmo)
    {
        int[] datos = Enumerable.Range(1, 500).ToArray();
        int[] esperado = (int[])datos.Clone();

        Algoritmos.CrearInterno(algoritmo).Ordenar(datos);

        Assert.Equal(esperado, datos);
    }

    /// <summary>CP-06: datos en orden inverso se ordenan.</summary>
    [Theory(DisplayName = "CP-06 Orden inverso")]
    [MemberData(nameof(Algoritmos.NombresDeInternos), MemberType = typeof(Algoritmos))]
    public void DatosInversos_SeOrdenan(string algoritmo)
    {
        int[] datos = Enumerable.Range(1, 500).Reverse().ToArray();

        Algoritmos.CrearInterno(algoritmo).Ordenar(datos);

        Assert.Equal(Enumerable.Range(1, 500).ToArray(), datos);
    }

    /// <summary>CP-07: valores repetidos se agrupan correctamente.</summary>
    [Theory(DisplayName = "CP-07 Valores repetidos")]
    [MemberData(nameof(Algoritmos.NombresDeInternos), MemberType = typeof(Algoritmos))]
    public void ValoresRepetidos_SeOrdenan(string algoritmo)
    {
        int[] datos = [5, 3, 5, 1, 3, 5, 1];

        Algoritmos.CrearInterno(algoritmo).Ordenar(datos);

        Assert.Equal(new[] { 1, 1, 3, 3, 5, 5, 5 }, datos);
    }

    /// <summary>CP-08: si todos son iguales, el arreglo no cambia.</summary>
    [Theory(DisplayName = "CP-08 Todos iguales")]
    [MemberData(nameof(Algoritmos.NombresDeInternos), MemberType = typeof(Algoritmos))]
    public void TodosIguales_NoCambian(string algoritmo)
    {
        int[] datos = [4, 4, 4, 4, 4];

        Algoritmos.CrearInterno(algoritmo).Ordenar(datos);

        Assert.Equal(new[] { 4, 4, 4, 4, 4 }, datos);
    }

    /// <summary>CP-09: negativos y los extremos de int se ordenan sin desbordes.</summary>
    [Theory(DisplayName = "CP-09 Negativos y extremos de int")]
    [MemberData(nameof(Algoritmos.NombresDeInternos), MemberType = typeof(Algoritmos))]
    public void NegativosYExtremos_SeOrdenan(string algoritmo)
    {
        int[] datos = [int.MaxValue, -3, 0, int.MinValue, 10, -50, int.MaxValue, -1];

        Algoritmos.CrearInterno(algoritmo).Ordenar(datos);

        Assert.Equal(new[] { int.MinValue, -50, -3, -1, 0, 10, int.MaxValue, int.MaxValue }, datos);
    }

    /// <summary>CP-10: un arreglo nulo se rechaza con ArgumentNullException.</summary>
    [Theory(DisplayName = "CP-10 Arreglo nulo")]
    [MemberData(nameof(Algoritmos.NombresDeInternos), MemberType = typeof(Algoritmos))]
    public void ArregloNulo_LanzaExcepcion(string algoritmo)
    {
        IOrdenamientoInterno<int> ordenamiento = Algoritmos.CrearInterno(algoritmo);

        var error = Assert.Throws<ArgumentNullException>(() => ordenamiento.Ordenar(null!));

        Assert.Equal("datos", error.ParamName);
    }

    /// <summary>CP-11: un observador nulo se rechaza con ArgumentNullException.</summary>
    [Theory(DisplayName = "CP-11 Observador nulo")]
    [MemberData(nameof(Algoritmos.NombresDeInternos), MemberType = typeof(Algoritmos))]
    public void ObservadorNulo_LanzaExcepcion(string algoritmo)
    {
        IOrdenamientoInterno<int> ordenamiento = Algoritmos.CrearInterno(algoritmo);

        var error = Assert.Throws<ArgumentNullException>(() => ordenamiento.Ordenar([3, 1], null!));

        Assert.Equal("observador", error.ParamName);
    }

    /// <summary>CP-12: el observador recibe un aviso por cada paso, numerados desde 1.</summary>
    [Theory(DisplayName = "CP-12 Un aviso al observador por paso")]
    [MemberData(nameof(Algoritmos.NombresDeInternos), MemberType = typeof(Algoritmos))]
    public void Observador_RecibeCadaPaso(string algoritmo)
    {
        var observador = new ObservadorQueRegistra();

        ConteoDeOperaciones conteo = Algoritmos.CrearInterno(algoritmo).Ordenar([5, 3, 8, 1, 9, 2, 7], observador);

        Assert.Equal(Enumerable.Range(1, conteo.Pasadas).ToList(), observador.NumerosDePaso);
    }

    // ----- Burbuja -----

    /// <summary>CP-13: Burbuja es estable: los iguales conservan su orden original.</summary>
    [Fact(DisplayName = "CP-13 Burbuja es estable")]
    public void Burbuja_EsEstable()
    {
        Registro[] registros = Registro.DesdeClaves(3, 1, 2, 1, 3, 2, 1, 3);

        new OrdenamientoBurbuja<Registro>().Ordenar(registros);

        Assert.True(Registro.ConservanOrdenDeIguales(registros));
    }

    /// <summary>CP-14: Burbuja con datos ordenados hace una sola pasada de n-1 comparaciones (mejor caso O(n)).</summary>
    [Fact(DisplayName = "CP-14 Burbuja mejor caso O(n)")]
    public void Burbuja_DatosOrdenados_HaceUnaSolaPasada()
    {
        const int Cantidad = 1_000;

        ConteoDeOperaciones conteo = new OrdenamientoBurbuja<int>().Ordenar(Enumerable.Range(0, Cantidad).ToArray());

        Assert.Equal(Cantidad - 1, conteo.Comparaciones);
        Assert.Equal(0, conteo.Movimientos);
        Assert.Equal(1, conteo.Pasadas);
    }

    /// <summary>CP-15: Burbuja con orden inverso hace n(n-1)/2 comparaciones e intercambios (peor caso O(n²)).</summary>
    [Fact(DisplayName = "CP-15 Burbuja peor caso O(n²)")]
    public void Burbuja_OrdenInverso_HaceNCuadradaMediosComparaciones()
    {
        const int Cantidad = 1_000;
        const long Esperadas = (long)Cantidad * (Cantidad - 1) / 2;

        ConteoDeOperaciones conteo = new OrdenamientoBurbuja<int>().Ordenar(Enumerable.Range(0, Cantidad).Reverse().ToArray());

        Assert.Equal(Esperadas, conteo.Comparaciones);
        Assert.Equal(2 * Esperadas, conteo.Movimientos);
    }

    // ----- Quicksort -----

    /// <summary>CP-16: Quicksort con pivote último y datos ordenados hace n(n-1)/2 comparaciones (peor caso O(n²)).</summary>
    [Fact(DisplayName = "CP-16 Quicksort pivote último: peor caso con datos ordenados")]
    public void QuicksortPivoteUltimo_DatosOrdenados_EsCuadratico()
    {
        const int Cantidad = 2_000;
        const long Esperadas = (long)Cantidad * (Cantidad - 1) / 2;
        var quicksort = new OrdenamientoQuicksort<int>(EstrategiaDePivote.UltimoElemento);

        ConteoDeOperaciones conteo = quicksort.Ordenar(Enumerable.Range(0, Cantidad).ToArray());

        Assert.Equal(Esperadas, conteo.Comparaciones);
    }

    /// <summary>CP-17: con mediana de tres, los datos ordenados ya no son el peor caso: menos de 2·n·log2(n) comparaciones.</summary>
    [Fact(DisplayName = "CP-17 Quicksort mediana de 3: datos ordenados en O(n log n)")]
    public void QuicksortMedianaDeTres_DatosOrdenados_EsNLogN()
    {
        const int Cantidad = 2_000;
        double limite = 2 * Cantidad * Math.Log2(Cantidad);
        var quicksort = new OrdenamientoQuicksort<int>(EstrategiaDePivote.MedianaDeTres);

        ConteoDeOperaciones conteo = quicksort.Ordenar(Enumerable.Range(0, Cantidad).ToArray());

        Assert.True(conteo.Comparaciones < limite, $"Se esperaban menos de {limite:N0} comparaciones y hubo {conteo.Comparaciones:N0}.");
    }

    /// <summary>
    /// CP-18: 20 000 datos ordenados con pivote último no desbordan la pila, porque solo se
    /// hace recursión sobre la partición pequeña.
    /// </summary>
    [Fact(DisplayName = "CP-18 Quicksort pivote último no desborda la pila")]
    public void QuicksortPivoteUltimo_MuchosDatosOrdenados_NoDesbordaLaPila()
    {
        int[] datos = Enumerable.Range(0, 20_000).Reverse().ToArray();

        new OrdenamientoQuicksort<int>(EstrategiaDePivote.UltimoElemento).Ordenar(datos);

        Assert.Equal(Enumerable.Range(0, 20_000).ToArray(), datos);
    }

    /// <summary>CP-19: Quicksort no es estable (contraejemplo con dos claves iguales).</summary>
    [Fact(DisplayName = "CP-19 Quicksort no es estable")]
    public void Quicksort_NoEsEstable()
    {
        Registro[] registros = Registro.DesdeClaves(1, 1, 0);

        new OrdenamientoQuicksort<Registro>(EstrategiaDePivote.MedianaDeTres).Ordenar(registros);

        Assert.Equal(new[] { 0, 1, 1 }, registros.Select(registro => registro.Clave).ToArray());
        Assert.False(Registro.ConservanOrdenDeIguales(registros));
    }

    /// <summary>CP-20: una estrategia de pivote inexistente se rechaza.</summary>
    [Fact(DisplayName = "CP-20 Estrategia de pivote inválida")]
    public void Quicksort_EstrategiaInvalida_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new OrdenamientoQuicksort<int>((EstrategiaDePivote)99));
    }

    // ----- ShellSort -----

    /// <summary>CP-21: la secuencia de Knuth se calcula de mayor a menor y termina en 1.</summary>
    [Theory(DisplayName = "CP-21 Secuencia de saltos de Knuth")]
    [InlineData(0, new[] { 1 })]
    [InlineData(10, new[] { 4, 1 })]
    [InlineData(100, new[] { 40, 13, 4, 1 })]
    [InlineData(1_000, new[] { 364, 121, 40, 13, 4, 1 })]
    public void Shell_CalculaSecuenciaDeKnuth(int cantidad, int[] esperados)
    {
        Assert.Equal(esperados, OrdenamientoShell<int>.CalcularSaltos(cantidad));
    }

    /// <summary>CP-22: ShellSort no es estable (contraejemplo: el salto 4 brinca sobre iguales).</summary>
    [Fact(DisplayName = "CP-22 ShellSort no es estable")]
    public void Shell_NoEsEstable()
    {
        Registro[] registros = Registro.DesdeClaves(3, 1, 1, 1, 0, 0);

        new OrdenamientoShell<Registro>().Ordenar(registros);

        Assert.Equal(new[] { 0, 0, 1, 1, 1, 3 }, registros.Select(registro => registro.Clave).ToArray());
        Assert.False(Registro.ConservanOrdenDeIguales(registros));
    }

    /// <summary>CP-23: una cantidad negativa para calcular saltos se rechaza.</summary>
    [Fact(DisplayName = "CP-23 Saltos con cantidad negativa")]
    public void Shell_CantidadNegativa_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => OrdenamientoShell<int>.CalcularSaltos(-1));
    }

    // ----- Radix -----

    /// <summary>CP-24: Radix hace una pasada por cada dígito de la clave mayor (999 tiene 3).</summary>
    [Fact(DisplayName = "CP-24 Radix: una pasada por dígito")]
    public void Radix_HaceUnaPasadaPorDigito()
    {
        ConteoDeOperaciones conteo = new OrdenamientoRadix().Ordenar([500, 0, 999, 37]);

        Assert.Equal(3, conteo.Pasadas);
    }

    /// <summary>CP-25: Radix no compara elementos para ordenarlos; solo busca el mínimo y el máximo (2(n-1) comparaciones).</summary>
    [Fact(DisplayName = "CP-25 Radix: solo compara para hallar mínimo y máximo")]
    public void Radix_SoloComparaParaMinimoYMaximo()
    {
        int[] datos = Algoritmos.Aleatorios(1_000);

        ConteoDeOperaciones conteo = new OrdenamientoRadix().Ordenar(datos);

        Assert.Equal(2 * (datos.Length - 1), conteo.Comparaciones);
    }

    /// <summary>CP-26: si todos los valores son iguales, todas las claves valen 0 y no hay pasadas.</summary>
    [Fact(DisplayName = "CP-26 Radix con valores iguales no hace pasadas")]
    public void Radix_ValoresIguales_NoHacePasadas()
    {
        int[] datos = [-8, -8, -8];

        ConteoDeOperaciones conteo = new OrdenamientoRadix().Ordenar(datos);

        Assert.Equal(0, conteo.Pasadas);
        Assert.Equal(new[] { -8, -8, -8 }, datos);
    }
}
