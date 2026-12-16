using Ordenamiento.Consola.Interfaz;
using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Internos;

namespace Ordenamiento.Consola.Algoritmos;

/// <summary>Adapta un ordenamiento interno al menú y dibuja sus pasos.</summary>
internal sealed class AlgoritmoInternoDeConsola : IAlgoritmoDeConsola, IObservadorDePasos<int>
{
    private readonly IOrdenamientoInterno<int> _algoritmo;
    private readonly TextWriter _salida;
    private readonly VistaDeArreglo _vista;

    /// <summary>Crea el adaptador. O(1).</summary>
    public AlgoritmoInternoDeConsola(IOrdenamientoInterno<int> algoritmo, TextWriter salida, VistaDeArreglo vista)
    {
        _algoritmo = algoritmo;
        _salida = salida;
        _vista = vista;
    }

    /// <inheritdoc />
    public string Nombre => _algoritmo.Nombre;

    /// <inheritdoc />
    public string Tipo => "interno";

    /// <inheritdoc />
    public bool EsEstable => _algoritmo.EsEstable;

    /// <inheritdoc />
    public ConteoDeOperaciones Ordenar(int[] datos) => _algoritmo.Ordenar(datos);

    /// <inheritdoc />
    public ConteoDeOperaciones OrdenarMostrandoPasos(int[] datos) => _algoritmo.Ordenar(datos, this);

    /// <summary>Dibuja el arreglo después de cada paso del algoritmo. O(n).</summary>
    public void AlTerminarPaso(int numeroDePaso, string descripcion, ReadOnlySpan<int> estado)
    {
        _salida.WriteLine($"Paso {numeroDePaso}: {descripcion}");
        _vista.Mostrar(estado);
        _salida.WriteLine();
    }
}
