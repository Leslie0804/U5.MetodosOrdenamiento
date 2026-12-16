namespace Ordenamiento.Core.Externos;

/// <summary>
/// Mezcla Directa (straight merge). Parte de corridas de longitud 1 y en cada pasada reparte
/// F en F1 y F2 y los fusiona en corridas del doble de largo: 1, 2, 4, 8... No aprovecha
/// ningún orden previo de los datos.
/// <para>Tiempo: O(n log n) en mejor, promedio y peor caso (⌈log2 n⌉ pasadas de O(n)).</para>
/// <para>Espacio: O(1) en memoria y O(n) en disco (F1 y F2). Estable: sí.</para>
/// </summary>
public sealed class OrdenamientoMezclaDirecta : OrdenamientoPorCorridasFijas
{
    private const long LongitudInicialDeCorrida = 1;

    /// <inheritdoc />
    public override string Nombre => "Mezcla Directa";

    /// <inheritdoc />
    public override bool EsEstable => true;

    /// <summary>Ejecuta las pasadas a partir de corridas de un registro. O(n log n).</summary>
    /// <param name="rutaArchivo">Archivo con dos o más registros.</param>
    /// <param name="espacio">Carpeta con F1 y F2.</param>
    protected override void OrdenarArchivo(string rutaArchivo, EspacioDeTrabajo espacio) =>
        MezclarDesdeLongitud(rutaArchivo, espacio, LongitudInicialDeCorrida);
}
