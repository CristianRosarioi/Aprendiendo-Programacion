// Práctica asleer0c: sigue los argumentos, los valores iniciales y el resultado del código.
using System;
using System.IO;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string linea = "";
        StreamReader? leer = Abrir_r("fff.dat");

        while (!(leer == null || leer.EndOfStream))
        {
            linea = (leer?.ReadLine() ?? "");
            Console.WriteLine($"{linea}");

            // quitar endl y probar
        }

        leer?.Dispose();

        return 0;
    }

    static StreamReader? Abrir_r(string nombre)
    {
        try
        {
            return new StreamReader(nombre);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
