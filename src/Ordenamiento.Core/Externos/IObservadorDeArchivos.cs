namespace Ordenamiento.Core.Externos;

/// <summary>
/// Recibe los archivos de trabajo cada vez que un ordenamiento externo termina una pasada.
/// Permite mostrar el contenido de F, F1 y F2 sin que el algoritmo dependa de la consola.
/// </summary>
public interface IObservadorDeArchivos
{
    /// <summary>Se llama al terminar cada pasada.</summary>
    /// <param name="numeroDePaso">Número de la pasada, empezando en 1.</param>
    /// <param name="descripcion">Qué hizo el algoritmo en esa pasada.</param>
    /// <param name="archivos">Archivos involucrados; existen mientras dura la llamada.</param>
    void AlTerminarPaso(int numeroDePaso, string descripcion, IReadOnlyList<ArchivoDeTrabajo> archivos);
}

/// <summary>Un archivo que participa en una pasada, con una etiqueta legible.</summary>
/// <param name="Etiqueta">Nombre corto, por ejemplo "F", "F1" o "F2".</param>
/// <param name="Ruta">Ruta completa del archivo.</param>
public sealed record ArchivoDeTrabajo(string Etiqueta, string Ruta);
