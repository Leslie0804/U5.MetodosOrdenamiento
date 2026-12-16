using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Externos;

namespace Ordenamiento.Core.Banco;

/// <summary>
/// Adapta un <see cref="IOrdenamientoExterno"/> al banco de pruebas: antes de cada ejecución
/// escribe los datos en un archivo temporal, y el algoritmo ordena ese archivo.
/// </summary>
public sealed class AlgoritmoExternoMedible : IAlgoritmoMedible
{
    private readonly IOrdenamientoExterno _algoritmo;
    private readonly string _rutaDelArchivo;
    private bool _estaPreparado;

    /// <summary>Crea el adaptador con un archivo temporal propio. O(1).</summary>
    /// <param name="algoritmo">Ordenamiento externo que se va a medir.</param>
    public AlgoritmoExternoMedible(IOrdenamientoExterno algoritmo)
    {
        Validar.NoNulo(algoritmo);
        _algoritmo = algoritmo;
        _rutaDelArchivo = Path.Combine(Path.GetTempPath(), $"banco-ordenamiento-{Guid.NewGuid():N}.bin");
    }

    /// <inheritdoc />
    public string Nombre => _algoritmo.Nombre;

    /// <inheritdoc />
    public TipoDeAlgoritmo Tipo => TipoDeAlgoritmo.Externo;

    /// <summary>Escribe los datos en el archivo temporal. O(n).</summary>
    /// <param name="datosOriginales">Datos de entrada; no se modifican.</param>
    public void Preparar(int[] datosOriginales)
    {
        Validar.NoNulo(datosOriginales);
        ArchivoDeEnteros.Escribir(_rutaDelArchivo, datosOriginales);
        _estaPreparado = true;
    }

    /// <inheritdoc />
    public ConteoDeOperaciones Ejecutar()
    {
        ValidarQueEstePreparado();
        return _algoritmo.Ordenar(_rutaDelArchivo);
    }

    /// <inheritdoc />
    public int[] ObtenerResultado()
    {
        ValidarQueEstePreparado();
        return ArchivoDeEnteros.Leer(_rutaDelArchivo);
    }

    /// <summary>Borra el archivo temporal. O(1): borra el archivo temporal.</summary>
    public void Dispose()
    {
        if (File.Exists(_rutaDelArchivo))
        {
            File.Delete(_rutaDelArchivo);
        }
    }

    /// <summary>Impide ejecutar sin haber preparado los datos. O(1).</summary>
    /// <exception cref="InvalidOperationException">Si no se llamó a Preparar.</exception>
    private void ValidarQueEstePreparado()
    {
        if (!_estaPreparado)
        {
            throw new InvalidOperationException("Primero se deben preparar los datos con Preparar().");
        }
    }
}
