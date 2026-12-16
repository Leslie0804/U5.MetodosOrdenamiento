namespace Ordenamiento.Core.Externos;

/// <summary>Un archivo que participa en una pasada, con una etiqueta legible.</summary>
/// <param name="Etiqueta">Nombre corto, por ejemplo "F", "F1" o "F2".</param>
/// <param name="Ruta">Ruta completa del archivo.</param>
public sealed record ArchivoDeTrabajo(string Etiqueta, string Ruta);
