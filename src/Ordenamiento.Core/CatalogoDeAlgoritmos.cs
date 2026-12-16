using Ordenamiento.Core.Banco;
using Ordenamiento.Core.Externos;
using Ordenamiento.Core.Internos;

namespace Ordenamiento.Core;

/// <summary>
/// Punto único donde se crean los algoritmos de la práctica. La consola, el banco y las
/// pruebas obtienen de aquí la misma lista, en el mismo orden.
/// </summary>
public static class CatalogoDeAlgoritmos
{
    /// <summary>Crea instancias nuevas de los cinco ordenamientos internos. O(1).</summary>
    /// <returns>Burbuja, Quicksort (pivote último), Quicksort (mediana de 3), ShellSort y Radix LSD.</returns>
    public static IReadOnlyList<IOrdenamientoInterno<int>> CrearInternos() =>
    [
        new OrdenamientoBurbuja<int>(),
        new OrdenamientoQuicksort<int>(EstrategiaDePivote.UltimoElemento),
        new OrdenamientoQuicksort<int>(EstrategiaDePivote.MedianaDeTres),
        new OrdenamientoShell<int>(),
        new OrdenamientoRadix(),
    ];

    /// <summary>Crea instancias nuevas de los tres ordenamientos externos. O(1).</summary>
    /// <returns>Intercalación (bloques de 4 096), Mezcla Directa y Mezcla Natural.</returns>
    public static IReadOnlyList<IOrdenamientoExterno> CrearExternos() =>
        CrearExternos(OrdenamientoPorIntercalacion.TamanoDeBloquePredeterminado);

    /// <summary>
    /// Crea los tres ordenamientos externos con un tamaño de bloque propio para Intercalación.
    /// Un bloque pequeño sirve para que una traza con pocos datos muestre las intercalaciones. O(1).
    /// </summary>
    /// <param name="tamanoDeBloqueDeIntercalacion">Registros por bloque en memoria (M).</param>
    /// <returns>Intercalación, Mezcla Directa y Mezcla Natural.</returns>
    public static IReadOnlyList<IOrdenamientoExterno> CrearExternos(int tamanoDeBloqueDeIntercalacion) =>
    [
        new OrdenamientoPorIntercalacion(tamanoDeBloqueDeIntercalacion, new OrdenamientoRadix()),
        new OrdenamientoMezclaDirecta(),
        new OrdenamientoMezclaNatural(),
    ];

    /// <summary>Crea los ocho algoritmos ya adaptados para el banco de pruebas. O(1).</summary>
    /// <returns>Primero los internos y después los externos; quien los recibe debe desecharlos.</returns>
    public static IReadOnlyList<IAlgoritmoMedible> CrearMedibles()
    {
        var medibles = new List<IAlgoritmoMedible>();
        foreach (IOrdenamientoInterno<int> interno in CrearInternos())
        {
            medibles.Add(new AlgoritmoInternoMedible(interno));
        }

        foreach (IOrdenamientoExterno externo in CrearExternos())
        {
            medibles.Add(new AlgoritmoExternoMedible(externo));
        }

        return medibles;
    }
}
