namespace Ordenamiento.Core.Externos;

/// <summary>
/// Carpeta temporal y privada con los archivos auxiliares F1 y F2 de un ordenamiento externo.
/// Se borra completa al desecharse, incluso si el ordenamiento falló, para no dejar basura
/// en el disco.
/// </summary>
public sealed class EspacioDeTrabajo : IDisposable
{
    private const string PrefijoDeCarpeta = "ordenamiento-externo-";

    /// <summary>Crea una carpeta temporal con nombre único. O(1).</summary>
    public EspacioDeTrabajo()
    {
        Carpeta = Path.Combine(Path.GetTempPath(), PrefijoDeCarpeta + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Carpeta);
    }

    /// <summary>Ruta de la carpeta temporal.</summary>
    public string Carpeta { get; }

    /// <summary>Primer archivo auxiliar (F1).</summary>
    public string Auxiliar1 => Path.Combine(Carpeta, "F1.bin");

    /// <summary>Segundo archivo auxiliar (F2).</summary>
    public string Auxiliar2 => Path.Combine(Carpeta, "F2.bin");

    /// <summary>Archivo de paso para construir un resultado antes de reemplazar el original.</summary>
    public string Temporal => Path.Combine(Carpeta, "temporal.bin");

    /// <summary>Borra la carpeta y todo su contenido. O(archivos temporales).</summary>
    public void Dispose()
    {
        if (Directory.Exists(Carpeta))
        {
            Directory.Delete(Carpeta, recursive: true);
        }
    }
}
