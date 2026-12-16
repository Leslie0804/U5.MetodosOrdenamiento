using Ordenamiento.Core.Externos;
using Ordenamiento.Core.Internos;

namespace Ordenamiento.Tests.Soporte;

/// <summary>Guarda los números de paso que recibe, para revisarlos después.</summary>
internal sealed class ObservadorQueRegistra : IObservadorDePasos<int>
{
    public List<int> NumerosDePaso { get; } = [];

    public void AlTerminarPaso(int numeroDePaso, string descripcion, ReadOnlySpan<int> estado) =>
        NumerosDePaso.Add(numeroDePaso);
}

/// <summary>Guarda las carpetas donde estaban los archivos de trabajo durante cada pasada.</summary>
internal sealed class ObservadorDeCarpetas : IObservadorDeArchivos
{
    public HashSet<string> Carpetas { get; } = [];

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
