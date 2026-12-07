// Sigue los datos desde el mensaje «Introduzca su nombre completo» hasta «Su nombre completo es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string nombre = "";

        Console.Write("Introduzca su nombre completo: ");
        nombre = (Console.ReadLine() ?? "");
        Console.WriteLine($"\n\nSu nombre completo es: {nombre}");

        return 0;
    }

}
