using Ordenamiento.Core.Banco;

namespace Ordenamiento.Consola.Opciones;

/// <summary>Opción del menú que corre el banco de pruebas con una configuración fija.</summary>
internal sealed class OpcionBancoDePruebas : IOpcionDeMenu
{
    private readonly ContextoDeConsola _contexto;
    private readonly ConfiguracionDelBanco _configuracion;
    private readonly EjecutorDeBanco _ejecutor;

    /// <summary>Crea la opción. O(1).</summary>
    /// <param name="contexto">Entrada, salida y vista.</param>
    /// <param name="titulo">Texto en el menú.</param>
    /// <param name="configuracion">Tamaños y condiciones que se medirán.</param>
    public OpcionBancoDePruebas(ContextoDeConsola contexto, string titulo, ConfiguracionDelBanco configuracion)
    {
        _contexto = contexto;
        Titulo = titulo;
        _configuracion = configuracion;
        _ejecutor = new EjecutorDeBanco(contexto.Salida);
    }

    /// <inheritdoc />
    public string Titulo { get; }

    /// <inheritdoc />
    public void Ejecutar()
    {
        _ejecutor.DescribirConfiguracion(_configuracion);
        _contexto.Salida.WriteLine("Con muchos datos puede tardar varios minutos: Burbuja y Quicksort con pivote último son O(n²) en algunos casos.");
        if (!_contexto.Entrada.Confirmar("¿Iniciar el banco de pruebas?"))
        {
            return;
        }

        IReadOnlyList<ResultadoDeMedicion> resultados = _ejecutor.Ejecutar(_configuracion);
        if (_contexto.Entrada.Confirmar("¿Exportar los resultados a un archivo CSV?"))
        {
            string ruta = _contexto.Entrada.LeerTextoOPredeterminado("Nombre del archivo", "resultados-banco.csv");
            _ejecutor.Exportar(resultados, ruta);
        }
    }
}
