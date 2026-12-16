namespace Ordenamiento.Tests.Soporte;

/// <summary>Carpeta temporal propia de cada prueba; se borra al terminar.</summary>
internal sealed class CarpetaTemporal : IDisposable
{
    public CarpetaTemporal()
    {
        Ruta = Path.Combine(Path.GetTempPath(), $"pruebas-ordenamiento-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Ruta);
    }

    public string Ruta { get; }

    public string Archivo(string nombre) => Path.Combine(Ruta, nombre);

    public void Dispose()
    {
        if (Directory.Exists(Ruta))
        {
            Directory.Delete(Ruta, recursive: true);
        }
    }
}
