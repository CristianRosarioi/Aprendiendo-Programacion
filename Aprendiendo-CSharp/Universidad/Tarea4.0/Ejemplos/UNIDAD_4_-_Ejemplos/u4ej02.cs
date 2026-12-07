// Sigue mayor en el programa y observa la salida «El mayor es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int SIZE = 5;
        int[] numeros = { 34, 23, 33, 66, 45 };

        Console.WriteLine($"El mayor es {mayor(numeros, SIZE)}");

        return 0;
    }

    static int mayor(int[] x, int s)
    {
        int m = x[0];

        for (int i = 0; i < s; i++)
        {
            if (x[i] > m)
            {
                m = x[i];
            }
        }

        return m;
    }

}
