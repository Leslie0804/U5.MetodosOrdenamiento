using Ordenamiento.Consola.Algoritmos;
using Ordenamiento.Consola.Interfaz;
using Ordenamiento.Core.Comun;

namespace Ordenamiento.Consola.Opciones;

/// <summary>El usuario escribe una lista de números y elige con qué algoritmo ordenarla.</summary>
internal sealed class OpcionOrdenarLista : IOpcionDeMenu
{
    private const int MaximoDeElementos = 1_000;

    private readonly ContextoDeConsola _contexto;

    /// <summary>Crea la opción. O(1).</summary>
    public OpcionOrdenarLista(ContextoDeConsola contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public string Titulo => "Ordenar una lista que tú escribes";

    /// <inheritdoc />
    public void Ejecutar()
    {
        IAlgoritmoDeConsola algoritmo = SelectorDeAlgoritmo.Elegir(_contexto);
        int[] datos = _contexto.Entrada.LeerListaDeEnteros(
            $"Escribe los números separados por espacios o comas (máximo {MaximoDeElementos:N0}): ",
            MaximoDeElementos);

        _contexto.Salida.WriteLine("Antes de ordenar:");
        _contexto.Vista.Mostrar(datos);

        ConteoDeOperaciones conteo = algoritmo.Ordenar(datos);

        _contexto.Salida.WriteLine($"Después de ordenar con {algoritmo.Nombre}:");
        _contexto.Vista.Mostrar(datos);
        Mensajes.Exito(_contexto.Salida, $"Lista ordenada. {SelectorDeAlgoritmo.Describir(conteo)}.");
    }
}
