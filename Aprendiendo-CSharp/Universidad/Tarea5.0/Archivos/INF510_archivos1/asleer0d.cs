// Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
using System;
using System.IO;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string line = "";
        StreamReader? leer = Abrir_r("fff.dat");

        if (leer != null)
        {
            while (!(leer == null || leer.EndOfStream))
            {
                // Verifica la apertura
                line = (leer?.ReadLine() ?? "");
                Console.WriteLine($"{line}");
            }
        }
        else
        {
            Console.Write("\nERROR ABRIENDO EL ARCHIVO DE TEXTO\n");
            Environment.Exit(1);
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
