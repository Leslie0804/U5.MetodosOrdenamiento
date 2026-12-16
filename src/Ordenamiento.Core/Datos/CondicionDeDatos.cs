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

/// <summary>Textos legibles para <see cref="CondicionDeDatos"/>.</summary>
public static class CondicionDeDatosExtensiones
{
    /// <summary>Devuelve el nombre de la condición para tablas y reportes. O(1).</summary>
    /// <param name="condicion">Condición que se describe.</param>
    /// <returns>Texto en español.</returns>
    public static string Describir(this CondicionDeDatos condicion) => condicion switch
    {
        CondicionDeDatos.Aleatorio => "Aleatorio",
        CondicionDeDatos.Ordenado => "Ordenado",
        CondicionDeDatos.Inverso => "Inverso",
        _ => throw new ArgumentOutOfRangeException(nameof(condicion), condicion, "La condición de datos no es válida."),
    };
}
