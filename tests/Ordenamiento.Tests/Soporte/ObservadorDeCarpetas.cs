using Ordenamiento.Core.Externos;

namespace Ordenamiento.Tests.Soporte;

/// <summary>Guarda las carpetas donde estaban los archivos de trabajo durante cada pasada.</summary>
internal sealed class ObservadorDeCarpetas : IObservadorDeArchivos
{
    public HashSet<string> Carpetas { get; } = [];

    /// <summary>Registra la carpeta de cada archivo de trabajo. O(archivos).</summary>
    /// <param name="numeroDePaso">Número del paso.</param>
    /// <param name="descripcion">Descripción (no se usa).</param>
    /// <param name="archivos">Archivos de trabajo del paso.</param>
    public void AlTerminarPaso(int numeroDePaso, string descripcion, IReadOnlyList<ArchivoDeTrabajo> archivos)
    {
        foreach (ArchivoDeTrabajo archivo in archivos)
        {
            if (archivo.Etiqueta != "F")
            {
                Carpetas.Add(Path.GetDirectoryName(archivo.Ruta)!);
            }
        }
    }
}
