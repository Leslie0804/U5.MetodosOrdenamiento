namespace Ordenamiento.Tests.Soporte;

/// <summary>
/// Elemento para probar estabilidad: se ordena solo por <see cref="Clave"/>, y
/// <see cref="OrdenOriginal"/> guarda la posición que tenía antes de ordenar.
/// </summary>
internal readonly record struct Registro(int Clave, int OrdenOriginal) : IComparable<Registro>
{
    /// <summary>Compara solo por la clave, para poder comprobar la estabilidad. O(1).</summary>
    /// <param name="otro">Registro con el que se compara.</param>
    /// <returns>Negativo, cero o positivo.</returns>
    public int CompareTo(Registro otro) => Clave.CompareTo(otro.Clave);

    /// <summary>Crea registros numerando su posición original desde 0.</summary>
    public static Registro[] DesdeClaves(params int[] claves)
    {
        var registros = new Registro[claves.Length];
        for (int indice = 0; indice < claves.Length; indice++)
        {
            registros[indice] = new Registro(claves[indice], indice);
        }

        return registros;
    }

    /// <summary>Indica si los registros con la misma clave conservan su orden original.</summary>
    public static bool ConservanOrdenDeIguales(Registro[] ordenados)
    {
        for (int indice = 1; indice < ordenados.Length; indice++)
        {
            Registro anterior = ordenados[indice - 1];
            Registro actual = ordenados[indice];
            if (anterior.Clave == actual.Clave && anterior.OrdenOriginal > actual.OrdenOriginal)
            {
                return false;
            }
        }

        return true;
    }
}
