namespace Ordenamiento.Core.Internos;

/// <summary>
/// Quicksort (Hoare, 1962) con partición de Lomuto. Elige un pivote, deja a su izquierda los
/// menores y a su derecha los mayores o iguales, y repite en cada lado.
/// <para>Tiempo: mejor O(n log n), promedio O(n log n), peor O(n²).</para>
/// <para>
/// Con pivote último, el peor caso aparece con datos ordenados o inversos; con mediana de
/// tres esos dos casos se vuelven O(n log n). Con muchos valores repetidos ambas variantes
/// se degradan, porque Lomuto manda todos los iguales al mismo lado.
/// </para>
/// <para>Espacio adicional: O(log n) por la pila de llamadas. Estable: no.</para>
/// </summary>
/// <typeparam name="T">Tipo de los elementos.</typeparam>
public sealed class OrdenamientoQuicksort<T> : OrdenamientoInterno<T> where T : IComparable<T>
{
    private const string PlantillaDeParticion =
        "rango [{0}..{1}] particionado; el pivote quedó fijo en el índice {2}";

    private readonly EstrategiaDePivote _estrategia;

    /// <summary>Crea un Quicksort con la estrategia de pivote indicada. O(1).</summary>
    /// <param name="estrategia">Cómo se elige el pivote de cada partición.</param>
    /// <exception cref="ArgumentOutOfRangeException">Si la estrategia no existe.</exception>
    public OrdenamientoQuicksort(EstrategiaDePivote estrategia)
    {
        if (!Enum.IsDefined(estrategia))
        {
            throw new ArgumentOutOfRangeException(nameof(estrategia), estrategia, "La estrategia de pivote no es válida.");
        }

        _estrategia = estrategia;
    }

    /// <inheritdoc />
    public override string Nombre => _estrategia == EstrategiaDePivote.MedianaDeTres
        ? "Quicksort (mediana de 3)"
        : "Quicksort (pivote último)";

    /// <inheritdoc />
    public override bool EsEstable => false;

    /// <summary>Ordena todo el arreglo. O(n log n) promedio, O(n²) peor caso.</summary>
    /// <param name="datos">Arreglo con dos o más elementos.</param>
    protected override void OrdenarArreglo(T[] datos) => OrdenarRango(datos, 0, datos.Length - 1);

    /// <summary>
    /// Ordena el rango [inicio..fin]. Hace la llamada recursiva solo sobre la parte más
    /// pequeña y resuelve la más grande con el ciclo. Así la pila crece a lo más log2(n)
    /// niveles, aun en el peor caso. Sin este cuidado, 100 000 datos ordenados con pivote
    /// último provocarían 100 000 llamadas anidadas y un desbordamiento de pila que
    /// cerraría el programa sin poder atraparlo. O(n log n) promedio y O(n²) en el peor caso; pila O(log n).
    /// </summary>
    private void OrdenarRango(T[] datos, int inicio, int fin)
    {
        while (inicio < fin)
        {
            int posicionDelPivote = Particionar(datos, inicio, fin);
            TerminarPaso(datos, PlantillaDeParticion, inicio, fin, posicionDelPivote);

            int tamanoIzquierdo = posicionDelPivote - inicio;
            int tamanoDerecho = fin - posicionDelPivote;
            if (tamanoIzquierdo < tamanoDerecho)
            {
                OrdenarRango(datos, inicio, posicionDelPivote - 1);
                inicio = posicionDelPivote + 1; // el ciclo sigue con la parte derecha (la grande)
            }
            else
            {
                OrdenarRango(datos, posicionDelPivote + 1, fin);
                fin = posicionDelPivote - 1; // el ciclo sigue con la parte izquierda (la grande)
            }
        }
    }

    /// <summary>
    /// Partición de Lomuto: al terminar, los menores que el pivote quedan en
    /// [inicio..p-1], el pivote en p y los mayores o iguales en [p+1..fin]. O(n) en el rango.
    /// </summary>
    /// <returns>La posición final del pivote.</returns>
    private int Particionar(T[] datos, int inicio, int fin)
    {
        ColocarPivoteAlFinal(datos, inicio, fin);
        T pivote = datos[fin];

        // 'fronteraDeMenores' apunta a la primera casilla que sigue a la zona de menores.
        // Cada vez que aparece un menor, se manda a esa casilla y la frontera avanza una posición.
        int fronteraDeMenores = inicio;
        for (int actual = inicio; actual < fin; actual++)
        {
            if (!EsMenor(datos[actual], pivote))
            {
                continue;
            }

            // Si ambos índices coinciden, el elemento ya está en la zona de menores: no hace falta moverlo.
            if (fronteraDeMenores != actual)
            {
                Intercambiar(datos, fronteraDeMenores, actual);
            }

            fronteraDeMenores++;
        }

        // El pivote se coloca justo después del último menor: esa es su posición definitiva.
        if (fronteraDeMenores != fin)
        {
            Intercambiar(datos, fronteraDeMenores, fin);
        }

        return fronteraDeMenores;
    }

    /// <summary>Deja el pivote elegido en la posición <paramref name="fin"/>, donde lo espera la partición de Lomuto. O(1).</summary>
    /// <param name="datos">Arreglo que se ordena.</param>
    /// <param name="inicio">Inicio del rango.</param>
    /// <param name="fin">Fin del rango.</param>
    private void ColocarPivoteAlFinal(T[] datos, int inicio, int fin)
    {
        // Con pivote último no hay nada que mover: el pivote ya está en 'fin'.
        if (_estrategia == EstrategiaDePivote.MedianaDeTres)
        {
            ColocarMedianaDeTresAlFinal(datos, inicio, fin);
        }
    }

    /// <summary>
    /// Ordena entre sí el primero, el central y el último del rango, y lleva el central
    /// (la mediana) a la posición 'fin', que es donde Lomuto espera al pivote. O(1).
    /// </summary>
    private void ColocarMedianaDeTresAlFinal(T[] datos, int inicio, int fin)
    {
        // Se calcula así y no como (inicio + fin) / 2 para evitar desbordar int con índices grandes.
        int medio = inicio + ((fin - inicio) / 2);

        if (EsMenor(datos[medio], datos[inicio]))
        {
            Intercambiar(datos, medio, inicio);
        }

        if (EsMenor(datos[fin], datos[inicio]))
        {
            Intercambiar(datos, fin, inicio);
        }

        if (EsMenor(datos[fin], datos[medio]))
        {
            Intercambiar(datos, fin, medio);
        }

        // Ahora datos[inicio] <= datos[medio] <= datos[fin]; la mediana está en 'medio'.
        if (medio != fin)
        {
            Intercambiar(datos, medio, fin);
        }
    }
}
