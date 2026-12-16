namespace Ordenamiento.Core.Internos;

/// <summary>
/// Radix LSD (dígito menos significativo primero) en base 10 para enteros. Ordena por
/// unidades, luego por decenas, centenas, etc., con un conteo estable por dígito. No compara
/// elementos entre sí para decidir el orden.
/// <para>
/// Para aceptar negativos, a cada valor se le resta el mínimo del arreglo, de modo que todas
/// las claves quedan entre 0 y 2^32 - 1 sin cambiar el orden relativo.
/// </para>
/// <para>
/// Tiempo: O(d·(n + b)) en todos los casos, con d = dígitos de la clave mayor y b = 10.
/// Espacio adicional: O(n + b). Estable: sí.
/// </para>
/// </summary>
public sealed class OrdenamientoRadix : OrdenamientoInterno<int>
{
    private const int Base = 10;
    private const string PlantillaDeDigito =
        "distribución estable por el dígito {1} contado desde la derecha (divisor {0}) terminada";

    /// <inheritdoc />
    public override string Nombre => "Radix LSD";

    /// <inheritdoc />
    public override bool EsEstable => true;

    /// <summary>Hace una distribución por cada dígito de la clave mayor. O(d·(n + b)).</summary>
    /// <param name="datos">Arreglo con dos o más elementos.</param>
    protected override void OrdenarArreglo(int[] datos)
    {
        long minimo = BuscarMinimo(datos);
        uint claveMaxima = BuscarClaveMaxima(datos, minimo);
        int[] auxiliar = new int[datos.Length];

        int posicionDecimal = 1;
        // Se usa ulong para que 'divisor * Base' no se desborde al pasar del dígito 10.
        for (ulong divisor = 1; claveMaxima / divisor > 0; divisor *= Base)
        {
            DistribuirPorDigito(datos, auxiliar, minimo, divisor);
            TerminarPaso(datos, PlantillaDeDigito, (long)divisor, posicionDecimal);
            posicionDecimal++;
        }
    }

    /// <summary>
    /// Conteo estable por un dígito: cuenta cuántos valores tienen cada dígito, convierte los
    /// conteos en posiciones finales y coloca cada valor en un arreglo auxiliar. O(n + b).
    /// </summary>
    private void DistribuirPorDigito(int[] datos, int[] auxiliar, long minimo, ulong divisor)
    {
        Span<int> finDeCubeta = stackalloc int[Base];
        foreach (int valor in datos)
        {
            finDeCubeta[ObtenerDigito(valor, minimo, divisor)]++;
        }

        // Suma acumulada: finDeCubeta[d] pasa a ser el índice donde TERMINA la cubeta d
        // (sin incluirlo); la cubeta d ocupa las posiciones [finDeCubeta[d-1] .. finDeCubeta[d]-1].
        for (int digito = 1; digito < Base; digito++)
        {
            finDeCubeta[digito] += finDeCubeta[digito - 1];
        }

        // Se recorre de derecha a izquierda y cada cubeta se llena de su final hacia su inicio.
        // Así, entre dos valores con el mismo dígito, el que venía después sigue quedando después:
        // eso mantiene el trabajo de los dígitos anteriores y hace al método estable.
        for (int indice = datos.Length - 1; indice >= 0; indice--)
        {
            int digito = ObtenerDigito(datos[indice], minimo, divisor);
            finDeCubeta[digito]--;
            auxiliar[finDeCubeta[digito]] = datos[indice];
        }

        Array.Copy(auxiliar, datos, datos.Length);
        // n escrituras en el auxiliar más n escrituras al copiar de regreso.
        RegistrarMovimientos(2L * datos.Length);
    }

    /// <summary>Busca el mínimo para desplazar los valores y aceptar negativos. O(n).</summary>
    /// <param name="datos">Arreglo con al menos un elemento.</param>
    /// <returns>El mínimo, como long.</returns>
    private long BuscarMinimo(int[] datos)
    {
        int minimo = datos[0];
        for (int indice = 1; indice < datos.Length; indice++)
        {
            if (EsMenor(datos[indice], minimo))
            {
                minimo = datos[indice];
            }
        }

        return minimo;
    }

    /// <summary>Busca la clave desplazada más grande, que decide cuántos dígitos (pasadas) hacen falta. O(n).</summary>
    /// <param name="datos">Arreglo con al menos un elemento.</param>
    /// <param name="minimo">Mínimo de los datos.</param>
    /// <returns>Clave máxima (valor − mínimo).</returns>
    private uint BuscarClaveMaxima(int[] datos, long minimo)
    {
        int maximo = datos[0];
        for (int indice = 1; indice < datos.Length; indice++)
        {
            if (EsMayor(datos[indice], maximo))
            {
                maximo = datos[indice];
            }
        }

        return ConvertirAClave(maximo, minimo);
    }

    /// <summary>Extrae el dígito en base 10 de la clave desplazada en la posición indicada por el divisor. O(1).</summary>
    /// <param name="valor">Valor original.</param>
    /// <param name="minimo">Mínimo de los datos.</param>
    /// <param name="divisor">1, 10, 100… según la pasada.</param>
    /// <returns>Dígito entre 0 y 9.</returns>
    private static int ObtenerDigito(int valor, long minimo, ulong divisor) =>
        (int)(ConvertirAClave(valor, minimo) / divisor % Base);

    /// <summary>
    /// Desplaza el valor para que el mínimo valga 0. La resta se hace en long porque, por
    /// ejemplo, int.MaxValue - int.MinValue no cabe en int, pero sí en uint. O(1).
    /// </summary>
    private static uint ConvertirAClave(int valor, long minimo) => (uint)(valor - minimo);
}
