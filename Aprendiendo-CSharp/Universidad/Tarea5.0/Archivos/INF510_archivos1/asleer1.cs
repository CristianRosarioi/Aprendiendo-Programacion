// Práctica asleer1: sigue los argumentos, los valores iniciales y el resultado del código.
using System;
using System.IO;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string linea = "";
        string NombreArchivo = "";

        Console.Write("\n\nEntre el nombre del archivo de texto a leer: ");
        NombreArchivo = LeerPalabra();

        StreamReader? lee = null;

        lee = Abrir_r(NombreArchivo);

        // Crea un objeto para lectura
        if (lee == null)
        {
            Console.WriteLine("\nError !! ");
            Environment.Exit(0);
        }

        while (!(lee == null || lee.EndOfStream))
        {
            if ((lee == null) || (lee == null))
            {
                Console.Write("\nError durante lectura de archivo");
                break;
            }
            else
            {
                // lee >> linea; // tambien, y es mas corto, pero no me gusta, (^_~)
                linea = (lee?.ReadLine() ?? "");

                // Prefiero este, me es mas explicito
                Console.Write($"\n{linea}");
            }
        }

        lee?.Dispose();

        return 0;
    }

    static string LeerPalabra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        if (Console.In.Peek() < 0)
            throw new System.IO.EndOfStreamException();

        string palabra = "";

        while (Console.In.Peek() >= 0 && !char.IsWhiteSpace((char)Console.In.Peek()))
            palabra += (char)Console.Read();

        return palabra;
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
