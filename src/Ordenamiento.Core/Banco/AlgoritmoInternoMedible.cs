using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Internos;

namespace Ordenamiento.Core.Banco;

/// <summary>Adapta un <see cref="IOrdenamientoInterno{T}"/> de enteros al banco de pruebas.</summary>
public sealed class AlgoritmoInternoMedible : IAlgoritmoMedible
{
    private readonly IOrdenamientoInterno<int> _algoritmo;
    private int[]? _copiaDeTrabajo;

    /// <summary>Crea el adaptador. O(1).</summary>
    /// <param name="algoritmo">Ordenamiento interno que se va a medir.</param>
    public AlgoritmoInternoMedible(IOrdenamientoInterno<int> algoritmo)
    {
        Validar.NoNulo(algoritmo);
        _algoritmo = algoritmo;
    }

    /// <inheritdoc />
    public string Nombre => _algoritmo.Nombre;

    /// <inheritdoc />
    public TipoDeAlgoritmo Tipo => TipoDeAlgoritmo.Interno;

    /// <summary>Copia los datos a un arreglo de trabajo. O(n).</summary>
    /// <param name="datosOriginales">Datos de entrada; no se modifican.</param>
    public void Preparar(int[] datosOriginales)
    {
        Validar.NoNulo(datosOriginales);
        // Se reutiliza el arreglo de trabajo si ya tiene el tamaño correcto, para no generar
        // basura que el recolector tenga que limpiar en medio de las mediciones.
        if (_copiaDeTrabajo is null || _copiaDeTrabajo.Length != datosOriginales.Length)
        {
            _copiaDeTrabajo = new int[datosOriginales.Length];
        }

        Array.Copy(datosOriginales, _copiaDeTrabajo, datosOriginales.Length);
    }

    /// <inheritdoc />
    public ConteoDeOperaciones Ejecutar() => _algoritmo.Ordenar(ObtenerCopiaPreparada());

    /// <inheritdoc />
    public int[] ObtenerResultado() => (int[])ObtenerCopiaPreparada().Clone();

    /// <summary>No hay recursos externos que liberar. O(1).</summary>
    public void Dispose()
    {
    }

    /// <summary>Devuelve la copia de trabajo o informa que falta llamar a Preparar. O(1).</summary>
    /// <returns>La copia de trabajo.</returns>
    /// <exception cref="InvalidOperationException">Si no se llamó a Preparar.</exception>
    private int[] ObtenerCopiaPreparada() =>
        _copiaDeTrabajo ?? throw new InvalidOperationException("Primero se deben preparar los datos con Preparar().");
}
