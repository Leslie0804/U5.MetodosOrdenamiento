using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Internos;

namespace Ordenamiento.Core.Externos;

/// <summary>
/// Ordenamiento por Intercalación. La intercalación, en sentido estricto, une dos archivos ya
/// ordenados en uno solo ordenado (<see cref="IntercalarArchivosOrdenados"/>). Para ordenar un
/// archivo cualquiera se usa en dos fases:
/// <list type="number">
/// <item>Corridas iniciales: se leen bloques de M registros (lo que "cabe" en memoria), se
/// ordenan con un método interno y se escriben de regreso como corridas ordenadas.</item>
/// <item>Intercalación sucesiva: las corridas se intercalan por pares, duplicando su largo,
/// hasta que queda una sola.</item>
/// </list>
/// <para>
/// Tiempo: O(n log n) en todos los casos: O(n log M) para las corridas y ⌈log2(n/M)⌉ pasadas
/// de O(n). Hace muchas menos pasadas sobre el disco que Mezcla Directa.
/// </para>
/// <para>Espacio: O(M) en memoria y O(n) en disco. Estable: sí, si el método de los bloques es estable.</para>
/// </summary>
public sealed class OrdenamientoPorIntercalacion : OrdenamientoPorCorridasFijas
{
    /// <summary>Registros que se ordenan en memoria por bloque si no se indica otro valor.</summary>
    public const int TamanoDeBloquePredeterminado = 4096;

    private const int TamanoDeBloqueMinimo = 1;
    private const string PlantillaDeCorridasIniciales =
        "corridas iniciales: bloques de {0} registros ordenados en memoria y escritos de regreso en F";

    private readonly int _tamanoDeBloque;
    private readonly IOrdenamientoInterno<int> _ordenamientoDeBloques;

    /// <summary>
    /// Crea el método con bloques de <see cref="TamanoDeBloquePredeterminado"/> registros
    /// ordenados con Radix LSD, que es estable y lineal. O(1).
    /// </summary>
    public OrdenamientoPorIntercalacion()
        : this(TamanoDeBloquePredeterminado, new OrdenamientoRadix())
    {
    }

    /// <summary>Crea el método con el tamaño de bloque y el ordenamiento interno indicados. O(1).</summary>
    /// <param name="tamanoDeBloque">Registros que se ordenan en memoria a la vez (M).</param>
    /// <param name="ordenamientoDeBloques">Método interno con el que se ordena cada bloque.</param>
    /// <exception cref="ArgumentOutOfRangeException">Si el tamaño de bloque es menor que 1.</exception>
    /// <exception cref="ArgumentNullException">Si el ordenamiento de bloques es nulo.</exception>
    public OrdenamientoPorIntercalacion(int tamanoDeBloque, IOrdenamientoInterno<int> ordenamientoDeBloques)
    {
        Validar.MayorOIgualA(tamanoDeBloque, TamanoDeBloqueMinimo);
        Validar.NoNulo(ordenamientoDeBloques);
        _tamanoDeBloque = tamanoDeBloque;
        _ordenamientoDeBloques = ordenamientoDeBloques;
    }

    /// <inheritdoc />
    public override string Nombre => "Intercalación";

    /// <inheritdoc />
    public override bool EsEstable => _ordenamientoDeBloques.EsEstable;

    /// <summary>
    /// Intercala dos archivos que ya están ordenados y escribe el resultado ordenado en un
    /// tercero. Es la operación básica del método. O(n + m) comparaciones y escrituras.
    /// </summary>
    /// <param name="rutaA">Primer archivo ordenado.</param>
    /// <param name="rutaB">Segundo archivo ordenado.</param>
    /// <param name="rutaDestino">Archivo de salida; debe ser distinto de los dos de entrada.</param>
    /// <returns>Comparaciones y escrituras realizadas.</returns>
    /// <exception cref="FileNotFoundException">Si alguno de los archivos de entrada no existe.</exception>
    /// <exception cref="ArgumentException">Si el destino coincide con una de las entradas.</exception>
    /// <exception cref="InvalidOperationException">Si alguno de los archivos de entrada no está ordenado.</exception>
    public ConteoDeOperaciones IntercalarArchivosOrdenados(string rutaA, string rutaB, string rutaDestino)
    {
        ArchivoDeEnteros.ContarRegistros(rutaA);
        ArchivoDeEnteros.ContarRegistros(rutaB);
        ValidarDestinoDistinto(rutaDestino, rutaA, rutaB);
        ReiniciarConteo();

        using (var a = new LectorDeEnteros(rutaA))
        using (var b = new LectorDeEnteros(rutaB))
        using (var destino = new EscritorDeEnteros(rutaDestino))
        {
            while (a.HayDato && b.HayDato)
            {
                // En empate se toma de A para que los registros de A queden antes (estabilidad).
                if (EsMenorOIgual(a.Actual, b.Actual))
                {
                    TransferirVerificandoOrden(a, destino, rutaA);
                }
                else
                {
                    TransferirVerificandoOrden(b, destino, rutaB);
                }
            }

            CopiarRestoVerificandoOrden(a, destino, rutaA);
            CopiarRestoVerificandoOrden(b, destino, rutaB);
        }

        return ObtenerConteo();
    }

    /// <summary>Crea las corridas iniciales en memoria y luego las intercala. O(n log n).</summary>
    /// <param name="rutaArchivo">Archivo con dos o más registros.</param>
    /// <param name="espacio">Carpeta con F1, F2 y el temporal.</param>
    protected override void OrdenarArchivo(string rutaArchivo, EspacioDeTrabajo espacio)
    {
        CrearCorridasIniciales(rutaArchivo, espacio.Temporal);
        TerminarPaso(PlantillaDeCorridasIniciales, [new ArchivoDeTrabajo("F", rutaArchivo)], _tamanoDeBloque);
        MezclarDesdeLongitud(rutaArchivo, espacio, _tamanoDeBloque);
    }

    /// <summary>
    /// Lee F por bloques de M registros, ordena cada bloque en memoria y lo escribe en un
    /// temporal; al final el temporal reemplaza a F. O(n log M) con un método O(n log n),
    /// O(n) con Radix.
    /// </summary>
    private void CrearCorridasIniciales(string rutaArchivo, string rutaTemporal)
    {
        int[] bloque = new int[_tamanoDeBloque];
        using (var lector = new LectorDeEnteros(rutaArchivo))
        using (var escritor = new EscritorDeEnteros(rutaTemporal))
        {
            while (lector.HayDato)
            {
                int leidos = LlenarBloque(lector, bloque);
                // El último bloque puede venir incompleto; se ordena solo la parte con datos.
                int[] corrida = leidos == bloque.Length ? bloque : bloque[..leidos];
                AgregarConteo(_ordenamientoDeBloques.Ordenar(corrida));
                EscribirCorrida(escritor, corrida);
            }
        }

        // Se escribió aparte y luego se reemplaza, porque no se puede leer y sobrescribir F a la vez.
        File.Move(rutaTemporal, rutaArchivo, overwrite: true);
    }

    /// <summary>Lee hasta M registros del archivo al bloque en memoria. O(M).</summary>
    /// <param name="lector">Lector del archivo.</param>
    /// <param name="bloque">Bloque destino.</param>
    /// <returns>Registros leídos (menos de M solo al final del archivo).</returns>
    private static int LlenarBloque(LectorDeEnteros lector, int[] bloque)
    {
        int leidos = 0;
        while (leidos < bloque.Length && lector.HayDato)
        {
            bloque[leidos] = lector.Actual;
            lector.Avanzar();
            leidos++;
        }

        return leidos;
    }

    /// <summary>Escribe una corrida ya ordenada y cuenta las escrituras. O(longitud de la corrida).</summary>
    /// <param name="escritor">Archivo destino.</param>
    /// <param name="corrida">Registros ordenados.</param>
    private void EscribirCorrida(EscritorDeEnteros escritor, int[] corrida)
    {
        foreach (int valor in corrida)
        {
            escritor.Escribir(valor);
        }

        RegistrarMovimientos(corrida.Length);
    }

    /// <summary>Transfiere un registro y comprueba que el siguiente no sea menor, porque intercalar exige entradas ordenadas. O(1).</summary>
    /// <param name="origen">Archivo de entrada.</param>
    /// <param name="destino">Archivo destino.</param>
    /// <param name="rutaOrigen">Ruta, para el mensaje de error.</param>
    /// <exception cref="InvalidOperationException">Si la entrada no está ordenada.</exception>
    private void TransferirVerificandoOrden(LectorDeEnteros origen, EscritorDeEnteros destino, string rutaOrigen)
    {
        int valorTransferido = origen.Actual;
        Transferir(origen, destino);

        // Esta comparación es una validación de la entrada, no parte del algoritmo; por eso no se cuenta.
        if (origen.HayDato && origen.Actual < valorTransferido)
        {
            throw new InvalidOperationException(
                $"El archivo '{Path.GetFileName(rutaOrigen)}' no está ordenado: después de {valorTransferido} aparece {origen.Actual}.");
        }
    }

    /// <summary>Copia lo que queda de un archivo sin dejar de verificar su orden. O(registros restantes).</summary>
    /// <param name="origen">Archivo de entrada.</param>
    /// <param name="destino">Archivo destino.</param>
    /// <param name="rutaOrigen">Ruta, para el mensaje de error.</param>
    private void CopiarRestoVerificandoOrden(LectorDeEnteros origen, EscritorDeEnteros destino, string rutaOrigen)
    {
        while (origen.HayDato)
        {
            TransferirVerificandoOrden(origen, destino, rutaOrigen);
        }
    }

    /// <summary>Impide que el destino sea una de las entradas, porque se sobrescribiría mientras se lee. O(longitud de las rutas).</summary>
    /// <param name="rutaDestino">Archivo destino.</param>
    /// <param name="rutaA">Primer archivo de entrada.</param>
    /// <param name="rutaB">Segundo archivo de entrada.</param>
    /// <exception cref="ArgumentException">Si el destino coincide con una entrada.</exception>
    private static void ValidarDestinoDistinto(string rutaDestino, string rutaA, string rutaB)
    {
        Validar.RutaConTexto(rutaDestino);
        string destinoCompleto = Path.GetFullPath(rutaDestino);
        if (destinoCompleto == Path.GetFullPath(rutaA) || destinoCompleto == Path.GetFullPath(rutaB))
        {
            throw new ArgumentException("El archivo de destino debe ser distinto de los archivos que se intercalan.", nameof(rutaDestino));
        }
    }
}
