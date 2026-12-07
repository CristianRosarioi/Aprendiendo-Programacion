// Práctica u2ej13: sigue los argumentos, los valores iniciales y el resultado del código.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int tabla = 5;

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"5 X {i} = {(5 * i)}");
        }

        return 0;
    }

}
