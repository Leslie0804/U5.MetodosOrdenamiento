using Ordenamiento.Consola.Interfaz;
using Ordenamiento.Core.Banco;
using Ordenamiento.Core.Datos;

namespace Ordenamiento.Consola.Opciones;

/// <summary>
/// Escribe en forma de tabla cada resultado del banco en cuanto está listo, para que el
/// usuario vea el avance durante una corrida larga.
/// </summary>
internal sealed class ReporteDeBanco : IProgress<ResultadoDeMedicion>
{
    private const string Formato = "{0,-26} {1,-8} {2,9} {3,-10} {4,12} {5,12} {6,6} {7,16} {8,16} {9,-3}";

    private readonly TextWriter _salida;

    /// <summary>Crea el reporte. O(1).</summary>
    public ReporteDeBanco(TextWriter salida)
    {
        _salida = salida;
    }

    /// <summary>Escribe los nombres de las columnas. O(1).</summary>
    public void EscribirEncabezado()
    {
        _salida.WriteLine(string.Format(Formato, "Algoritmo", "Tipo", "Tamaño", "Condición", "CPU (ms)", "Real (ms)", "Ejec.", "Comparaciones", "Movimientos", "OK"));
        _salida.WriteLine(new string('-', 127));
    }

    /// <summary>Escribe un renglón por resultado. O(1).</summary>
    public void Report(ResultadoDeMedicion value)
    {
        _salida.WriteLine(string.Format(
            Formato,
            value.Algoritmo,
            value.Tipo,
            value.Tamano.ToString("N0"),
            value.Condicion.Describir(),
            value.Medicion.TiempoCpuMs.ToString("N3"),
            value.Medicion.TiempoRealMs.ToString("N3"),
            value.Medicion.Ejecuciones,
            value.Conteo.Comparaciones.ToString("N0"),
            value.Conteo.Movimientos.ToString("N0"),
            value.ResultadoCorrecto ? "sí" : "NO"));
    }

    /// <summary>Indica si todas las salidas coincidieron con la referencia. O(r), con r resultados.</summary>
    public void EscribirResumen(IReadOnlyList<ResultadoDeMedicion> resultados, TimeSpan duracion)
    {
        int correctos = resultados.Count(resultado => resultado.ResultadoCorrecto);
        _salida.WriteLine();
        string texto = $"{correctos} de {resultados.Count} mediciones produjeron una salida correcta. Duración total: {duracion:hh\\:mm\\:ss}.";
        if (correctos == resultados.Count)
        {
            Mensajes.Exito(_salida, texto);
        }
        else
        {
            Mensajes.Error(_salida, texto);
        }
    }
}
