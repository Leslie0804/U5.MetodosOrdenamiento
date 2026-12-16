using Ordenamiento.Core;
using Ordenamiento.Core.Banco;
using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Datos;
using Ordenamiento.Core.Internos;

namespace Ordenamiento.Tests;

/// <summary>Pruebas del banco de pruebas, el medidor, el exportador y el catálogo.</summary>
public class BancoDePruebasTests
{
    private static readonly CondicionDeDatos[] TodasLasCondiciones =
        [CondicionDeDatos.Aleatorio, CondicionDeDatos.Ordenado, CondicionDeDatos.Inverso];

    /// <summary>CP-52: el banco mide las 8 × 2 × 3 combinaciones y todas producen salida correcta.</summary>
    [Fact(DisplayName = "CP-52 Banco completo con datos pequeños")]
    public void Banco_MideTodasLasCombinacionesCorrectamente()
    {
        var configuracion = new ConfiguracionDelBanco([50, 300], TodasLasCondiciones, semilla: 1);
        IReadOnlyList<IAlgoritmoMedible> algoritmos = CatalogoDeAlgoritmos.CrearMedibles();
        var medidor = new MedidorDeTiempo(1, 1, TimeSpan.Zero);

        IReadOnlyList<ResultadoDeMedicion> resultados;
        try
        {
            resultados = new BancoDePruebas(configuracion, algoritmos, medidor).Ejecutar();
        }
        finally
        {
            foreach (IAlgoritmoMedible algoritmo in algoritmos)
            {
                algoritmo.Dispose();
            }
        }

        Assert.Equal(8 * 2 * 3, resultados.Count);
        Assert.All(resultados, resultado => Assert.True(resultado.ResultadoCorrecto, resultado.Algoritmo));
    }

    /// <summary>CP-53: el medidor hace al menos las ejecuciones mínimas y reporta tiempos no negativos.</summary>
    [Fact(DisplayName = "CP-53 Ejecuciones mínimas del medidor")]
    public void Medidor_RespetaEjecucionesMinimas()
    {
        using var algoritmo = new AlgoritmoInternoMedible(new OrdenamientoShell<int>());
        var medidor = new MedidorDeTiempo(3, 3, TimeSpan.FromHours(1));

        Medicion medicion = medidor.Medir(algoritmo, [5, 4, 3, 2, 1]);

        Assert.Equal(3, medicion.Ejecuciones);
        Assert.True(medicion.TiempoRealMs >= 0);
        Assert.True(medicion.TiempoCpuMs >= 0);
    }

    /// <summary>CP-54: un máximo de ejecuciones menor que el mínimo se rechaza.</summary>
    [Fact(DisplayName = "CP-54 Límites del medidor incoherentes")]
    public void Medidor_MaximoMenorQueMinimo_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new MedidorDeTiempo(5, 2, TimeSpan.Zero));
    }

    /// <summary>CP-55: el CSV tiene encabezado, un renglón por resultado y punto decimal.</summary>
    [Fact(DisplayName = "CP-55 Exportación a CSV")]
    public void Exportador_GeneraEncabezadoYRenglones()
    {
        var resultado = new ResultadoDeMedicion(
            "Burbuja", TipoDeAlgoritmo.Interno, 10_000, CondicionDeDatos.Inverso,
            new Medicion(12.5, 12.25, 3, new ConteoDeOperaciones(100, 200, 4)), ResultadoCorrecto: true);

        string[] lineas = ExportadorCsv.ConvertirATexto([resultado]).Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExportadorCsv.Encabezado, lineas[0]);
        Assert.Equal("Burbuja,Interno,10000,Inverso,12.5000,12.2500,3,100,200,4,si", lineas[1]);
        Assert.Equal(2, lineas.Length);
    }

    /// <summary>CP-56: un nombre con coma se encierra entre comillas para no romper las columnas.</summary>
    [Fact(DisplayName = "CP-56 CSV con comas en el nombre")]
    public void Exportador_EscapaNombresConComa()
    {
        var resultado = new ResultadoDeMedicion(
            "Algoritmo, variante", TipoDeAlgoritmo.Externo, 1, CondicionDeDatos.Aleatorio,
            new Medicion(1, 1, 1, default), ResultadoCorrecto: false);

        string texto = ExportadorCsv.ConvertirATexto([resultado]);

        Assert.Contains("\"Algoritmo, variante\",Externo", texto);
    }

    /// <summary>CP-57: ejecutar sin preparar los datos se rechaza con InvalidOperationException.</summary>
    [Fact(DisplayName = "CP-57 Ejecutar sin preparar")]
    public void AlgoritmoMedible_SinPreparar_LanzaExcepcion()
    {
        using var algoritmo = new AlgoritmoInternoMedible(new OrdenamientoRadix());

        Assert.Throws<InvalidOperationException>(() => algoritmo.Ejecutar());
    }

    /// <summary>CP-58: preparar y ejecutar no modifica el arreglo original del banco.</summary>
    [Fact(DisplayName = "CP-58 Los datos originales no se modifican")]
    public void AlgoritmoMedible_NoModificaLosDatosOriginales()
    {
        int[] originales = [3, 1, 2];
        using var algoritmo = new AlgoritmoInternoMedible(new OrdenamientoBurbuja<int>());

        algoritmo.Preparar(originales);
        algoritmo.Ejecutar();

        Assert.Equal(new[] { 3, 1, 2 }, originales);
        Assert.Equal(new[] { 1, 2, 3 }, algoritmo.ObtenerResultado());
    }

    /// <summary>CP-59: el catálogo ofrece 5 internos y 3 externos con nombres distintos.</summary>
    [Fact(DisplayName = "CP-59 Catálogo de algoritmos")]
    public void Catalogo_TieneOchoAlgoritmosConNombresUnicos()
    {
        var nombres = CatalogoDeAlgoritmos.CrearInternos().Select(algoritmo => algoritmo.Nombre)
            .Concat(CatalogoDeAlgoritmos.CrearExternos().Select(algoritmo => algoritmo.Nombre))
            .ToList();

        Assert.Equal(8, nombres.Count);
        Assert.Equal(nombres.Count, nombres.Distinct().Count());
    }
}
