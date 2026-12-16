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

    /// <summary>Crea el banco.</summary>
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
    /// medición no pague costos de arranque (carga de código, primeros accesos al disco).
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

    private static int[] OrdenarComoReferencia(int[] datos)
    {
        int[] referencia = (int[])datos.Clone();
        Array.Sort(referencia);
        return referencia;
    }
}
