using Ordenamiento.Consola.Algoritmos;
using Ordenamiento.Consola.Interfaz;
using Ordenamiento.Core.Datos;
using Ordenamiento.Core.Externos;
using Ordenamiento.Core.Internos;

namespace Ordenamiento.Consola.Opciones;

/// <summary>
/// Recorre sin intervención del usuario los casos límite de los ocho algoritmos (vacío, un
/// elemento, repetidos, negativos, extremos de int...) y los errores que el programa debe
/// rechazar. Al final indica cuántas verificaciones fueron correctas.
/// </summary>
internal sealed class OpcionDemostracionAutomatica : IOpcionDeMenu
{
    private static readonly (string Nombre, int[] Datos)[] CasosLimite =
    [
        ("Arreglo vacío", []),
        ("Un solo elemento", [7]),
        ("Dos elementos al revés", [9, 4]),
        ("Ya ordenado", [1, 2, 3, 4, 5, 6, 7, 8]),
        ("Orden inverso", [8, 7, 6, 5, 4, 3, 2, 1]),
        ("Con repetidos", [5, 3, 5, 1, 3, 5, 1]),
        ("Todos iguales", [4, 4, 4, 4, 4]),
        ("Con negativos", [-3, 10, -50, 0, 7, -3]),
        ("Extremos de int", [int.MaxValue, 0, int.MinValue, -1, 1, int.MaxValue]),
    ];

    private readonly ContextoDeConsola _contexto;
    private int _verificaciones;
    private int _correctas;

    /// <summary>Crea la opción. O(1).</summary>
    public OpcionDemostracionAutomatica(ContextoDeConsola contexto)
    {
        _contexto = contexto;
    }

    /// <inheritdoc />
    public string Titulo => "Demostración automática de casos límite";

    /// <inheritdoc />
    public void Ejecutar()
    {
        _verificaciones = 0;
        _correctas = 0;

        foreach ((string nombre, int[] datos) in CasosLimite)
        {
            ProbarCasoLimite(nombre, datos);
        }

        ProbarErroresEsperados();
        EscribirResumen();
    }

    /// <summary>Ordena el mismo caso con los ocho algoritmos y compara cada salida con <c>Array.Sort</c>. O(8 · costo de ordenar el caso).</summary>
    /// <param name="nombre">Nombre del caso límite.</param>
    /// <param name="datos">Datos del caso.</param>
    private void ProbarCasoLimite(string nombre, int[] datos)
    {
        Mensajes.Titulo(_contexto.Salida, $"Caso: {nombre}");
        _contexto.Salida.WriteLine("Entrada:");
        _contexto.Vista.Mostrar(datos);

        int[] esperado = (int[])datos.Clone();
        Array.Sort(esperado);
        _contexto.Salida.WriteLine("Resultado esperado:");
        _contexto.Vista.Mostrar(esperado);

        foreach (IAlgoritmoDeConsola algoritmo in _contexto.Algoritmos)
        {
            int[] copia = (int[])datos.Clone();
            algoritmo.Ordenar(copia);
            Verificar(copia.AsSpan().SequenceEqual(esperado), $"{algoritmo.Nombre} ordenó correctamente.", $"{algoritmo.Nombre} produjo un resultado incorrecto.");
        }
    }

    /// <summary>Provoca a propósito cada error que el programa debe rechazar, en una carpeta temporal que se borra al final. O(1).</summary>
    private void ProbarErroresEsperados()
    {
        Mensajes.Titulo(_contexto.Salida, "Errores que el programa debe rechazar");
        string carpeta = Path.Combine(Path.GetTempPath(), $"demostracion-{Guid.NewGuid():N}");
        Directory.CreateDirectory(carpeta);
        try
        {
            ProbarError<ArgumentNullException>("Ordenar un arreglo nulo", () => new OrdenamientoBurbuja<int>().Ordenar(null!));
            ProbarError<FileNotFoundException>("Ordenar un archivo que no existe", () => new OrdenamientoMezclaDirecta().Ordenar(Path.Combine(carpeta, "no-existe.bin")));
            ProbarError<InvalidOperationException>("Ordenar un archivo con bytes sueltos", () => OrdenarArchivoDanado(carpeta));
            ProbarError<InvalidOperationException>("Intercalar un archivo que no está ordenado", () => IntercalarDesordenado(carpeta));
            ProbarError<ArgumentOutOfRangeException>("Crear Intercalación con bloques de 0 registros", () => new OrdenamientoPorIntercalacion(0, new OrdenamientoRadix()));
            ProbarError<ArgumentOutOfRangeException>("Generar una cantidad negativa de datos", () => new GeneradorDeDatos().Generar(-5, CondicionDeDatos.Aleatorio));
        }
        finally
        {
            Directory.Delete(carpeta, recursive: true);
        }
    }

    /// <summary>Ejecuta una acción que debe fallar con un tipo de excepción concreto y registra si así ocurrió. O(costo de la acción).</summary>
    /// <typeparam name="TExcepcion">Excepción esperada.</typeparam>
    /// <param name="descripcion">Qué se intenta hacer.</param>
    /// <param name="accion">Operación inválida.</param>
    private void ProbarError<TExcepcion>(string descripcion, Action accion) where TExcepcion : Exception
    {
        try
        {
            accion();
            Verificar(false, string.Empty, $"{descripcion}: no se detectó el error.");
        }
        catch (TExcepcion error)
        {
            Verificar(true, $"{descripcion}: rechazado con {typeof(TExcepcion).Name}: {Mensajes.DescribirError(error)}", string.Empty);
        }
    }

    /// <summary>Crea un archivo de 6 bytes (1.5 registros) e intenta ordenarlo; debe fallar. O(1).</summary>
    /// <param name="carpeta">Carpeta temporal.</param>
    private static void OrdenarArchivoDanado(string carpeta)
    {
        string ruta = Path.Combine(carpeta, "danado.bin");
        // 6 bytes: un entero completo (4 bytes) y 2 bytes sobrantes.
        File.WriteAllBytes(ruta, [1, 0, 0, 0, 2, 0]);
        new OrdenamientoMezclaNatural().Ordenar(ruta);
    }

    /// <summary>Intenta intercalar un archivo que no está ordenado; debe fallar. O(1).</summary>
    /// <param name="carpeta">Carpeta temporal.</param>
    private static void IntercalarDesordenado(string carpeta)
    {
        string rutaA = Path.Combine(carpeta, "A.bin");
        string rutaB = Path.Combine(carpeta, "B.bin");
        ArchivoDeEnteros.Escribir(rutaA, [1, 9, 3]);
        ArchivoDeEnteros.Escribir(rutaB, [2, 4]);
        new OrdenamientoPorIntercalacion().IntercalarArchivosOrdenados(rutaA, rutaB, Path.Combine(carpeta, "C.bin"));
    }

    /// <summary>Cuenta una verificación y escribe el mensaje de éxito o de error. O(1).</summary>
    /// <param name="esCorrecto">Resultado de la verificación.</param>
    /// <param name="mensajeDeExito">Texto si fue correcta.</param>
    /// <param name="mensajeDeError">Texto si falló.</param>
    private void Verificar(bool esCorrecto, string mensajeDeExito, string mensajeDeError)
    {
        _verificaciones++;
        if (esCorrecto)
        {
            _correctas++;
            Mensajes.Exito(_contexto.Salida, mensajeDeExito);
        }
        else
        {
            Mensajes.Error(_contexto.Salida, mensajeDeError);
        }
    }

    /// <summary>Escribe cuántas verificaciones fueron correctas. O(1).</summary>
    private void EscribirResumen()
    {
        _contexto.Salida.WriteLine();
        string resumen = $"Verificaciones correctas: {_correctas} de {_verificaciones}.";
        if (_correctas == _verificaciones)
        {
            Mensajes.Exito(_contexto.Salida, resumen);
        }
        else
        {
            Mensajes.Error(_contexto.Salida, resumen);
        }
    }
}
