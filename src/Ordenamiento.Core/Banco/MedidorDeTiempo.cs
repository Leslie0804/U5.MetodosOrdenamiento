using System.Diagnostics;
using Ordenamiento.Core.Comun;

namespace Ordenamiento.Core.Banco;

/// <summary>Tiempos y conteo obtenidos al medir un algoritmo con unos datos.</summary>
/// <param name="TiempoRealMs">Mediana del tiempo transcurrido (reloj de pared), en milisegundos.</param>
/// <param name="TiempoCpuMs">Promedio del tiempo de CPU del proceso por ejecución, en milisegundos.</param>
/// <param name="Ejecuciones">Cuántas veces se ejecutó el algoritmo para obtener los tiempos.</param>
/// <param name="Conteo">Operaciones de la última ejecución (son iguales en todas, porque los datos son los mismos).</param>
public sealed record Medicion(double TiempoRealMs, double TiempoCpuMs, int Ejecuciones, ConteoDeOperaciones Conteo);

/// <summary>
/// Cronometra un algoritmo con dos relojes:
/// <list type="bullet">
/// <item>Tiempo real con <see cref="Stopwatch"/> (resolución menor a un microsegundo).</item>
/// <item>Tiempo de CPU con <see cref="Process.TotalProcessorTime"/>: lo que el procesador
/// trabajó para el proceso, sin contar esperas de disco ni otros programas.</item>
/// </list>
/// El contador de CPU del sistema operativo solo avanza en saltos de 10 a 16 ms. Por eso, si una
/// ejecución dura menos, se repite hasta acumular un tiempo mínimo y se promedia: los errores de
/// redondeo de cada lectura se compensan entre sí.
/// </summary>
public sealed class MedidorDeTiempo
{
    private const int EjecucionesMinimasPredeterminadas = 3;
    private const int EjecucionesMaximasPredeterminadas = 1000;
    private static readonly TimeSpan TiempoMinimoPredeterminado = TimeSpan.FromMilliseconds(500);

    private readonly int _ejecucionesMinimas;
    private readonly int _ejecucionesMaximas;
    private readonly TimeSpan _tiempoMinimoAcumulado;

    /// <summary>Crea un medidor con 3 ejecuciones mínimas, 1000 máximas y 0.5 s acumulados. O(1).</summary>
    public MedidorDeTiempo()
        : this(EjecucionesMinimasPredeterminadas, EjecucionesMaximasPredeterminadas, TiempoMinimoPredeterminado)
    {
    }

    /// <summary>Crea un medidor con reglas de repetición propias. O(1).</summary>
    /// <param name="ejecucionesMinimas">Ejecuciones que siempre se hacen (al menos 1).</param>
    /// <param name="ejecucionesMaximas">Tope de ejecuciones para casos muy rápidos.</param>
    /// <param name="tiempoMinimoAcumulado">Tiempo real que se busca acumular antes de detenerse.</param>
    /// <exception cref="ArgumentOutOfRangeException">Si los límites no son coherentes.</exception>
    public MedidorDeTiempo(int ejecucionesMinimas, int ejecucionesMaximas, TimeSpan tiempoMinimoAcumulado)
    {
        Validar.MayorOIgualA(ejecucionesMinimas, 1);
        Validar.MayorOIgualA(ejecucionesMaximas, ejecucionesMinimas);
        Validar.MayorOIgualA(tiempoMinimoAcumulado.Ticks, 0);
        _ejecucionesMinimas = ejecucionesMinimas;
        _ejecucionesMaximas = ejecucionesMaximas;
        _tiempoMinimoAcumulado = tiempoMinimoAcumulado;
    }

    /// <summary>
    /// Ejecuta el algoritmo las veces necesarias y devuelve la mediana del tiempo real y el
    /// promedio del tiempo de CPU. La preparación de cada ejecución no se cronometra. O(r · costo del algoritmo), con r ejecuciones.
    /// </summary>
    /// <param name="algoritmo">Algoritmo que se mide.</param>
    /// <param name="datos">Datos de entrada; no se modifican.</param>
    /// <returns>Los tiempos y el conteo de operaciones.</returns>
    public Medicion Medir(IAlgoritmoMedible algoritmo, int[] datos)
    {
        Validar.NoNulo(algoritmo);
        Validar.NoNulo(datos);

        using Process proceso = Process.GetCurrentProcess();
        var tiemposReales = new List<double>();
        TimeSpan realAcumulado = TimeSpan.Zero;
        TimeSpan cpuAcumulado = TimeSpan.Zero;
        ConteoDeOperaciones conteo = default;

        while (DebeRepetir(tiemposReales.Count, realAcumulado))
        {
            algoritmo.Preparar(datos);
            LiberarMemoriaPendiente();

            proceso.Refresh();
            TimeSpan cpuInicial = proceso.TotalProcessorTime;
            long marcaInicial = Stopwatch.GetTimestamp();

            conteo = algoritmo.Ejecutar();

            TimeSpan real = Stopwatch.GetElapsedTime(marcaInicial);
            proceso.Refresh();
            cpuAcumulado += proceso.TotalProcessorTime - cpuInicial;
            realAcumulado += real;
            tiemposReales.Add(real.TotalMilliseconds);
        }

        return new Medicion(
            CalcularMediana(tiemposReales),
            cpuAcumulado.TotalMilliseconds / tiemposReales.Count,
            tiemposReales.Count,
            conteo);
    }

    /// <summary>Decide si hace falta otra ejecución: siempre hasta el mínimo, y después mientras no se acumule el tiempo mínimo y no se llegue al máximo. O(1).</summary>
    /// <param name="ejecucionesHechas">Ejecuciones ya medidas.</param>
    /// <param name="realAcumulado">Tiempo real acumulado.</param>
    /// <returns><c>true</c> si se debe repetir.</returns>
    private bool DebeRepetir(int ejecucionesHechas, TimeSpan realAcumulado) =>
        ejecucionesHechas < _ejecucionesMinimas
        || (realAcumulado < _tiempoMinimoAcumulado && ejecucionesHechas < _ejecucionesMaximas);

    /// <summary>
    /// Fuerza una recolección de basura ANTES de cronometrar, para que no ocurra una a mitad
    /// de la medición y se le cobre al algoritmo un trabajo que no hizo. O(tamaño del montículo administrado).
    /// </summary>
    private static void LiberarMemoriaPendiente()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    /// <summary>La mediana resiste mejor que el promedio a una ejecución lenta aislada. O(k log k).</summary>
    private static double CalcularMediana(List<double> valores)
    {
        double[] ordenados = [.. valores];
        Array.Sort(ordenados);
        int mitad = ordenados.Length / 2;
        return ordenados.Length % 2 == 1
            ? ordenados[mitad]
            : (ordenados[mitad - 1] + ordenados[mitad]) / 2;
    }
}
