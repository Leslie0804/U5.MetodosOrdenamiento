namespace Ordenamiento.Core.Externos;

/// <summary>
/// Base de los métodos externos que trabajan con corridas (secuencias ordenadas) de longitud
/// fija que se duplica en cada pasada. Cada pasada tiene dos fases:
/// <list type="number">
/// <item>Partición: F se reparte en F1 y F2 alternando bloques de 'longitud' registros.</item>
/// <item>Fusión: se intercala cada corrida de F1 con la corrida correspondiente de F2 y el
/// resultado regresa a F con corridas del doble de largo.</item>
/// </list>
/// Lo comparten Mezcla Directa (empieza con longitud 1) e Intercalación (empieza con corridas
/// del tamaño de un bloque que ya se ordenó en memoria).
/// </summary>
public abstract class OrdenamientoPorCorridasFijas : OrdenamientoExterno
{
    private const int FactorDeCrecimiento = 2;
    private const string PlantillaDePasada =
        "corridas de {0}: F se repartió en F1 y F2 y se fusionó en corridas de {1}";

    /// <summary>
    /// Repite partición y fusión, duplicando la longitud de corrida, hasta que una sola corrida
    /// cubre todo el archivo. Hace ⌈log2(n / longitudInicial)⌉ pasadas de O(n) cada una.
    /// </summary>
    /// <param name="rutaArchivo">Archivo F que se ordena.</param>
    /// <param name="espacio">Carpeta con F1 y F2.</param>
    /// <param name="longitudInicial">Longitud de las corridas que ya están ordenadas en F.</param>
    protected void MezclarDesdeLongitud(string rutaArchivo, EspacioDeTrabajo espacio, long longitudInicial)
    {
        long totalDeRegistros = ArchivoDeEnteros.ContarRegistros(rutaArchivo);
        for (long longitud = longitudInicial; longitud < totalDeRegistros; longitud *= FactorDeCrecimiento)
        {
            ParticionarEnCorridasFijas(rutaArchivo, espacio.Auxiliar1, espacio.Auxiliar2, longitud);
            FusionarCorridasFijas(espacio.Auxiliar1, espacio.Auxiliar2, rutaArchivo, longitud);
            TerminarPaso(PlantillaDePasada, ArchivosPrincipales(rutaArchivo, espacio), longitud, longitud * FactorDeCrecimiento);
        }
    }

    /// <summary>
    /// Copia de F a F1 y F2 bloques de 'longitud' registros, alternando el destino. O(n).
    /// Así la corrida k de F1 y la corrida k de F2 son vecinas en el archivo original.
    /// </summary>
    private void ParticionarEnCorridasFijas(string rutaOrigen, string rutaF1, string rutaF2, long longitud)
    {
        using var origen = new LectorDeEnteros(rutaOrigen);
        using var f1 = new EscritorDeEnteros(rutaF1);
        using var f2 = new EscritorDeEnteros(rutaF2);

        bool tocaF1 = true;
        while (origen.HayDato)
        {
            TransferirHasta(origen, tocaF1 ? f1 : f2, longitud);
            tocaF1 = !tocaF1;
        }
    }

    /// <summary>
    /// Intercala por pares las corridas de F1 y F2 y escribe el resultado en F. O(n).
    /// </summary>
    private void FusionarCorridasFijas(string rutaF1, string rutaF2, string rutaDestino, long longitud)
    {
        using var f1 = new LectorDeEnteros(rutaF1);
        using var f2 = new LectorDeEnteros(rutaF2);
        using var destino = new EscritorDeEnteros(rutaDestino);

        while (f1.HayDato || f2.HayDato)
        {
            FusionarUnParDeCorridas(f1, f2, destino, longitud);
        }
    }

    /// <summary>Fusiona una corrida de longitud fija de F1 con la correspondiente de F2. O(2 · longitud).</summary>
    /// <param name="f1">Lector de F1.</param>
    /// <param name="f2">Lector de F2.</param>
    /// <param name="destino">Archivo destino.</param>
    /// <param name="longitud">Longitud de las corridas en esta pasada.</param>
    private void FusionarUnParDeCorridas(LectorDeEnteros f1, LectorDeEnteros f2, EscritorDeEnteros destino, long longitud)
    {
        // Cuántos registros faltan por tomar de la corrida actual de cada archivo.
        long pendientesF1 = longitud;
        long pendientesF2 = longitud;

        while (pendientesF1 > 0 && pendientesF2 > 0 && f1.HayDato && f2.HayDato)
        {
            // En empate se toma de F1: su corrida venía antes en el archivo original,
            // así los iguales conservan su orden relativo (estabilidad).
            if (EsMenorOIgual(f1.Actual, f2.Actual))
            {
                Transferir(f1, destino);
                pendientesF1--;
            }
            else
            {
                Transferir(f2, destino);
                pendientesF2--;
            }
        }

        // Una de las dos corridas se terminó; lo que queda de la otra ya está ordenado
        // y es mayor o igual a todo lo escrito, así que se copia tal cual.
        TransferirHasta(f1, destino, pendientesF1);
        TransferirHasta(f2, destino, pendientesF2);
    }
}
