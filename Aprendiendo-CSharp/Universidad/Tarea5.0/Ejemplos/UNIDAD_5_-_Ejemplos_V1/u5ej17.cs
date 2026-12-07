// Sigue printMessage en el programa y observa la salida «Cantidad de veces que me han llamado».
using System;

class Programa
{
    static int cantidadDeLlamadas = 0;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        for (int i = 0; i < 10; i++)
        {
            printMessage();
        }

        return 0;
    }

    static void printMessage()
    {
        cantidadDeLlamadas++;

        Console.WriteLine($"Cantidad de veces que me han llamado: {cantidadDeLlamadas}");
    }

}
