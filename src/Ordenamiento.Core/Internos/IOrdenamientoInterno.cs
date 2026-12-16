using Ordenamiento.Core.Comun;

namespace Ordenamiento.Core.Internos;

/// <summary>
/// Algoritmo que ordena un arreglo completo en memoria principal, de menor a mayor.
/// </summary>
/// <typeparam name="T">Tipo de los elementos que se ordenan.</typeparam>
public interface IOrdenamientoInterno<T>
{
    /// <summary>Nombre del algoritmo para mostrarlo en menús, tablas y gráficas.</summary>
    string Nombre { get; }

    /// <summary>Indica si conserva el orden original de los elementos con la misma clave.</summary>
    bool EsEstable { get; }

    /// <summary>Ordena el arreglo en su lugar.</summary>
    /// <param name="datos">Arreglo que se ordena; queda modificado.</param>
    /// <returns>Comparaciones, movimientos y pasadas que realizó el algoritmo.</returns>
    /// <exception cref="ArgumentNullException">Si <paramref name="datos"/> es nulo.</exception>
    ConteoDeOperaciones Ordenar(T[] datos);

    /// <summary>Ordena el arreglo en su lugar e informa cada paso a un observador.</summary>
    /// <param name="datos">Arreglo que se ordena; queda modificado.</param>
    /// <param name="observador">Recibe el estado del arreglo al terminar cada paso.</param>
    /// <returns>Comparaciones, movimientos y pasadas que realizó el algoritmo.</returns>
    /// <exception cref="ArgumentNullException">Si algún argumento es nulo.</exception>
    ConteoDeOperaciones Ordenar(T[] datos, IObservadorDePasos<T> observador);
}
