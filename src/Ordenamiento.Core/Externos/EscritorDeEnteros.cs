namespace Ordenamiento.Core.Externos;

/// <summary>
/// Escribe enteros de 4 bytes al final de un archivo binario, usando un búfer.
/// Si el archivo existe, lo reemplaza.
/// </summary>
internal sealed class EscritorDeEnteros : IDisposable
{
    private const int TamanoDeBufer = 1 << 16;

    private readonly BinaryWriter _escritor;

    /// <summary>Crea (o vacía) el archivo indicado. O(1).</summary>
    /// <param name="ruta">Archivo de destino.</param>
    public EscritorDeEnteros(string ruta)
    {
        var flujo = new FileStream(ruta, FileMode.Create, FileAccess.Write, FileShare.None, TamanoDeBufer, FileOptions.SequentialScan);
        _escritor = new BinaryWriter(flujo);
    }

    /// <summary>Agrega un registro al final del archivo. O(1) amortizado.</summary>
    /// <param name="valor">Entero que se escribe.</param>
    public void Escribir(int valor) => _escritor.Write(valor);

    /// <summary>Vacía el búfer y cierra el archivo. O(tamaño del búfer), porque escribe lo pendiente.</summary>
    public void Dispose() => _escritor.Dispose();
}
