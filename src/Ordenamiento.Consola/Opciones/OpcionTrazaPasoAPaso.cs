using Ordenamiento.Consola.Algoritmos;
using Ordenamiento.Consola.Interfaz;
using Ordenamiento.Core.Comun;
using Ordenamiento.Core.Datos;

namespace Ordenamiento.Consola.Opciones;

/// <summary>
/// Muestra cómo cambia el arreglo (o los archivos F, F1 y F2) después de cada paso de un
/// algoritmo. Se limita a pocos datos para que la traza se pueda leer.
/// </summary>
internal sealed class OpcionTrazaPasoAPaso : IOpcionDeMenu
{
    private const int MinimoDeDatos = 2;
    private const int MaximoDeDatos = 20;
    private const int ValorMaximoParaLaTraza = 100;
    private const int OrigenEscrito = 1;
    private const int OrigenGenerado = 2;

    private static readonly CondicionDeDatos[] Condiciones =
        [CondicionDeDatos.Aleatorio, CondicionDeDatos.Ordenado, CondicionDeDatos.Inverso];

    private readonly ContextoDeConsola _contexto;

    /// <summary>Crea la opción. O(1).</summary>
    public OpcionTrazaPasoAPaso(ContextoDeConsola contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public string Titulo => "Ver la traza paso a paso de un algoritmo";

    /// <inheritdoc />
    public void Ejecutar()
    {
        IAlgoritmoDeConsola algoritmo = SelectorDeAlgoritmo.Elegir(_contexto);
        int[] datos = ObtenerDatos();

        _contexto.Salida.WriteLine();
        _contexto.Salida.WriteLine("Datos iniciales:");
        _contexto.Vista.Mostrar(datos);
        _contexto.Salida.WriteLine();

        ConteoDeOperaciones conteo = algoritmo.OrdenarMostrandoPasos(datos);

        _contexto.Salida.WriteLine("Resultado final:");
        _contexto.Vista.Mostrar(datos);
        Mensajes.Exito(_contexto.Salida, $"{algoritmo.Nombre} terminó. {SelectorDeAlgoritmo.Describir(conteo)}.");
    }

    /// <summary>Pregunta si los datos se escriben o se generan y los obtiene. O(n).</summary>
    /// <returns>Datos para la traza.</returns>
    private int[] ObtenerDatos()
    {
        _contexto.Salida.WriteLine($"  {OrigenEscrito}. Escribir los datos");
        _contexto.Salida.WriteLine($"  {OrigenGenerado}. Generarlos al azar");
        int origen = _contexto.Entrada.LeerEnteroEnRango("¿De dónde salen los datos? ", OrigenEscrito, OrigenGenerado);
        return origen == OrigenEscrito ? LeerDatosEscritos() : GenerarDatos();
    }

    /// <summary>Lee la lista escrita por el usuario, validada. O(n).</summary>
    /// <returns>Datos escritos.</returns>
    private int[] LeerDatosEscritos() =>
        _contexto.Entrada.LeerListaDeEnteros($"Escribe hasta {MaximoDeDatos} números separados por espacios: ", MaximoDeDatos);

    /// <summary>Pide la cantidad y la condición (aleatorio, ordenado o inverso) y genera los datos. O(n log n) por las condiciones ordenada e inversa.</summary>
    /// <returns>Datos generados.</returns>
    private int[] GenerarDatos()
    {
        int cantidad = _contexto.Entrada.LeerEnteroEnRango(
            $"¿Cuántos datos? ({MinimoDeDatos} a {MaximoDeDatos}): ", MinimoDeDatos, MaximoDeDatos);
        for (int indice = 0; indice < Condiciones.Length; indice++)
        {
            _contexto.Salida.WriteLine($"  {indice + 1}. {Condiciones[indice].Describir()}");
        }

        int eleccion = _contexto.Entrada.LeerEnteroEnRango("¿En qué orden inicial? ", 1, Condiciones.Length);
        // Semilla basada en el reloj para que cada traza muestre datos distintos; valores
        // menores que 100 para que las columnas sean angostas y fáciles de seguir.
        var generador = new GeneradorDeDatos(Environment.TickCount, ValorMaximoParaLaTraza);
        return generador.Generar(cantidad, Condiciones[eleccion - 1]);
    }
}
