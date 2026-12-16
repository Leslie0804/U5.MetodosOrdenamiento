using Ordenamiento.Core.Comun;

namespace Ordenamiento.Core.Internos;

/// <summary>
/// ShellSort (Shell, 1959) con la secuencia de saltos de Knuth: 1, 4, 13, 40, 121...
/// (h = 3h + 1). Aplica inserción entre elementos separados por un salto grande, para mover
/// rápido los valores lejanos, y reduce el salto hasta 1, que es una inserción normal
/// sobre un arreglo casi ordenado.
/// <para>
/// Tiempo con la secuencia de Knuth: mejor O(n log n) (ya ordenado), promedio cercano a
/// O(n^1.25) según mediciones empíricas, peor O(n^1.5).
/// </para>
/// <para>Espacio adicional: O(1). Estable: no (los saltos largos brincan sobre iguales).</para>
/// </summary>
/// <typeparam name="T">Tipo de los elementos.</typeparam>
public sealed class OrdenamientoShell<T> : OrdenamientoInterno<T> where T : IComparable<T>
{
    private const int FactorDeKnuth = 3;
    private const string PlantillaDeSalto =
        "inserción con salto h = {0} terminada: los elementos separados por {0} posición(es) quedaron en orden entre sí";

    /// <inheritdoc />
    public override string Nombre => "ShellSort";

    /// <inheritdoc />
    public override bool EsEstable => false;

    /// <summary>
    /// Calcula los saltos de Knuth que se usarán para un arreglo de la cantidad dada, de
    /// mayor a menor. El salto inicial es el mayor h de la secuencia que no rebasa n/3,
    /// como recomienda Knuth. O(log n).
    /// </summary>
    /// <param name="cantidad">Número de elementos del arreglo.</param>
    /// <returns>Los saltos en orden decreciente; siempre termina en 1.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Si la cantidad es negativa.</exception>
    public static int[] CalcularSaltos(int cantidad)
    {
        Validar.MayorOIgualA(cantidad, 0);

        int saltoInicial = 1;
        int numeroDeSaltos = 1;
        while (saltoInicial < cantidad / FactorDeKnuth)
        {
            saltoInicial = (FactorDeKnuth * saltoInicial) + 1;
            numeroDeSaltos++;
        }

        int[] saltos = new int[numeroDeSaltos];
        int salto = saltoInicial;
        for (int indice = 0; indice < numeroDeSaltos; indice++)
        {
            saltos[indice] = salto;
            // Con división entera, (3h + 1) / 3 = h: se recorre la secuencia hacia atrás sin guardarla.
            salto /= FactorDeKnuth;
        }

        return saltos;
    }

    /// <summary>Aplica una inserción por cada salto, del mayor al menor. O(n^1.5) peor caso.</summary>
    /// <param name="datos">Arreglo con dos o más elementos.</param>
    protected override void OrdenarArreglo(T[] datos)
    {
        foreach (int salto in CalcularSaltos(datos.Length))
        {
            OrdenarPorInsercionConSalto(datos, salto);
            TerminarPaso(datos, PlantillaDeSalto, salto);
        }
    }

    /// <summary>
    /// Inserción entre elementos que están a 'salto' posiciones de distancia.
    /// Con salto 1 es exactamente el ordenamiento por inserción. O(n²/salto) peor caso.
    /// </summary>
    private void OrdenarPorInsercionConSalto(T[] datos, int salto)
    {
        for (int siguiente = salto; siguiente < datos.Length; siguiente++)
        {
            T elementoAInsertar = datos[siguiente];
            int hueco = siguiente;

            // Los mayores que 'elementoAInsertar' se recorren 'salto' lugares a la derecha.
            // El hueco va retrocediendo hasta la posición donde el elemento debe quedar.
            while (hueco >= salto && EsMayor(datos[hueco - salto], elementoAInsertar))
            {
                Asignar(datos, hueco, datos[hueco - salto]);
                hueco -= salto;
            }

            // Si el hueco no se movió, el elemento ya estaba en su lugar y no se escribe de nuevo.
            if (hueco != siguiente)
            {
                Asignar(datos, hueco, elementoAInsertar);
            }
        }
    }
}
