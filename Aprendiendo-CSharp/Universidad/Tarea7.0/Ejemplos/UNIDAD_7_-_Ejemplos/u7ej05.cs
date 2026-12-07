// Práctica u7ej05: sigue los argumentos, los valores iniciales y el resultado del código.
using System;
using System.IO;

class Programa
{
    class Estudiante
    {
        public string matricula = "";
        public string nombre = "";
        public int carrera = 0;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string linea = "";
        Estudiante e = new();
        StreamReader? dataFile = null;

        dataFile = Abrir_r("estud1.txt");

        while (!(dataFile == null || dataFile.EndOfStream))
        {
            linea = (dataFile?.ReadLine() ?? "");
            Console.WriteLine($"{linea}");
        }

        dataFile?.Dispose();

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
