using Ordenamiento.Consola.Interfaz;
using Ordenamiento.Core;
using Ordenamiento.Core.Externos;
using Ordenamiento.Core.Internos;

namespace Ordenamiento.Consola.Algoritmos;

/// <summary>Crea la lista de los ocho algoritmos ya adaptados para los menús.</summary>
internal static class CatalogoDeConsola
{
    /// <summary>
    /// En la consola, Intercalación ordena bloques de 4 registros (en el banco son 4 096) para que
    /// una traza de 20 datos o menos muestre las corridas iniciales y las intercalaciones.
    /// </summary>
    private const int TamanoDeBloqueParaTraza = 4;

    /// <summary>Internos primero y externos después, en el mismo orden que el banco. O(1).</summary>
    public static IReadOnlyList<IAlgoritmoDeConsola> Crear(TextWriter salida, VistaDeArreglo vista)
    {
        var algoritmos = new List<IAlgoritmoDeConsola>();
        foreach (IOrdenamientoInterno<int> interno in CatalogoDeAlgoritmos.CrearInternos())
        {
            algoritmos.Add(new AlgoritmoInternoDeConsola(interno, salida, vista));
        }

        foreach (IOrdenamientoExterno externo in CatalogoDeAlgoritmos.CrearExternos(TamanoDeBloqueParaTraza))
        {
            algoritmos.Add(new AlgoritmoExternoDeConsola(externo, salida, vista));
        }

        return algoritmos;
    }
}
