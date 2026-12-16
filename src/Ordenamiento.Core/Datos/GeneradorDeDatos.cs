using Ordenamiento.Core.Comun;

namespace Ordenamiento.Core.Datos;

/// <summary>
/// Genera arreglos de enteros pseudoaleatorios con una semilla fija, para que cada corrida
/// del banco de pruebas use exactamente los mismos datos y los resultados se puedan repetir.
/// </summary>
public sealed class GeneradorDeDatos
{
    /// <summary>Semilla que se usa si no se indica otra (los dígitos de la matrícula I25050555).</summary>
    public const int SemillaPredeterminada = 25050555;

    /// <summary>Límite superior (exclusivo) predeterminado de los valores: 0 ≤ valor &lt; 1 000 000.</summary>
    public const int ValorMaximoExclusivoPredeterminado = 1_000_000;

    private readonly int _semilla;
    private readonly int _valorMaximoExclusivo;

    /// <summary>Crea un generador con la semilla y el rango de valores indicados. O(1).</summary>
    /// <param name="semilla">Semilla del generador pseudoaleatorio.</param>
    /// <param name="valorMaximoExclusivo">Los valores quedan entre 0 y este número menos 1.</param>
    /// <exception cref="ArgumentOutOfRangeException">Si el valor máximo es menor que 1.</exception>
    public GeneradorDeDatos(int semilla = SemillaPredeterminada, int valorMaximoExclusivo = ValorMaximoExclusivoPredeterminado)
    {
        Validar.MayorOIgualA(valorMaximoExclusivo, 1);
        _semilla = semilla;
        _valorMaximoExclusivo = valorMaximoExclusivo;
    }

    /// <summary>
    /// Genera <paramref name="cantidad"/> enteros con la condición pedida. Los tres arreglos de
    /// un mismo tamaño contienen los mismos valores; solo cambia su orden. O(n) para aleatorio
    /// y O(n log n) para ordenado e inverso.
    /// </summary>
    /// <param name="cantidad">Número de elementos.</param>
    /// <param name="condicion">Orden inicial que deben tener.</param>
    /// <returns>Un arreglo nuevo.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Si la cantidad es negativa o la condición no existe.</exception>
    public int[] Generar(int cantidad, CondicionDeDatos condicion)
    {
        Validar.MayorOIgualA(cantidad, 0);
        int[] datos = GenerarAleatorios(cantidad);

        switch (condicion)
        {
            case CondicionDeDatos.Aleatorio:
                break;
            case CondicionDeDatos.Ordenado:
                // Se usa el ordenamiento de .NET solo para PREPARAR la entrada: es una implementación
                // de referencia confiable y no forma parte de lo que se mide.
                Array.Sort(datos);
                break;
            case CondicionDeDatos.Inverso:
                Array.Sort(datos);
                Array.Reverse(datos);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(condicion), condicion, "La condición de datos no es válida.");
        }

        return datos;
    }

    /// <summary>Genera enteros uniformes en [0, máximo) a partir de la semilla. O(n).</summary>
    /// <param name="cantidad">Número de datos.</param>
    /// <returns>Datos en orden aleatorio.</returns>
    private int[] GenerarAleatorios(int cantidad)
    {
        // Se crea un Random nuevo en cada llamada para que el resultado dependa solo de la
        // semilla y de la cantidad, y no de cuántas veces se haya llamado antes al generador.
        var aleatorio = new Random(_semilla);
        int[] datos = new int[cantidad];
        for (int indice = 0; indice < cantidad; indice++)
        {
            datos[indice] = aleatorio.Next(_valorMaximoExclusivo);
        }

        return datos;
    }
}
