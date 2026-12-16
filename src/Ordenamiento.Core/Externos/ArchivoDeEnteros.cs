using Ordenamiento.Core.Comun;

namespace Ordenamiento.Core.Externos;

/// <summary>
/// Operaciones de conveniencia sobre archivos binarios de enteros: cada registro es un
/// <see cref="int"/> de 4 bytes, uno tras otro, sin separadores. Es el formato que usan los
/// ordenamientos externos.
/// </summary>
public static class ArchivoDeEnteros
{
    /// <summary>Tamaño en bytes de cada registro.</summary>
    public const int BytesPorRegistro = sizeof(int);

    /// <summary>Crea o reemplaza un archivo con los valores indicados, en ese orden. O(n).</summary>
    /// <param name="ruta">Archivo de destino.</param>
    /// <param name="datos">Valores que se escriben.</param>
    /// <exception cref="ArgumentException">Si la ruta está vacía.</exception>
    public static void Escribir(string ruta, ReadOnlySpan<int> datos)
    {
        Validar.RutaConTexto(ruta);
        using var escritor = new EscritorDeEnteros(ruta);
        foreach (int valor in datos)
        {
            escritor.Escribir(valor);
        }
    }

    /// <summary>Lee todos los registros del archivo a un arreglo en memoria. O(n).</summary>
    /// <param name="ruta">Archivo de origen.</param>
    /// <returns>Los valores en el orden en que están guardados.</returns>
    /// <exception cref="FileNotFoundException">Si el archivo no existe.</exception>
    /// <exception cref="InvalidOperationException">Si el archivo no tiene registros completos o es demasiado grande para la memoria.</exception>
    public static int[] Leer(string ruta)
    {
        long cantidad = ContarRegistros(ruta);
        if (cantidad > Array.MaxLength)
        {
            throw new InvalidOperationException($"El archivo '{ruta}' tiene demasiados registros para cargarlo completo en memoria.");
        }

        int[] datos = new int[cantidad];
        using var lector = new LectorDeEnteros(ruta);
        for (int indice = 0; lector.HayDato; indice++)
        {
            datos[indice] = lector.Actual;
            lector.Avanzar();
        }

        return datos;
    }

    /// <summary>Cuenta los registros a partir del tamaño del archivo, sin leerlo. O(1).</summary>
    /// <param name="ruta">Archivo que se revisa.</param>
    /// <returns>Número de enteros guardados.</returns>
    /// <exception cref="FileNotFoundException">Si el archivo no existe.</exception>
    /// <exception cref="InvalidOperationException">Si el tamaño no es múltiplo de 4 bytes.</exception>
    public static long ContarRegistros(string ruta)
    {
        ValidarQueExista(ruta);
        long bytes = new FileInfo(ruta).Length;
        if (bytes % BytesPorRegistro != 0)
        {
            throw new InvalidOperationException(
                $"El archivo '{ruta}' no es un archivo de enteros válido: su tamaño ({bytes} bytes) no es múltiplo de {BytesPorRegistro}.");
        }

        return bytes / BytesPorRegistro;
    }

    /// <summary>Verifica que la ruta tenga texto y que el archivo exista. O(1).</summary>
    /// <param name="ruta">Archivo que se revisa.</param>
    /// <exception cref="ArgumentException">Si la ruta está vacía.</exception>
    /// <exception cref="FileNotFoundException">Si el archivo no existe.</exception>
    public static void ValidarQueExista(string ruta)
    {
        Validar.RutaConTexto(ruta);
        if (!File.Exists(ruta))
        {
            throw new FileNotFoundException($"No se encontró el archivo '{ruta}'.", ruta);
        }
    }
}
