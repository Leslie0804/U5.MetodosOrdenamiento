using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Datos;

namespace Ordenamiento.Core.Banco;

/// <summary>
/// Mide cada algoritmo con cada combinación de tamaño y condición de datos, y verifica que la
/// salida sea correcta comparándola con una ordenación de referencia.
/// Todos los algoritmos de una combinación reciben exactamente los mismos datos.
/// </summary>
public sealed class BancoDePruebas
{
    private const int TamanoDeCalentamiento = 2_000;

    private readonly ConfiguracionDelBanco _configuracion;
    private readonly IReadOnlyList<IAlgoritmoMedible> _algoritmos;
    private readonly MedidorDeTiempo _medidor;
    private readonly GeneradorDeDatos _generador;

    /// <summary>Crea el banco. O(1).</summary>
    /// <param name="configuracion">Tamaños y condiciones que se recorren.</param>
    /// <param name="algoritmos">Algoritmos que se miden; el banco no los desecha.</param>
    /// <param name="medidor">Reglas para cronometrar.</param>
    public BancoDePruebas(ConfiguracionDelBanco configuracion, IReadOnlyList<IAlgoritmoMedible> algoritmos, MedidorDeTiempo medidor)
    {
        Validar.NoNulo(configuracion);
        Validar.NoNulo(algoritmos);
        Validar.NoNulo(medidor);
        _configuracion = configuracion;
        _algoritmos = algoritmos;
        _medidor = medidor;
        _generador = new GeneradorDeDatos(configuracion.Semilla);
    }

    /// <summary>
    /// Ejecuta todas las combinaciones. Tiempo total: la suma de los tiempos de cada
    /// algoritmo; con 100 000 datos domina Burbuja, que es O(n²).
    /// </summary>
    /// <param name="avance">Recibe cada resultado en cuanto está listo; puede ser nulo.</param>
    /// <returns>Un resultado por algoritmo, tamaño y condición.</returns>
    public IReadOnlyList<ResultadoDeMedicion> Ejecutar(IProgress<ResultadoDeMedicion>? avance = null)
    {
        Calentar();
        var resultados = new List<ResultadoDeMedicion>();
        foreach (int tamano in _configuracion.Tamanos)
        {
            foreach (CondicionDeDatos condicion in _configuracion.Condiciones)
            {
                MedirCombinacion(tamano, condicion, resultados, avance);
            }
        }

        return resultados;
    }

    /// <summary>Genera los datos de un tamaño y una condición, mide cada algoritmo con ellos y verifica su salida contra la referencia. O(suma del costo de los algoritmos).</summary>
    /// <param name="tamano">Número de datos.</param>
    /// <param name="condicion">Orden inicial de los datos.</param>
    /// <param name="resultados">Lista donde se agregan los resultados.</param>
    /// <param name="avance">Receptor del avance, o <c>null</c>.</param>
    private void MedirCombinacion(int tamano, CondicionDeDatos condicion, List<ResultadoDeMedicion> resultados, IProgress<ResultadoDeMedicion>? avance)
    {
        int[] datos = _generador.Generar(tamano, condicion);
        int[] esperado = OrdenarComoReferencia(datos);

        foreach (IAlgoritmoMedible algoritmo in _algoritmos)
        {
            Medicion medicion = _medidor.Medir(algoritmo, datos);
            bool esCorrecto = algoritmo.ObtenerResultado().AsSpan().SequenceEqual(esperado);
            var resultado = new ResultadoDeMedicion(algoritmo.Nombre, algoritmo.Tipo, tamano, condicion, medicion, esCorrecto);
            resultados.Add(resultado);
            avance?.Report(resultado);
        }
    }

    /// <summary>
    /// Ejecuta cada algoritmo una vez con pocos datos antes de medir, para que la primera
    /// medición no pague costos de arranque (carga de código, primeros accesos al disco). O(costo de ordenar 2 000 datos con cada algoritmo).
    /// </summary>
    private void Calentar()
    {
        int[] datos = _generador.Generar(TamanoDeCalentamiento, CondicionDeDatos.Aleatorio);
        foreach (IAlgoritmoMedible algoritmo in _algoritmos)
        {
            algoritmo.Preparar(datos);
            algoritmo.Ejecutar();
        }
    }

    /// <summary>Ordena una copia con <c>Array.Sort</c>; solo sirve para verificar las salidas. O(n log n).</summary>
    /// <param name="datos">Datos originales.</param>
    /// <returns>Copia ordenada.</returns>
    private static int[] OrdenarComoReferencia(int[] datos)
    {
        int[] referencia = (int[])datos.Clone();
        Array.Sort(referencia);
        return referencia;
    }
}
