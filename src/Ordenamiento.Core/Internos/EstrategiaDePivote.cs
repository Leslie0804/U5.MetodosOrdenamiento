namespace Ordenamiento.Core.Internos;

/// <summary>Forma en que Quicksort elige el pivote de cada partición.</summary>
public enum EstrategiaDePivote
{
    /// <summary>
    /// Toma el último elemento del rango. Es la versión clásica de los libros; con datos ya
    /// ordenados o en orden inverso produce particiones de tamaño n-1 y cae a O(n²).
    /// </summary>
    UltimoElemento,

    /// <summary>
    /// Toma la mediana entre el primero, el del centro y el último. Con datos ordenados o
    /// inversos elige justo el valor central, así que las particiones quedan equilibradas.
    /// </summary>
    MedianaDeTres,
}
