// Práctica u2ej10: sigue los argumentos, los valores iniciales y el resultado del código.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        char letra = (char)(65);

        while (letra < 91)
        {
            Console.Write($"{letra} ");

            letra++;
        }

        Console.WriteLine();

        return 0;
    }

}
