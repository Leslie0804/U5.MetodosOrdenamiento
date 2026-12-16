using System.Globalization;
using Ordenamiento.Core.Comun;

namespace Ordenamiento.Core.Internos;

/// <summary>
/// Base de todos los ordenamientos internos. Aplica el patrón Método Plantilla: valida la
/// entrada, reinicia los contadores y delega el trabajo real en <see cref="OrdenarArreglo"/>.
/// También ofrece las operaciones elementales (comparar, intercambiar, asignar) ya contadas,
/// para que todos los algoritmos se midan con la misma regla.
/// </summary>
/// <typeparam name="T">Tipo de los elementos; debe poder compararse consigo mismo.</typeparam>
public abstract class OrdenamientoInterno<T> : IOrdenamientoInterno<T> where T : IComparable<T>
{
    private const int TamanoQueYaEstaOrdenado = 1;

    private readonly ContadorDeOperaciones _contador = new();
    private IObservadorDePasos<T>? _observador;

    /// <inheritdoc />
    public abstract string Nombre { get; }

    /// <inheritdoc />
    public abstract bool EsEstable { get; }

    /// <inheritdoc />
    public ConteoDeOperaciones Ordenar(T[] datos)
    {
        Validar.NoNulo(datos);
        return OrdenarConObservador(datos, observador: null);
    }

    /// <inheritdoc />
    public ConteoDeOperaciones Ordenar(T[] datos, IObservadorDePasos<T> observador)
    {
        Validar.NoNulo(datos);
        Validar.NoNulo(observador);
        return OrdenarConObservador(datos, observador);
    }

    /// <summary>
    /// Ordena un arreglo que ya se validó y que tiene al menos dos elementos.
    /// Cada algoritmo concreto implementa aquí su estrategia. O(costo del algoritmo concreto).
    /// </summary>
    /// <param name="datos">Arreglo con dos o más elementos.</param>
    protected abstract void OrdenarArreglo(T[] datos);

    /// <summary>Compara dos elementos y cuenta la comparación. O(1).</summary>
    /// <returns><c>true</c> si <paramref name="izquierdo"/> es estrictamente mayor.</returns>
    protected bool EsMayor(T izquierdo, T derecho)
    {
        _contador.RegistrarComparacion();
        return izquierdo.CompareTo(derecho) > 0;
    }

    /// <summary>Compara dos elementos y cuenta la comparación. O(1).</summary>
    /// <returns><c>true</c> si <paramref name="izquierdo"/> es estrictamente menor.</returns>
    protected bool EsMenor(T izquierdo, T derecho)
    {
        _contador.RegistrarComparacion();
        return izquierdo.CompareTo(derecho) < 0;
    }

    /// <summary>Intercambia dos posiciones del arreglo; cuenta dos escrituras. O(1).</summary>
    protected void Intercambiar(T[] datos, int primero, int segundo)
    {
        (datos[primero], datos[segundo]) = (datos[segundo], datos[primero]);
        _contador.RegistrarMovimientos(2);
    }

    /// <summary>Escribe un valor en una posición del arreglo y cuenta la escritura. O(1).</summary>
    protected void Asignar(T[] datos, int indice, T valor)
    {
        datos[indice] = valor;
        _contador.RegistrarMovimiento();
    }

    /// <summary>Cuenta escrituras hechas en bloque (por ejemplo, con <see cref="Array.Copy(Array, Array, int)"/>). O(1).</summary>
    /// <param name="cantidad">Número de elementos escritos.</param>
    protected void RegistrarMovimientos(long cantidad) => _contador.RegistrarMovimientos(cantidad);

    /// <summary>
    /// Marca el fin de un paso y, solo si hay observador, arma la descripción y la envía.
    /// El texto se construye únicamente cuando alguien lo va a leer, para que la traza
    /// no agregue tiempo a las mediciones del banco de pruebas. O(1) sin observador.
    /// </summary>
    /// <param name="datos">Estado actual del arreglo.</param>
    /// <param name="plantilla">Formato compuesto con hasta tres valores ({0}, {1}, {2}).</param>
    /// <param name="valores">Valores que se insertan en la plantilla.</param>
    protected void TerminarPaso(T[] datos, string plantilla, params ReadOnlySpan<long> valores)
    {
        int numeroDePaso = _contador.RegistrarPasada();
        if (_observador is null)
        {
            return;
        }

        string descripcion = FormatearDescripcion(plantilla, valores);
        _observador.AlTerminarPaso(numeroDePaso, descripcion, datos);
    }

    /// <summary>Método plantilla: reinicia contadores, ignora arreglos de 0 o 1 elemento y llama al algoritmo concreto. O(costo del algoritmo concreto).</summary>
    /// <param name="datos">Arreglo que se ordena en su lugar.</param>
    /// <param name="observador">Recibe cada paso, o <c>null</c>.</param>
    /// <returns>Operaciones contadas.</returns>
    private ConteoDeOperaciones OrdenarConObservador(T[] datos, IObservadorDePasos<T>? observador)
    {
        _contador.Reiniciar();
        _observador = observador;
        try
        {
            if (datos.Length > TamanoQueYaEstaOrdenado)
            {
                OrdenarArreglo(datos);
            }

            return _contador.ObtenerConteo();
        }
        finally
        {
            // Se suelta la referencia para no mantener vivo al observador entre ordenamientos.
            _observador = null;
        }
    }

    /// <summary>Rellena la plantilla de un paso con sus valores; solo se llama si hay observador. O(v), con v valores.</summary>
    /// <param name="plantilla">Texto con marcadores {0}, {1}…</param>
    /// <param name="valores">Valores del paso.</param>
    /// <returns>Descripción del paso.</returns>
    private static string FormatearDescripcion(string plantilla, ReadOnlySpan<long> valores)
    {
        object[] argumentos = new object[valores.Length];
        for (int indice = 0; indice < valores.Length; indice++)
        {
            argumentos[indice] = valores[indice];
        }

        return string.Format(CultureInfo.CurrentCulture, plantilla, argumentos);
    }
}
