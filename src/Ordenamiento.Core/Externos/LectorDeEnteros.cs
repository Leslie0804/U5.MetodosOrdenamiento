namespace Ordenamiento.Core.Externos;

/// <summary>
/// Lee un archivo binario de enteros de forma secuencial, un registro a la vez, con un
/// registro de anticipación: <see cref="Actual"/> es el siguiente valor por consumir.
/// Ver el valor antes de tomarlo es lo que necesitan las fusiones para decidir de qué
/// archivo copiar. Usa un búfer para no ir al disco en cada lectura.
/// </summary>
internal sealed class LectorDeEnteros : IDisposable
{
    private const int TamanoDeBufer = 1 << 16;

    private readonly BinaryReader _lector;
    private long _registrosPorLeer;
    private int _actual;

    /// <summary>Abre el archivo y deja listo el primer registro. O(1).</summary>
    /// <param name="ruta">Archivo binario de enteros de 4 bytes.</param>
    public LectorDeEnteros(string ruta)
    {
        var flujo = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.Read, TamanoDeBufer, FileOptions.SequentialScan);
        _lector = new BinaryReader(flujo);
        // Se calcula una sola vez cuántos registros hay; preguntar la longitud del archivo en
        // cada lectura sería una llamada al sistema operativo por registro.
        _registrosPorLeer = flujo.Length / ArchivoDeEnteros.BytesPorRegistro;
        Avanzar();
    }

    /// <summary>Indica si todavía hay un registro disponible en <see cref="Actual"/>.</summary>
    public bool HayDato { get; private set; }

    /// <summary>El registro que sigue sin consumirse.</summary>
    /// <exception cref="InvalidOperationException">Si ya no hay datos.</exception>
    public int Actual => HayDato
        ? _actual
        : throw new InvalidOperationException("No hay más registros por leer en el archivo.");

    /// <summary>Consume el registro actual y carga el siguiente, si existe. O(1) amortizado.</summary>
    public void Avanzar()
    {
        HayDato = _registrosPorLeer > 0;
        if (HayDato)
        {
            _actual = _lector.ReadInt32();
            _registrosPorLeer--;
        }
    }

    /// <summary>Cierra el archivo. O(1).</summary>
    public void Dispose() => _lector.Dispose();
}
