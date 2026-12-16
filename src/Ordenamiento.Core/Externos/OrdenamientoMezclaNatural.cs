namespace Ordenamiento.Core.Externos;

/// <summary>
/// Mezcla Natural. Igual que Mezcla Directa reparte F en F1 y F2 y los fusiona, pero en lugar
/// de corridas de longitud fija usa las corridas naturales: tramos que ya vienen en orden
/// ascendente en los datos. Aprovecha el orden previo: si F ya está ordenado, lo detecta en
/// una sola lectura y termina.
/// <para>Tiempo: mejor O(n) (ya ordenado), promedio y peor O(n log n).</para>
/// <para>
/// Espacio: O(1) en memoria y O(n) en disco. Estable: no garantizado. Al repartir, dos
/// corridas que caen en el mismo archivo pueden unirse en una sola corrida natural, y
/// entonces un registro posterior puede salir antes que un igual que venía antes.
/// </para>
/// </summary>
public sealed class OrdenamientoMezclaNatural : OrdenamientoExterno
{
    private const int CorridasDeUnArchivoOrdenado = 1;
    private const string PlantillaDePasada =
        "{0} corridas naturales de F repartidas en F1 y F2; la fusión escribió {1} corrida(s) en F";

    /// <inheritdoc />
    public override string Nombre => "Mezcla Natural";

    /// <inheritdoc />
    public override bool EsEstable => false;

    /// <summary>
    /// Repite partición y fusión hasta que F tiene una sola corrida natural.
    /// O(n) si ya estaba ordenado; O(n log n) en otro caso.
    /// </summary>
    /// <param name="rutaArchivo">Archivo con dos o más registros.</param>
    /// <param name="espacio">Carpeta con F1 y F2.</param>
    protected override void OrdenarArchivo(string rutaArchivo, EspacioDeTrabajo espacio)
    {
        int corridasEnF = ParticionarEnCorridasNaturales(rutaArchivo, espacio.Auxiliar1, espacio.Auxiliar2);
        while (corridasEnF > CorridasDeUnArchivoOrdenado)
        {
            int corridasEscritas = FusionarCorridasNaturales(espacio.Auxiliar1, espacio.Auxiliar2, rutaArchivo);
            TerminarPaso(PlantillaDePasada, ArchivosPrincipales(rutaArchivo, espacio), corridasEnF, corridasEscritas);

            // Si la fusión produjo una sola corrida, F ya quedó ordenado y no hace falta
            // otra partición solo para comprobarlo.
            if (corridasEscritas == CorridasDeUnArchivoOrdenado)
            {
                return;
            }

            corridasEnF = ParticionarEnCorridasNaturales(rutaArchivo, espacio.Auxiliar1, espacio.Auxiliar2);
        }
    }

    /// <summary>
    /// Copia las corridas naturales de F alternadamente a F1 y F2. O(n).
    /// </summary>
    /// <returns>Cuántas corridas naturales tiene F; 1 significa que ya está ordenado.</returns>
    private int ParticionarEnCorridasNaturales(string rutaOrigen, string rutaF1, string rutaF2)
    {
        using var origen = new LectorDeEnteros(rutaOrigen);
        using var f1 = new EscritorDeEnteros(rutaF1);
        using var f2 = new EscritorDeEnteros(rutaF2);

        int corridas = 0;
        while (origen.HayDato)
        {
            // Corridas pares a F1 e impares a F2.
            CopiarCorridaNatural(origen, corridas % 2 == 0 ? f1 : f2);
            corridas++;
        }

        return corridas;
    }

    /// <summary>
    /// Fusiona la primera corrida de F1 con la primera de F2, la segunda con la segunda, etc.
    /// Las que sobran en un archivo se copian sin cambios. O(n).
    /// </summary>
    /// <returns>Cuántas corridas se escribieron en F.</returns>
    private int FusionarCorridasNaturales(string rutaF1, string rutaF2, string rutaDestino)
    {
        using var f1 = new LectorDeEnteros(rutaF1);
        using var f2 = new LectorDeEnteros(rutaF2);
        using var destino = new EscritorDeEnteros(rutaDestino);

        int corridasEscritas = 0;
        while (f1.HayDato && f2.HayDato)
        {
            FusionarUnParDeCorridas(f1, f2, destino);
            corridasEscritas++;
        }

        corridasEscritas += CopiarCorridasRestantes(f1, destino);
        corridasEscritas += CopiarCorridasRestantes(f2, destino);
        return corridasEscritas;
    }

    /// <summary>Fusiona la corrida actual de F1 con la de F2 hasta que una termine y copia el resto de la otra. O(r1 + r2), con r1 y r2 sus longitudes.</summary>
    /// <param name="f1">Lector de F1.</param>
    /// <param name="f2">Lector de F2.</param>
    /// <param name="destino">Archivo destino.</param>
    private void FusionarUnParDeCorridas(LectorDeEnteros f1, LectorDeEnteros f2, EscritorDeEnteros destino)
    {
        bool terminoCorridaF1 = false;
        bool terminoCorridaF2 = false;
        while (!terminoCorridaF1 && !terminoCorridaF2)
        {
            if (EsMenorOIgual(f1.Actual, f2.Actual))
            {
                terminoCorridaF1 = TransferirYDetectarFinDeCorrida(f1, destino);
            }
            else
            {
                terminoCorridaF2 = TransferirYDetectarFinDeCorrida(f2, destino);
            }
        }

        // Una corrida se agotó; lo que queda de la otra ya está en orden y se copia completo.
        if (!terminoCorridaF1)
        {
            CopiarCorridaNatural(f1, destino);
        }

        if (!terminoCorridaF2)
        {
            CopiarCorridaNatural(f2, destino);
        }
    }

    /// <summary>Copia tal cual las corridas que sobran cuando el otro archivo ya se agotó. O(registros restantes).</summary>
    /// <param name="origen">Archivo con corridas sobrantes.</param>
    /// <param name="destino">Archivo destino.</param>
    /// <returns>Corridas copiadas.</returns>
    private int CopiarCorridasRestantes(LectorDeEnteros origen, EscritorDeEnteros destino)
    {
        int corridas = 0;
        while (origen.HayDato)
        {
            CopiarCorridaNatural(origen, destino);
            corridas++;
        }

        return corridas;
    }

    /// <summary>Copia registros hasta detectar el fin de la corrida natural actual. O(longitud de la corrida).</summary>
    /// <param name="origen">Archivo de origen.</param>
    /// <param name="destino">Archivo destino.</param>
    private void CopiarCorridaNatural(LectorDeEnteros origen, EscritorDeEnteros destino)
    {
        bool terminoCorrida;
        do
        {
            terminoCorrida = TransferirYDetectarFinDeCorrida(origen, destino);
        }
        while (!terminoCorrida);
    }

    /// <summary>
    /// Transfiere un registro y revisa si con él terminó la corrida natural: termina cuando el
    /// archivo se acaba o cuando el siguiente valor es menor (se rompe el orden ascendente). O(1).
    /// </summary>
    private bool TransferirYDetectarFinDeCorrida(LectorDeEnteros origen, EscritorDeEnteros destino)
    {
        int valorTransferido = origen.Actual;
        Transferir(origen, destino);
        return !origen.HayDato || EsMenor(origen.Actual, valorTransferido);
    }
}
