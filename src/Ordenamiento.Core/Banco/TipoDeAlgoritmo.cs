namespace Ordenamiento.Core.Banco;

/// <summary>Indica si un algoritmo trabaja en memoria o sobre archivos.</summary>
public enum TipoDeAlgoritmo
{
    /// <summary>Ordena un arreglo en memoria principal.</summary>
    Interno,

    /// <summary>Ordena un archivo en disco.</summary>
    Externo,
}
