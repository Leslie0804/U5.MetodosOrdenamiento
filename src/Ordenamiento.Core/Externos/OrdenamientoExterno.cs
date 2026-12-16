using System.Globalization;
using Ordenamiento.Core.Comun;

namespace Ordenamiento.Core.Externos;

/// <summary>
/// Base de los ordenamientos externos (patrón Método Plantilla). Valida el archivo, prepara
/// una carpeta temporal para F1 y F2, la borra al final y ofrece las operaciones elementales
/// ya contadas: comparar dos registros y transferir un registro de un archivo a otro.
/// </summary>
public abstract class OrdenamientoExterno : IOrdenamientoExterno
{
    private const long RegistrosQueYaEstanOrdenados = 1;

    private readonly ContadorDeOperaciones _contador = new();
    private IObservadorDeArchivos? _observador;

    /// <inheritdoc />
    public abstract string Nombre { get; }

    /// <inheritdoc />
    public abstract bool EsEstable { get; }

    /// <inheritdoc />
    public ConteoDeOperaciones Ordenar(string rutaArchivo) => OrdenarConObservador(rutaArchivo, observador: null);

    /// <inheritdoc />
    public ConteoDeOperaciones Ordenar(string rutaArchivo, IObservadorDeArchivos observador)
    {
        Validar.NoNulo(observador);
        return OrdenarConObservador(rutaArchivo, observador);
    }

    /// <summary>
    /// Ordena un archivo que ya se validó y que tiene al menos dos registros. O(costo del algoritmo concreto).
    /// </summary>
    /// <param name="rutaArchivo">Archivo que se ordena en su lugar.</param>
    /// <param name="espacio">Carpeta temporal con las rutas de F1, F2 y un temporal.</param>
    protected abstract void OrdenarArchivo(string rutaArchivo, EspacioDeTrabajo espacio);

    /// <summary>Compara dos registros y cuenta la comparación. O(1).</summary>
    /// <returns><c>true</c> si <paramref name="izquierdo"/> es menor o igual.</returns>
    protected bool EsMenorOIgual(int izquierdo, int derecho)
    {
        _contador.RegistrarComparacion();
        return izquierdo <= derecho;
    }

    /// <summary>Compara dos registros y cuenta la comparación. O(1).</summary>
    /// <returns><c>true</c> si <paramref name="izquierdo"/> es estrictamente menor.</returns>
    protected bool EsMenor(int izquierdo, int derecho)
    {
        _contador.RegistrarComparacion();
        return izquierdo < derecho;
    }

    /// <summary>
    /// Copia el registro actual del origen al destino y avanza el origen. Cuenta una escritura. O(1).
    /// </summary>
    internal void Transferir(LectorDeEnteros origen, EscritorDeEnteros destino)
    {
        destino.Escribir(origen.Actual);
        origen.Avanzar();
        _contador.RegistrarMovimiento();
    }

    /// <summary>
    /// Copia hasta <paramref name="maximo"/> registros seguidos del origen al destino. O(maximo).
    /// </summary>
    /// <returns>Cuántos registros se copiaron (menos que el máximo si el origen se acabó).</returns>
    internal long TransferirHasta(LectorDeEnteros origen, EscritorDeEnteros destino, long maximo)
    {
        long copiados = 0;
        while (copiados < maximo && origen.HayDato)
        {
            Transferir(origen, destino);
            copiados++;
        }

        return copiados;
    }

    /// <summary>Cuenta escrituras hechas en bloque. O(1).</summary>
    /// <param name="cantidad">Número de registros escritos.</param>
    protected void RegistrarMovimientos(long cantidad) => _contador.RegistrarMovimientos(cantidad);

    /// <summary>Suma el conteo de un algoritmo interno al que se le delegó trabajo. O(1).</summary>
    /// <param name="conteo">Conteo del algoritmo interno.</param>
    protected void AgregarConteo(ConteoDeOperaciones conteo) => _contador.Agregar(conteo);

    /// <summary>Reinicia los contadores; lo usan las operaciones públicas que no pasan por <see cref="Ordenar(string)"/>. O(1).</summary>
    protected void ReiniciarConteo() => _contador.Reiniciar();

    /// <summary>Devuelve el conteo acumulado hasta el momento. O(1).</summary>
    /// <returns>Comparaciones, escrituras y pasadas.</returns>
    protected ConteoDeOperaciones ObtenerConteo() => _contador.ObtenerConteo();

    /// <summary>
    /// Marca el fin de una pasada y, solo si hay observador, arma la descripción y la envía.
    /// O(1) sin observador.
    /// </summary>
    /// <param name="plantilla">Formato compuesto con los valores ({0}, {1}...).</param>
    /// <param name="archivos">Archivos que conviene mostrar.</param>
    /// <param name="valores">Valores que se insertan en la plantilla.</param>
    protected void TerminarPaso(string plantilla, IReadOnlyList<ArchivoDeTrabajo> archivos, params ReadOnlySpan<long> valores)
    {
        int numeroDePaso = _contador.RegistrarPasada();
        if (_observador is null)
        {
            return;
        }

        object[] argumentos = new object[valores.Length];
        for (int indice = 0; indice < valores.Length; indice++)
        {
            argumentos[indice] = valores[indice];
        }

        _observador.AlTerminarPaso(numeroDePaso, string.Format(CultureInfo.CurrentCulture, plantilla, argumentos), archivos);
    }

    /// <summary>Arma la lista estándar F, F1, F2 para el observador. O(1).</summary>
    protected static IReadOnlyList<ArchivoDeTrabajo> ArchivosPrincipales(string rutaArchivo, EspacioDeTrabajo espacio) =>
    [
        new ArchivoDeTrabajo("F1", espacio.Auxiliar1),
        new ArchivoDeTrabajo("F2", espacio.Auxiliar2),
        new ArchivoDeTrabajo("F", rutaArchivo),
    ];

    /// <summary>Método plantilla: reinicia contadores, ignora archivos de 0 o 1 registro, crea el espacio de trabajo, llama al algoritmo concreto y siempre limpia los temporales. O(costo del algoritmo concreto).</summary>
    /// <param name="rutaArchivo">Archivo que se ordena en su lugar.</param>
    /// <param name="observador">Recibe cada pasada, o <c>null</c>.</param>
    /// <returns>Operaciones contadas.</returns>
    private ConteoDeOperaciones OrdenarConObservador(string rutaArchivo, IObservadorDeArchivos? observador)
    {
        long registros = ArchivoDeEnteros.ContarRegistros(rutaArchivo);
        _contador.Reiniciar();
        _observador = observador;
        try
        {
            if (registros > RegistrosQueYaEstanOrdenados)
            {
                using var espacio = new EspacioDeTrabajo();
                OrdenarArchivo(rutaArchivo, espacio);
            }

            return _contador.ObtenerConteo();
        }
        finally
        {
            _observador = null;
        }
    }
}
