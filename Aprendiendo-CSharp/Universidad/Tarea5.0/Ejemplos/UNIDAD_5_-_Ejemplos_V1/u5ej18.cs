// Sigue suma, suma, suma en el programa.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Console.WriteLine($"{suma(3, 4)}");
        Console.WriteLine($"{sumaCuatro(8, 7, 92, 1)}");
        Console.WriteLine($"{sumaDecimal(3.2f, 4.5f):g6}");

        return 0;
    }

    static int suma(int a, int b)
    {
        return a + b;
    }

    static int sumaCuatro(int a, int b, int c, int d)
    {
        return a + b + c + d;
    }

    static float sumaDecimal(float a, float b)
    {
        return a + b;
    }

}
