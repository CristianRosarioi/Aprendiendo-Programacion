// Sigue suma, suma en el programa.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] arreglo = { 23, 4, 56, 1, -9 };

        Console.WriteLine($"{suma(4, 5)}");
        Console.WriteLine($"{sumaArreglo(arreglo, 5)}");

        return 0;
    }

    static int suma(int a, int b)
    {
        return a + b;
    }

    static int sumaArreglo(int[] arr, int cantidad)
    {
        int total = 0;

        for (int i = 0; i < cantidad; i++)
        {
            total += arr[i];
        }

        return total;
    }

}
