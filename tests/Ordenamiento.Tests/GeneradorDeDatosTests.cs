using Ordenamiento.Core.Datos;

namespace Ordenamiento.Tests;

/// <summary>Pruebas del generador de datos del banco.</summary>
public class GeneradorDeDatosTests
{
    /// <summary>CP-46: genera la cantidad pedida y todos los valores caen en [0, máximo).</summary>
    [Fact(DisplayName = "CP-46 Cantidad y rango de valores")]
    public void Generar_DevuelveCantidadYRangoCorrectos()
    {
        int[] datos = new GeneradorDeDatos().Generar(10_000, CondicionDeDatos.Aleatorio);

        Assert.Equal(10_000, datos.Length);
        Assert.All(datos, valor => Assert.InRange(valor, 0, GeneradorDeDatos.ValorMaximoExclusivoPredeterminado - 1));
    }

    /// <summary>CP-47: con la misma semilla se obtienen exactamente los mismos datos.</summary>
    [Fact(DisplayName = "CP-47 Misma semilla, mismos datos")]
    public void MismaSemilla_GeneraLosMismosDatos()
    {
        int[] primero = new GeneradorDeDatos(123).Generar(1_000, CondicionDeDatos.Aleatorio);
        int[] segundo = new GeneradorDeDatos(123).Generar(1_000, CondicionDeDatos.Aleatorio);

        Assert.Equal(primero, segundo);
    }

    /// <summary>CP-48: ordenado es no decreciente, inverso es no creciente y los tres tienen los mismos valores.</summary>
    [Fact(DisplayName = "CP-48 Condiciones ordenado e inverso")]
    public void Condiciones_TienenElOrdenPedidoYLosMismosValores()
    {
        var generador = new GeneradorDeDatos();
        int[] aleatorio = generador.Generar(5_000, CondicionDeDatos.Aleatorio);
        int[] ordenado = generador.Generar(5_000, CondicionDeDatos.Ordenado);
        int[] inverso = generador.Generar(5_000, CondicionDeDatos.Inverso);

        int[] referencia = (int[])aleatorio.Clone();
        Array.Sort(referencia);
        Assert.Equal(referencia, ordenado);
        Assert.Equal(referencia.Reverse().ToArray(), inverso);
    }

    /// <summary>CP-49: una cantidad negativa se rechaza.</summary>
    [Fact(DisplayName = "CP-49 Cantidad negativa")]
    public void CantidadNegativa_LanzaExcepcion()
    {
        var generador = new GeneradorDeDatos();

        Assert.Throws<ArgumentOutOfRangeException>(() => generador.Generar(-1, CondicionDeDatos.Aleatorio));
    }

    /// <summary>CP-50: cantidad cero produce un arreglo vacío.</summary>
    [Fact(DisplayName = "CP-50 Cantidad cero")]
    public void CantidadCero_DevuelveArregloVacio()
    {
        Assert.Empty(new GeneradorDeDatos().Generar(0, CondicionDeDatos.Ordenado));
    }

    /// <summary>CP-51: un valor máximo menor que 1 se rechaza.</summary>
    [Fact(DisplayName = "CP-51 Valor máximo inválido")]
    public void ValorMaximoInvalido_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GeneradorDeDatos(1, 0));
    }
}
