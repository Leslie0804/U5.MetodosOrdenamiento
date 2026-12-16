using System.Text;
using Ordenamiento.Consola;

// Punto de entrada: solo configura la consola y delega todo en la aplicación.
Console.OutputEncoding = Encoding.UTF8;
var aplicacion = new AplicacionDeConsola(Console.In, Console.Out);
return aplicacion.Ejecutar(args);
