using Ordenamiento.Consola.Interfaz;
using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Externos;

namespace Ordenamiento.Consola.Algoritmos;

/// <summary>
/// Adapta un ordenamiento externo al menú: escribe la lista en un archivo temporal, lo ordena
/// y copia el resultado de vuelta al arreglo. Al mostrar pasos, dibuja F1, F2 y F.
/// </summary>
internal sealed class AlgoritmoExternoDeConsola : IAlgoritmoDeConsola, IObservadorDeArchivos
{
    private readonly IOrdenamientoExterno _algoritmo;
    private readonly TextWriter _salida;
    private readonly VistaDeArreglo _vista;

    /// <summary>Crea el adaptador. O(1).</summary>
    public AlgoritmoExternoDeConsola(IOrdenamientoExterno algoritmo, TextWriter salida, VistaDeArreglo vista)
    {
        _algoritmo = algoritmo;
        _salida = salida;
        _vista = vista;
    }

    /// <inheritdoc />
    public string Nombre => _algoritmo.Nombre;

    /// <inheritdoc />
    public string Tipo => "externo";

    /// <inheritdoc />
    public bool EsEstable => _algoritmo.EsEstable;

    /// <inheritdoc />
    public ConteoDeOperaciones Ordenar(int[] datos) => OrdenarConArchivo(datos, mostrarPasos: false);

    /// <inheritdoc />
    public ConteoDeOperaciones OrdenarMostrandoPasos(int[] datos) => OrdenarConArchivo(datos, mostrarPasos: true);

    /// <summary>Dibuja el contenido de cada archivo de trabajo al terminar una pasada. O(registros de los archivos de trabajo).</summary>
    public void AlTerminarPaso(int numeroDePaso, string descripcion, IReadOnlyList<ArchivoDeTrabajo> archivos)
    {
        _salida.WriteLine($"Pasada {numeroDePaso}: {descripcion}");
        foreach (ArchivoDeTrabajo archivo in archivos)
        {
            _salida.WriteLine($"  Archivo {archivo.Etiqueta}:");
            _vista.Mostrar(ArchivoDeEnteros.Leer(archivo.Ruta));
        }

        _salida.WriteLine();
    }

    /// <summary>Escribe los datos en un archivo temporal, lo ordena con el método externo, copia el resultado de vuelta al arreglo y borra el archivo. O(costo del método externo).</summary>
    /// <param name="datos">Datos que se ordenan; reciben el resultado.</param>
    /// <param name="mostrarPasos">Si se dibuja cada pasada.</param>
    /// <returns>Operaciones contadas.</returns>
    private ConteoDeOperaciones OrdenarConArchivo(int[] datos, bool mostrarPasos)
    {
        string ruta = Path.Combine(Path.GetTempPath(), $"consola-ordenamiento-{Guid.NewGuid():N}.bin");
        try
        {
            ArchivoDeEnteros.Escribir(ruta, datos);
            ConteoDeOperaciones conteo = mostrarPasos ? _algoritmo.Ordenar(ruta, this) : _algoritmo.Ordenar(ruta);
            ArchivoDeEnteros.Leer(ruta).CopyTo(datos, 0);
            return conteo;
        }
        finally
        {
            File.Delete(ruta);
        }
    }
}
