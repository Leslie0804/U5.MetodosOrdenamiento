namespace Ordenamiento.Tests.Soporte;

/// <summary>Carpeta temporal propia de cada prueba; se borra al terminar.</summary>
internal sealed class CarpetaTemporal : IDisposable
{
    /// <summary>Crea una carpeta temporal con nombre único. O(1).</summary>
    public CarpetaTemporal()
    {
        Ruta = Path.Combine(Path.GetTempPath(), $"pruebas-ordenamiento-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Ruta);
    }

    /// <summary>Ruta completa de la carpeta.</summary>
    public string Ruta { get; }

    /// <summary>Ruta de un archivo dentro de la carpeta. O(1).</summary>
    /// <param name="nombre">Nombre del archivo.</param>
    /// <returns>Ruta completa.</returns>
    public string Archivo(string nombre) => Path.Combine(Ruta, nombre);

    /// <summary>Borra la carpeta y todo su contenido. O(archivos).</summary>
    public void Dispose()
    {
        if (Directory.Exists(Ruta))
        {
            Directory.Delete(Ruta, recursive: true);
        }
    }
}
