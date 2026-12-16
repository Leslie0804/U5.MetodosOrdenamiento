namespace Ordenamiento.Core.Internos;

/// <summary>
/// Recibe el estado del arreglo cada vez que un ordenamiento interno termina un paso
/// (una pasada, una partición, un salto o un dígito). Permite mostrar una traza paso a paso
/// sin que el algoritmo dependa de la consola.
/// </summary>
/// <typeparam name="T">Tipo de los elementos que se ordenan.</typeparam>
public interface IObservadorDePasos<T>
{
    /// <summary>Se llama al terminar cada paso del algoritmo.</summary>
    /// <param name="numeroDePaso">Número del paso, empezando en 1.</param>
    /// <param name="descripcion">Qué hizo el algoritmo en ese paso.</param>
    /// <param name="estado">Contenido del arreglo después del paso.</param>
    void AlTerminarPaso(int numeroDePaso, string descripcion, ReadOnlySpan<T> estado);
}
