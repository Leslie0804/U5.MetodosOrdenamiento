using Ordenamiento.Core.Externos;
using Ordenamiento.Core.Internos;

namespace Ordenamiento.Tests.Soporte;

/// <summary>Guarda los números de paso que recibe, para revisarlos después.</summary>
internal sealed class ObservadorQueRegistra : IObservadorDePasos<int>
{
    public List<int> NumerosDePaso { get; } = [];

    /// <summary>Registra el número de paso. O(1) amortizado.</summary>
    /// <param name="numeroDePaso">Número del paso.</param>
    /// <param name="descripcion">Descripción (no se usa).</param>
    /// <param name="estado">Estado del arreglo (no se usa).</param>
    public void AlTerminarPaso(int numeroDePaso, string descripcion, ReadOnlySpan<int> estado) =>
        NumerosDePaso.Add(numeroDePaso);
}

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
