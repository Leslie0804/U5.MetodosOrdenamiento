using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Datos;

namespace Ordenamiento.Core.Banco;

/// <summary>Un renglón de resultados del banco de pruebas.</summary>
/// <param name="Algoritmo">Nombre del algoritmo.</param>
/// <param name="Tipo">Interno o externo.</param>
/// <param name="Tamano">Número de registros ordenados.</param>
/// <param name="Condicion">Orden inicial de los datos.</param>
/// <param name="Medicion">Tiempos, número de ejecuciones y conteo de operaciones.</param>
/// <param name="ResultadoCorrecto">Si la salida coincidió exactamente con la de referencia.</param>
public sealed record ResultadoDeMedicion(
    string Algoritmo,
    TipoDeAlgoritmo Tipo,
    int Tamano,
    CondicionDeDatos Condicion,
    Medicion Medicion,
    bool ResultadoCorrecto)
{
    /// <summary>Atajo al conteo de operaciones de la medición.</summary>
    public ConteoDeOperaciones Conteo => Medicion.Conteo;
}
