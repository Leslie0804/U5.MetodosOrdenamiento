using System.Diagnostics;
using Ordenamiento.Consola.Interfaz;
using Ordenamiento.Core;
using Ordenamiento.Core.Banco;
using Ordenamiento.Core.Datos;

namespace Ordenamiento.Consola.Opciones;

/// <summary>
/// Corre el banco de pruebas con una configuración, muestra el avance y exporta a CSV.
/// Lo usan tanto la opción del menú como el modo por argumentos.
/// </summary>
internal sealed class EjecutorDeBanco
{
    private readonly TextWriter _salida;

    /// <summary>Crea el ejecutor. O(1).</summary>
    public EjecutorDeBanco(TextWriter salida)
    {
        _salida = salida;
    }

    /// <summary>Describe qué se va a medir. O(1).</summary>
    public void DescribirConfiguracion(ConfiguracionDelBanco configuracion)
    {
        string tamanos = string.Join(", ", configuracion.Tamanos.Select(tamano => tamano.ToString("N0")));
        string condiciones = string.Join(", ", configuracion.Condiciones.Select(condicion => condicion.Describir()));
        _salida.WriteLine($"Tamaños: {tamanos}");
        _salida.WriteLine($"Condiciones: {condiciones}");
        _salida.WriteLine($"Semilla del generador: {configuracion.Semilla}");
        _salida.WriteLine("Cada medición se repite al menos 3 veces (y hasta acumular 0.5 s); se reporta el promedio de CPU y la mediana del tiempo real.");
    }

    /// <summary>Ejecuta el banco y devuelve los resultados. O(costo del banco).</summary>
    public IReadOnlyList<ResultadoDeMedicion> Ejecutar(ConfiguracionDelBanco configuracion)
    {
        IReadOnlyList<IAlgoritmoMedible> algoritmos = CatalogoDeAlgoritmos.CrearMedibles();
        try
        {
            var reporte = new ReporteDeBanco(_salida);
            reporte.EscribirEncabezado();
            long inicio = Stopwatch.GetTimestamp();
            IReadOnlyList<ResultadoDeMedicion> resultados =
                new BancoDePruebas(configuracion, algoritmos, new MedidorDeTiempo()).Ejecutar(reporte);
            reporte.EscribirResumen(resultados, Stopwatch.GetElapsedTime(inicio));
            return resultados;
        }
        finally
        {
            foreach (IAlgoritmoMedible algoritmo in algoritmos)
            {
                algoritmo.Dispose();
            }
        }
    }

    /// <summary>Guarda los resultados en CSV e informa la ruta completa. O(r), con r renglones.</summary>
    public void Exportar(IReadOnlyList<ResultadoDeMedicion> resultados, string ruta)
    {
        ExportadorCsv.Exportar(resultados, ruta);
        Mensajes.Exito(_salida, $"Resultados guardados en: {Path.GetFullPath(ruta)}");
    }
}
