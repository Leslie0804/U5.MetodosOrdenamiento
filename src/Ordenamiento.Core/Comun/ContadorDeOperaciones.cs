namespace Ordenamiento.Core.Comun;

/// <summary>
/// Acumula comparaciones, movimientos y pasadas mientras un algoritmo trabaja.
/// Concentra el conteo en un solo lugar para que todos los algoritmos midan igual.
/// No es seguro para usarse desde varios hilos a la vez.
/// </summary>
internal sealed class ContadorDeOperaciones
{
    private long _comparaciones;
    private long _movimientos;
    private int _pasadas;

    /// <summary>Pone los tres contadores en cero antes de un nuevo ordenamiento. O(1).</summary>
    public void Reiniciar()
    {
        _comparaciones = 0;
        _movimientos = 0;
        _pasadas = 0;
    }

    /// <summary>Suma una comparación. O(1).</summary>
    public void RegistrarComparacion() => _comparaciones++;

    /// <summary>Suma una escritura de un elemento. O(1).</summary>
    public void RegistrarMovimiento() => _movimientos++;

    /// <summary>Suma varias escrituras de una sola vez. O(1).</summary>
    /// <param name="cantidad">Número de escrituras realizadas.</param>
    public void RegistrarMovimientos(long cantidad) => _movimientos += cantidad;

    /// <summary>Suma una pasada y devuelve su número (empieza en 1). O(1).</summary>
    /// <returns>El número de la pasada que acaba de terminar.</returns>
    public int RegistrarPasada() => ++_pasadas;

    /// <summary>Agrega un conteo producido por otro algoritmo al que se delegó trabajo. O(1).</summary>
    /// <param name="conteo">Conteo que se va a sumar.</param>
    public void Agregar(ConteoDeOperaciones conteo)
    {
        _comparaciones += conteo.Comparaciones;
        _movimientos += conteo.Movimientos;
    }

    /// <summary>Devuelve una copia inmutable de los contadores actuales. O(1).</summary>
    /// <returns>El conteo acumulado.</returns>
    public ConteoDeOperaciones ObtenerConteo() => new(_comparaciones, _movimientos, _pasadas);
}
