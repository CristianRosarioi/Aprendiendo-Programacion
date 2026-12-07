// Sigue los datos desde el mensaje «Ingrese su nombre y apellido».
using System;

class Programa
{
    static string nombreCompleto = "";
    static int letra = 0;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Console.Write("Ingrese su nombre y apellido: ");
        nombreCompleto = (Console.ReadLine() ?? "");

        letra = 0;

        while (letra != nombreCompleto.Length)
        {
            Console.WriteLine($"{nombreCompleto[letra]}");

            letra++;
        }

        return 0;
    }

}
