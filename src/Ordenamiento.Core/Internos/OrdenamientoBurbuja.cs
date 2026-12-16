namespace Ordenamiento.Core.Internos;

/// <summary>
/// Ordenamiento por Burbuja con bandera de corte. En cada pasada compara vecinos y los
/// intercambia si están al revés; así el mayor de la zona desordenada "sube" hasta su lugar
/// final. Si una pasada no hace intercambios, el arreglo ya está ordenado y se detiene.
/// <para>Tiempo: mejor O(n) (ya ordenado), promedio O(n²), peor O(n²) (orden inverso).</para>
/// <para>Espacio adicional: O(1). Estable: sí.</para>
/// </summary>
/// <typeparam name="T">Tipo de los elementos.</typeparam>
public sealed class OrdenamientoBurbuja<T> : OrdenamientoInterno<T> where T : IComparable<T>
{
    private const string PlantillaDePasada =
        "el mayor de la zona desordenada quedó fijo en el índice {0}; intercambios en la pasada: {1}";

    /// <inheritdoc />
    public override string Nombre => "Burbuja";

    /// <inheritdoc />
    public override bool EsEstable => true;

    /// <summary>Recorre el arreglo con pasadas cada vez más cortas. O(n²) en el peor caso.</summary>
    /// <param name="datos">Arreglo con dos o más elementos.</param>
    protected override void OrdenarArreglo(T[] datos)
    {
        // Después de cada pasada, el último índice de la zona desordenada ya contiene su valor
        // definitivo; por eso la siguiente pasada se detiene una posición antes.
        for (int ultimoIndiceDesordenado = datos.Length - 1; ultimoIndiceDesordenado > 0; ultimoIndiceDesordenado--)
        {
            int intercambios = RealizarPasada(datos, ultimoIndiceDesordenado);
            TerminarPaso(datos, PlantillaDePasada, ultimoIndiceDesordenado, intercambios);

            // Si nadie se movió, todos los vecinos ya están en orden: el arreglo está ordenado.
            // Este corte es lo que convierte el mejor caso en O(n).
            if (intercambios == 0)
            {
                return;
            }
        }
    }

    /// <summary>Compara cada par de vecinos hasta el límite indicado. O(n).</summary>
    /// <returns>Cuántos intercambios se hicieron en la pasada.</returns>
    private int RealizarPasada(T[] datos, int ultimoIndiceDesordenado)
    {
        int intercambios = 0;
        for (int izquierdo = 0; izquierdo < ultimoIndiceDesordenado; izquierdo++)
        {
            // Solo se intercambia cuando el izquierdo es ESTRICTAMENTE mayor. Con valores iguales
            // no hay movimiento, y por eso dos iguales nunca cambian su orden relativo (estabilidad).
            if (EsMayor(datos[izquierdo], datos[izquierdo + 1]))
            {
                Intercambiar(datos, izquierdo, izquierdo + 1);
                intercambios++;
            }
        }

        return intercambios;
    }
}
