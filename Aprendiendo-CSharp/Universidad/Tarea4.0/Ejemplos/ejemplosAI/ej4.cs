// Sigue los datos desde el mensaje «Numeros multiplicados por dos».
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<int> numeros = new();
        int iter = 0;

        numeros.Add(5);
        numeros.Add(10);
        numeros.Add(15);

        iter = 0;

        while (iter != numeros.Count)
        {
            numeros[iter] = numeros[iter] * 2;
            iter++;
        }

        Console.WriteLine("Numeros multiplicados por dos:");

        iter = 0;

        while (iter != numeros.Count)
        {
            Console.WriteLine($"{numeros[iter]}");

            iter++;
        }

        return 0;
    }

}
