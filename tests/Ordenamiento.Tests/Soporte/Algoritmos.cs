using Ordenamiento.Core;
using Ordenamiento.Core.Externos;
using Ordenamiento.Core.Internos;

namespace Ordenamiento.Tests.Soporte;

/// <summary>
/// Fuente de datos para las teorías: los algoritmos se pasan por NOMBRE (un texto se puede
/// mostrar en el Explorador de pruebas) y se crean de nuevo en cada caso.
/// </summary>
public static class Algoritmos
{
    /// <summary>Nombres de los cinco algoritmos internos, como datos de teoría. O(1).</summary>
    /// <returns>Un caso por algoritmo.</returns>
    public static TheoryData<string> NombresDeInternos() =>
        CrearDatosDeTeoria(CatalogoDeAlgoritmos.CrearInternos().Select(algoritmo => algoritmo.Nombre));

    /// <summary>Nombres de los tres algoritmos externos, como datos de teoría. O(1).</summary>
    /// <returns>Un caso por algoritmo.</returns>
    public static TheoryData<string> NombresDeExternos() =>
        CrearDatosDeTeoria(CatalogoDeAlgoritmos.CrearExternos().Select(algoritmo => algoritmo.Nombre));

    /// <summary>Crea una instancia nueva del algoritmo interno con ese nombre. O(1).</summary>
    /// <param name="nombre">Nombre del algoritmo.</param>
    /// <returns>El algoritmo.</returns>
    public static IOrdenamientoInterno<int> CrearInterno(string nombre) =>
        CatalogoDeAlgoritmos.CrearInternos().Single(algoritmo => algoritmo.Nombre == nombre);

    /// <summary>Crea una instancia nueva del algoritmo externo con ese nombre. O(1).</summary>
    /// <param name="nombre">Nombre del algoritmo.</param>
    /// <returns>El algoritmo.</returns>
    public static IOrdenamientoExterno CrearExterno(string nombre) =>
        CatalogoDeAlgoritmos.CrearExternos().Single(algoritmo => algoritmo.Nombre == nombre);

    /// <summary>Convierte una lista de nombres en datos de teoría. O(k).</summary>
    /// <param name="nombres">Nombres de los algoritmos.</param>
    /// <returns>Un caso por nombre.</returns>
    private static TheoryData<string> CrearDatosDeTeoria(IEnumerable<string> nombres)
    {
        var datos = new TheoryData<string>();
        foreach (string nombre in nombres)
        {
            datos.Add(nombre);
        }

        return datos;
    }

    /// <summary>Datos pseudoaleatorios reproducibles, con negativos y repetidos.</summary>
    public static int[] Aleatorios(int cantidad, int semilla = 7)
    {
        var aleatorio = new Random(semilla);
        int[] datos = new int[cantidad];
        for (int indice = 0; indice < cantidad; indice++)
        {
            datos[indice] = aleatorio.Next(-1_000, 1_000);
        }

        return datos;
    }

    /// <summary>Resultado correcto según la implementación de referencia de .NET.</summary>
    public static int[] OrdenadosComoReferencia(int[] datos)
    {
        int[] copia = (int[])datos.Clone();
        Array.Sort(copia);
        return copia;
    }
}
