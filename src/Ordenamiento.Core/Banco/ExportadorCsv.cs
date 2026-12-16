using System.Globalization;
using System.Text;
using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Datos;

namespace Ordenamiento.Core.Banco;

/// <summary>
/// Convierte los resultados del banco a CSV (valores separados por comas) para abrirlos en
/// Excel o graficarlos. Los números usan punto decimal sin importar la configuración regional,
/// para que el archivo se lea igual en cualquier computadora.
/// </summary>
public static class ExportadorCsv
{
    /// <summary>Encabezado del archivo.</summary>
    public const string Encabezado =
        "algoritmo,tipo,tamano,condicion,tiempo_real_ms,tiempo_cpu_ms,ejecuciones,comparaciones,movimientos,pasadas,correcto";

    private const char Separador = ',';
    private const char Comilla = '"';

    /// <summary>Escribe los resultados en un archivo CSV con codificación UTF-8. O(r).</summary>
    /// <param name="resultados">Resultados del banco.</param>
    /// <param name="ruta">Archivo de destino; se reemplaza si existe.</param>
    public static void Exportar(IEnumerable<ResultadoDeMedicion> resultados, string ruta)
    {
        Validar.RutaConTexto(ruta);
        File.WriteAllText(ruta, ConvertirATexto(resultados), Encoding.UTF8);
    }

    /// <summary>Genera el contenido CSV completo, encabezado incluido. O(r).</summary>
    /// <param name="resultados">Resultados del banco.</param>
    /// <returns>El texto CSV.</returns>
    public static string ConvertirATexto(IEnumerable<ResultadoDeMedicion> resultados)
    {
        Validar.NoNulo(resultados);
        var texto = new StringBuilder();
        texto.AppendLine(Encabezado);
        foreach (ResultadoDeMedicion resultado in resultados)
        {
            texto.AppendLine(ConvertirRenglon(resultado));
        }

        return texto.ToString();
    }

    /// <summary>Convierte un resultado en un renglón CSV con punto decimal (cultura invariante). O(1).</summary>
    /// <param name="resultado">Resultado de una medición.</param>
    /// <returns>Renglón CSV.</returns>
    private static string ConvertirRenglon(ResultadoDeMedicion resultado)
    {
        CultureInfo invariante = CultureInfo.InvariantCulture;
        string[] campos =
        [
            Escapar(resultado.Algoritmo),
            resultado.Tipo.ToString(),
            resultado.Tamano.ToString(invariante),
            resultado.Condicion.Describir(),
            resultado.Medicion.TiempoRealMs.ToString("F4", invariante),
            resultado.Medicion.TiempoCpuMs.ToString("F4", invariante),
            resultado.Medicion.Ejecuciones.ToString(invariante),
            resultado.Conteo.Comparaciones.ToString(invariante),
            resultado.Conteo.Movimientos.ToString(invariante),
            resultado.Conteo.Pasadas.ToString(invariante),
            resultado.ResultadoCorrecto ? "si" : "no",
        ];
        return string.Join(Separador, campos);
    }

    /// <summary>Encierra el texto entre comillas si contiene comas o comillas (regla de RFC 4180). O(longitud del texto).</summary>
    private static string Escapar(string texto)
    {
        if (!texto.Contains(Separador) && !texto.Contains(Comilla))
        {
            return texto;
        }

        string comillaDoble = new(Comilla, 2);
        return Comilla + texto.Replace(Comilla.ToString(), comillaDoble) + Comilla;
    }
}
