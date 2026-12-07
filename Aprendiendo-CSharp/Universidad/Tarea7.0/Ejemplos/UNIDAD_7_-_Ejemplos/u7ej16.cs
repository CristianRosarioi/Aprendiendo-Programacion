// Sigue los datos desde el mensaje «Abriendo archivo» hasta «Fin del programa».
using System;
using System.IO;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        StreamWriter? dataFile = null;

        Console.Write("Abriendo archivo...\n");

        dataFile = Abrir_w("libros.txt");

        Console.Write("Escribiendo en el archivo...\n");
        dataFile!.Write("Expert Oracle PL/SQL\n");
        dataFile!.Write("Ruby On Rails\n");
        dataFile!.Write("Database Design Solutions\n");
        dataFile!.Write("Starting Out C++\n");
        dataFile!.Write("Oracle PL/SQL Best Practices\n");
        Console.Write("Cerrando archivo...\n");
        dataFile?.Dispose();
        Console.Write("Fin del programa.\n");

        return 0;
    }

    static StreamWriter? Abrir_w(string nombre)
    {
        try
        {
            return new StreamWriter(nombre);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
