using Ordenamiento.Core.Comun;

namespace Ordenamiento.Consola.Algoritmos;

/// <summary>
/// Vista común de un algoritmo para los menús: permite ordenar una lista en memoria tanto con
/// un método interno como con uno externo (que trabaja sobre un archivo temporal).
/// </summary>
internal interface IAlgoritmoDeConsola
{
    /// <summary>Nombre del algoritmo.</summary>
    string Nombre { get; }

    /// <summary>"interno" o "externo".</summary>
    string Tipo { get; }

    /// <summary>Si conserva el orden de los iguales.</summary>
    bool EsEstable { get; }

    /// <summary>Ordena los datos en su lugar sin mostrar pasos.</summary>
    /// <param name="datos">Arreglo que se ordena.</param>
    /// <returns>Conteo de operaciones.</returns>
    ConteoDeOperaciones Ordenar(int[] datos);

    /// <summary>Ordena los datos en su lugar y escribe cada paso en la consola.</summary>
    /// <param name="datos">Arreglo que se ordena.</param>
    /// <returns>Conteo de operaciones.</returns>
    ConteoDeOperaciones OrdenarMostrandoPasos(int[] datos);
}
