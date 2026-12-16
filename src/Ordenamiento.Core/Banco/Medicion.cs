using Ordenamiento.Core.Comun;

namespace Ordenamiento.Core.Banco;

/// <summary>Tiempos y conteo obtenidos al medir un algoritmo con unos datos.</summary>
/// <param name="TiempoRealMs">Mediana del tiempo transcurrido (reloj de pared), en milisegundos.</param>
/// <param name="TiempoCpuMs">Promedio del tiempo de CPU del proceso por ejecución, en milisegundos.</param>
/// <param name="Ejecuciones">Cuántas veces se ejecutó el algoritmo para obtener los tiempos.</param>
/// <param name="Conteo">Operaciones de la última ejecución (son iguales en todas, porque los datos son los mismos).</param>
public sealed record Medicion(double TiempoRealMs, double TiempoCpuMs, int Ejecuciones, ConteoDeOperaciones Conteo);
