// Práctica asescrlect0: sigue los argumentos, los valores iniciales y el resultado del código.
using System;
using System.IO;

class Programa
{
    static string linea = "";

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        // VARIABLES PARA CAPTURAR LOS CAMPOS DE LOS REGISTROS
        string nombre = "Hotel Estudiantes";
        int hab = 103;
        float precio = (float)(265.09);

        // APERTURA DEL ARCHIVO PARA ESCRITURA
        StreamWriter? escritor = Abrir_a("Hoteles.txt");

        if (escritor == null)
        {
            Console.WriteLine("\nError !! ");
            Environment.Exit(0);
        }

        escritor!.Write($"{nombre} {hab} {precio:g6}\n");
        escritor?.Dispose();

        // APERTURA DEL ARCHIVO PARA LECTURA
        StreamReader? lector = Abrir_r("Hoteles.txt");

        if (lector == null)
        {
            Console.WriteLine("\nError !! ");
            Environment.Exit(0);
        }

        // LECTURA Y VISUALIZACIÓN DE REGISTROS
        while (!(lector == null || lector.EndOfStream))
        {
            linea = (lector?.ReadLine() ?? "");
            Console.Write($"\n{linea}");
        }

        lector?.Dispose();
        Console.WriteLine("\n");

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
    static StreamWriter? Abrir_a(string nombre)
    {
        try
        {
            return new StreamWriter(nombre, true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
