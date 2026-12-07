// Este programa usa el objeto fstream para escribir data en un archivo.
using System;
using System.IO;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        StreamWriter? dataFile = null;
        string archivoTXT = "";

        Console.Write("Nombre del archivo: ");
        archivoTXT = (Console.ReadLine() ?? "");
        Console.Write("Abriendo archivo...\n");

        dataFile = Abrir_w(archivoTXT);

        // Abierto para escritura
        // dataFile.open(argv[1], ios::out); // Abierto para escritura
        Console.Write("Ahora escribiremos data en el archivo.\n");
        dataFile!.Write("Diany Martinez\n");
        dataFile!.Write("Jeyson Ortega\n");
        dataFile!.Write("Yeimy Jimenez\n");
        dataFile!.Write("Maria Duran\n");
        dataFile!.Write("Angel Grullon\n");
        dataFile?.Dispose();

        // Cerrar archivo
        Console.Write("Fin.\n");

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
