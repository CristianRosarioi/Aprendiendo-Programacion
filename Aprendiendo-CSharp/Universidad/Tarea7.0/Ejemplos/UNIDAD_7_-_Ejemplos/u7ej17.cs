// Sigue los datos desde el mensaje «Abriendo archivo» hasta «Fin del programa».
using System;
using System.IO;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        StreamReader? dataFile = null;
        string linea = "";

        Console.Write("Abriendo archivo...\n\n");

        dataFile = Abrir_r("libros.txt");

        if (dataFile == null)
        {
            Console.Write("Error al abrir el archivo.\n");
            Console.Write("Puede que el archivo no exista.\n");
        }
        else
        {
            Console.Write("Leyendo el archivo...\n");

            while (!(dataFile == null || dataFile.EndOfStream))
            {
                linea = (dataFile?.ReadLine() ?? "");
                Console.WriteLine($"{linea}");
            }

            Console.Write("Cerrando archivo...\n");
            dataFile?.Dispose();
        }

        Console.Write("Fin del programa.\n");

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
