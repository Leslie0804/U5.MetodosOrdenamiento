using Ordenamiento.Consola.Algoritmos;
using Ordenamiento.Core.Comun;

namespace Ordenamiento.Consola.Opciones;

/// <summary>Pasos que repiten varias opciones: elegir un algoritmo y describir un conteo.</summary>
internal static class SelectorDeAlgoritmo
{
    /// <summary>Lista los algoritmos y pide al usuario que elija uno. O(a), con a algoritmos en el catálogo.</summary>
    public static IAlgoritmoDeConsola Elegir(ContextoDeConsola contexto)
    {
        IReadOnlyList<IAlgoritmoDeConsola> algoritmos = contexto.Algoritmos;
        contexto.Salida.WriteLine("Algoritmos disponibles:");
        for (int indice = 0; indice < algoritmos.Count; indice++)
        {
            IAlgoritmoDeConsola algoritmo = algoritmos[indice];
            string estabilidad = algoritmo.EsEstable ? "estable" : "no estable";
            contexto.Salida.WriteLine($"  {indice + 1}. {algoritmo.Nombre} ({algoritmo.Tipo}, {estabilidad})");
        }

        int eleccion = contexto.Entrada.LeerEnteroEnRango("Elige un algoritmo: ", 1, algoritmos.Count);
        return algoritmos[eleccion - 1];
    }

    /// <summary>Convierte un conteo en una frase para el usuario. O(1).</summary>
    public static string Describir(ConteoDeOperaciones conteo) =>
        $"comparaciones: {conteo.Comparaciones:N0}, movimientos: {conteo.Movimientos:N0}, pasos: {conteo.Pasadas:N0}";
}
