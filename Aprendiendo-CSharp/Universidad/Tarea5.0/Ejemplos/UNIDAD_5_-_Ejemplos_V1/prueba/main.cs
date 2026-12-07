// Práctica main: sigue los argumentos, los valores iniciales y el resultado del código.
using System;

partial class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Console.WriteLine($"{suma(3, 4)}");

        return 0;
    }
}
