using Ordenamiento.Consola.Algoritmos;
using Ordenamiento.Consola.Interfaz;
using Ordenamiento.Consola.Opciones;
using Ordenamiento.Core.Banco;

namespace Ordenamiento.Consola;

/// <summary>
/// Arma el menú y decide si el programa corre de forma interactiva o con argumentos de línea
/// de comandos. Recibe la entrada y la salida como parámetros para poder probarlo con texto.
/// </summary>
internal sealed class AplicacionDeConsola
{
    private const int CodigoDeExito = 0;

    private readonly ContextoDeConsola _contexto;

    /// <summary>Crea la aplicación. O(1).</summary>
    /// <param name="lector">De dónde se leen los datos.</param>
    /// <param name="salida">Dónde se escribe.</param>
    public AplicacionDeConsola(TextReader lector, TextWriter salida)
    {
        var vista = new VistaDeArreglo(salida);
        _contexto = new ContextoDeConsola(
            new EntradaDeUsuario(lector, salida),
            salida,
            vista,
            CatalogoDeConsola.Crear(salida, vista));
    }

    /// <summary>Ejecuta el programa. O(costo de la opción o del modo elegido).</summary>
    /// <param name="argumentos">Argumentos de la línea de comandos; vacío para el menú.</param>
    /// <returns>Código de salida del proceso (0 = éxito).</returns>
    public int Ejecutar(string[] argumentos)
    {
        try
        {
            if (argumentos.Length > 0)
            {
                return new ModoPorArgumentos(_contexto).Ejecutar(argumentos);
            }

            CrearMenu().Ejecutar();
            return CodigoDeExito;
        }
        catch (EntradaTerminadaException)
        {
            _contexto.Salida.WriteLine();
            Mensajes.Aviso(_contexto.Salida, "La entrada se cerró; el programa termina.");
            return CodigoDeExito;
        }
    }

    /// <summary>Arma el menú con una opción por funcionalidad, en el orden en que se muestran. O(1).</summary>
    private MenuPrincipal CrearMenu() => new(_contexto,
    [
        new OpcionOrdenarLista(_contexto),
        new OpcionTrazaPasoAPaso(_contexto),
        new OpcionIntercalarArchivos(_contexto),
        new OpcionBancoDePruebas(_contexto, "Banco de pruebas rápido (1 000, 5 000 y 10 000 datos)", ConfiguracionDelBanco.Rapida),
        new OpcionBancoDePruebas(_contexto, "Banco de pruebas completo (10 000, 50 000 y 100 000 datos)", ConfiguracionDelBanco.Completa),
        new OpcionDemostracionAutomatica(_contexto),
    ]);
}
