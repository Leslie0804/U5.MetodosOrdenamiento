using Ordenamiento.Core.Comun;

namespace Ordenamiento.Core.Banco;

/// <summary>Indica si un algoritmo trabaja en memoria o sobre archivos.</summary>
public enum TipoDeAlgoritmo
{
    /// <summary>Ordena un arreglo en memoria principal.</summary>
    Interno,

    /// <summary>Ordena un archivo en disco.</summary>
    Externo,
}

/// <summary>
/// Adaptador que permite al banco de pruebas medir de la misma forma un ordenamiento interno
/// (arreglo) y uno externo (archivo). Separa la preparación de la entrada, que no se
/// cronometra, de la ejecución, que sí se cronometra.
/// </summary>
public interface IAlgoritmoMedible : IDisposable
{
    /// <summary>Nombre del algoritmo.</summary>
    string Nombre { get; }

    /// <summary>Si es interno o externo.</summary>
    TipoDeAlgoritmo Tipo { get; }

    /// <summary>Deja lista una copia de los datos originales para ordenarla. No se cronometra.</summary>
    /// <param name="datosOriginales">Datos de entrada; no se modifican.</param>
    void Preparar(int[] datosOriginales);

    /// <summary>Ordena la copia preparada. Es la única parte que se cronometra.</summary>
    /// <returns>Comparaciones, movimientos y pasadas.</returns>
    /// <exception cref="InvalidOperationException">Si no se llamó antes a <see cref="Preparar"/>.</exception>
    ConteoDeOperaciones Ejecutar();

    /// <summary>Devuelve el resultado de la última ejecución para verificarlo.</summary>
    /// <returns>Los datos tal como quedaron.</returns>
    int[] ObtenerResultado();
}
