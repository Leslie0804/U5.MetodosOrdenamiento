namespace Ordenamiento.Core.Datos;

/// <summary>Orden inicial de los datos con los que se mide un algoritmo.</summary>
public enum CondicionDeDatos
{
    /// <summary>Valores en orden aleatorio: representa el caso promedio.</summary>
    Aleatorio,

    /// <summary>Valores ya ordenados de menor a mayor.</summary>
    Ordenado,

    /// <summary>Valores ordenados de mayor a menor.</summary>
    Inverso,
}
