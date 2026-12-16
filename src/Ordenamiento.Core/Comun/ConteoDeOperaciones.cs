namespace Ordenamiento.Core.Comun;

/// <summary>
/// Cantidad de operaciones elementales que realizó un ordenamiento. Sirve para comparar
/// algoritmos sin depender de la velocidad de la computadora.
/// </summary>
/// <param name="Comparaciones">Número de veces que se compararon dos elementos.</param>
/// <param name="Movimientos">Número de escrituras de un elemento en el arreglo o en un archivo.</param>
/// <param name="Pasadas">
/// Número de pasos completos del algoritmo: pasadas de Burbuja, particiones de Quicksort,
/// saltos de Shell, dígitos de Radix o fusiones de los métodos externos.
/// </param>
public readonly record struct ConteoDeOperaciones(long Comparaciones, long Movimientos, int Pasadas)
{
    /// <summary>
    /// Suma dos conteos. Se usa cuando un algoritmo delega parte del trabajo en otro. O(1).
    /// </summary>
    /// <param name="izquierdo">Primer conteo.</param>
    /// <param name="derecho">Segundo conteo.</param>
    /// <returns>Un conteo con la suma de cada campo.</returns>
    public static ConteoDeOperaciones operator +(ConteoDeOperaciones izquierdo, ConteoDeOperaciones derecho) =>
        new(
            izquierdo.Comparaciones + derecho.Comparaciones,
            izquierdo.Movimientos + derecho.Movimientos,
            izquierdo.Pasadas + derecho.Pasadas);
}
