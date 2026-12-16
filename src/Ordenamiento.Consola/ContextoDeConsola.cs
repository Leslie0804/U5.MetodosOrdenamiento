using Ordenamiento.Consola.Algoritmos;
using Ordenamiento.Consola.Interfaz;

namespace Ordenamiento.Consola;

/// <summary>
/// Lo que comparten todas las opciones del menú. Agruparlo evita pasar cuatro parámetros a
/// cada clase.
/// </summary>
/// <param name="Entrada">Lectura validada de datos.</param>
/// <param name="Salida">Dónde se escribe.</param>
/// <param name="Vista">Dibuja arreglos con sus índices.</param>
/// <param name="Algoritmos">Los ocho algoritmos disponibles.</param>
internal sealed record ContextoDeConsola(
    EntradaDeUsuario Entrada,
    TextWriter Salida,
    VistaDeArreglo Vista,
    IReadOnlyList<IAlgoritmoDeConsola> Algoritmos);
