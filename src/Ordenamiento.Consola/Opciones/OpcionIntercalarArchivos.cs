using Ordenamiento.Consola.Interfaz;
using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Externos;

namespace Ordenamiento.Consola.Opciones;

/// <summary>
/// Demuestra la operación básica de Intercalación: unir dos archivos ya ordenados en un
/// tercero ordenado. Si alguno no está ordenado, el error se explica al usuario.
/// </summary>
internal sealed class OpcionIntercalarArchivos : IOpcionDeMenu
{
    private const int MaximoPorArchivo = 20;

    private readonly ContextoDeConsola _contexto;

    /// <summary>Crea la opción. O(1).</summary>
    public OpcionIntercalarArchivos(ContextoDeConsola contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public string Titulo => "Intercalar dos archivos ordenados";

    /// <inheritdoc />
    public void Ejecutar()
    {
        _contexto.Salida.WriteLine("La intercalación une dos archivos YA ordenados en uno solo, también ordenado.");
        int[] datosA = _contexto.Entrada.LeerListaDeEnteros($"Archivo A en orden ascendente (hasta {MaximoPorArchivo} números): ", MaximoPorArchivo);
        int[] datosB = _contexto.Entrada.LeerListaDeEnteros($"Archivo B en orden ascendente (hasta {MaximoPorArchivo} números): ", MaximoPorArchivo);

        using var espacio = new EspacioDeTrabajo();
        string rutaA = Path.Combine(espacio.Carpeta, "A.bin");
        string rutaB = Path.Combine(espacio.Carpeta, "B.bin");
        string rutaC = Path.Combine(espacio.Carpeta, "C.bin");
        ArchivoDeEnteros.Escribir(rutaA, datosA);
        ArchivoDeEnteros.Escribir(rutaB, datosB);

        try
        {
            ConteoDeOperaciones conteo = new OrdenamientoPorIntercalacion().IntercalarArchivosOrdenados(rutaA, rutaB, rutaC);
            MostrarArchivo("A", rutaA);
            MostrarArchivo("B", rutaB);
            MostrarArchivo("C = intercalación de A y B", rutaC);
            Mensajes.Exito(_contexto.Salida, $"Intercalación terminada. {SelectorDeAlgoritmo.Describir(conteo)}.");
        }
        catch (InvalidOperationException error)
        {
            Mensajes.Error(_contexto.Salida, error.Message);
        }
    }

    /// <summary>Lee un archivo de enteros y lo dibuja con sus índices. O(n).</summary>
    /// <param name="etiqueta">Nombre que se muestra (A, B o C).</param>
    /// <param name="ruta">Ruta del archivo.</param>
    private void MostrarArchivo(string etiqueta, string ruta)
    {
        _contexto.Salida.WriteLine($"Archivo {etiqueta}:");
        _contexto.Vista.Mostrar(ArchivoDeEnteros.Leer(ruta));
    }
}
