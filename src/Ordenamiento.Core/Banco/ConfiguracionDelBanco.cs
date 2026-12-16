using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Datos;

namespace Ordenamiento.Core.Banco;

/// <summary>Qué tamaños y qué condiciones de datos recorre el banco de pruebas.</summary>
public sealed class ConfiguracionDelBanco
{
    private static readonly CondicionDeDatos[] TodasLasCondiciones =
        [CondicionDeDatos.Aleatorio, CondicionDeDatos.Ordenado, CondicionDeDatos.Inverso];

    /// <summary>Crea una configuración. O(t + c), con t tamaños y c condiciones.</summary>
    /// <param name="tamanos">Tamaños de los conjuntos de datos; cada uno debe ser 0 o mayor.</param>
    /// <param name="condiciones">Condiciones que se prueban con cada tamaño.</param>
    /// <param name="semilla">Semilla del generador de datos.</param>
    /// <exception cref="ArgumentNullException">Si alguna lista es nula.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Si algún tamaño es negativo.</exception>
    public ConfiguracionDelBanco(IReadOnlyList<int> tamanos, IReadOnlyList<CondicionDeDatos> condiciones, int semilla)
    {
        Validar.NoNulo(tamanos);
        Validar.NoNulo(condiciones);
        foreach (int tamano in tamanos)
        {
            Validar.MayorOIgualA(tamano, 0);
        }

        Tamanos = tamanos;
        Condiciones = condiciones;
        Semilla = semilla;
    }

    /// <summary>La configuración que pide la práctica: 10 000, 50 000 y 100 000 registros.</summary>
    public static ConfiguracionDelBanco Completa { get; } =
        new([10_000, 50_000, 100_000], TodasLasCondiciones, GeneradorDeDatos.SemillaPredeterminada);

    /// <summary>Una versión corta (1 000, 5 000 y 10 000) para demostraciones en clase.</summary>
    public static ConfiguracionDelBanco Rapida { get; } =
        new([1_000, 5_000, 10_000], TodasLasCondiciones, GeneradorDeDatos.SemillaPredeterminada);

    /// <summary>Tamaños de los conjuntos de datos.</summary>
    public IReadOnlyList<int> Tamanos { get; }

    /// <summary>Condiciones de orden inicial.</summary>
    public IReadOnlyList<CondicionDeDatos> Condiciones { get; }

    /// <summary>Semilla del generador.</summary>
    public int Semilla { get; }
}
