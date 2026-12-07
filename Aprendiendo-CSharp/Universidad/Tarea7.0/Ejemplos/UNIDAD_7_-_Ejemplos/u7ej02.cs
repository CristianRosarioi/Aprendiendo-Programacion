// ********************************************************************************
using System;
using System.IO;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        StreamWriter? dataFile = null;

        Console.Write("Abriendo archivo...\n");

        // Abre el archivo en modo APPEND (agregar)
        dataFile = Abrir_a("texto.txt");

        Console.Write("Escribiendo mas data en el archivo.\n");
        dataFile!.Write("Canario\n");
        dataFile!.Write("Pico Cruzado\n");
        dataFile!.Write("Lechuza Cara Ceniza\n");
        dataFile!.Write("Cigua Palmera\n");
        Console.Write("Cerrando el archivo.\n");

        // Cierra el archivo
        dataFile?.Dispose();
        Console.Write("Fin.\n");

        return 0;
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
