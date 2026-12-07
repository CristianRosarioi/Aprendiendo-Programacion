// Sigue los datos desde el mensaje «Elemento» hasta «Edad Promedio es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int SIZE = 5;

        // Declarando e inicializando el arreglo con valores
        int[] edades = { 23, 34, 55, 25, 58 };
        double sumatoria = 0;

        for (int i = 0; i < SIZE; i++)
        {
            Console.WriteLine($"Elemento {i}: {edades[i]}");

            sumatoria += edades[i];
        }

        Console.WriteLine($"Edad Promedio es {sumatoria / SIZE:g6}");

        return 0;
    }

}
