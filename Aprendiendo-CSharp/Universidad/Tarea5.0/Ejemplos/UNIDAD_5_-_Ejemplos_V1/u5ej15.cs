// Sigue suma, suma en el programa.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Console.WriteLine($"{suma(4, 5)}");
        Console.WriteLine($"{sumaDecimal(3.5, 4.0):g6}");

        return 0;
    }

    static int suma(int a, int b)
    {
        return a + b;
    }

    static double sumaDecimal(double a, double b)
    {
        return a + b;
    }

}
