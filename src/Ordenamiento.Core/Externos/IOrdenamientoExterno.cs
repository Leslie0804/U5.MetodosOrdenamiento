using Ordenamiento.Core.Comun;

namespace Ordenamiento.Core.Externos;

/// <summary>
/// Algoritmo que ordena un archivo binario de enteros, de menor a mayor, leyendo y
/// escribiendo de forma secuencial. Está pensado para datos que no caben en memoria.
/// </summary>
public interface IOrdenamientoExterno
{
    /// <summary>Nombre del algoritmo para mostrarlo en menús, tablas y gráficas.</summary>
    string Nombre { get; }

    /// <summary>Indica si conserva el orden original de los registros con la misma clave.</summary>
    bool EsEstable { get; }

    /// <summary>Ordena el archivo en su lugar.</summary>
    /// <param name="rutaArchivo">Archivo binario de enteros; queda reemplazado por su versión ordenada.</param>
    /// <returns>Comparaciones, escrituras y pasadas realizadas.</returns>
    /// <exception cref="ArgumentException">Si la ruta está vacía.</exception>
    /// <exception cref="FileNotFoundException">Si el archivo no existe.</exception>
    /// <exception cref="InvalidOperationException">Si el archivo no contiene enteros completos.</exception>
    ConteoDeOperaciones Ordenar(string rutaArchivo);

    /// <summary>Ordena el archivo en su lugar e informa cada pasada a un observador.</summary>
    /// <param name="rutaArchivo">Archivo binario de enteros; queda reemplazado por su versión ordenada.</param>
    /// <param name="observador">Recibe los archivos de trabajo al terminar cada pasada.</param>
    /// <returns>Comparaciones, escrituras y pasadas realizadas.</returns>
    ConteoDeOperaciones Ordenar(string rutaArchivo, IObservadorDeArchivos observador);
}
