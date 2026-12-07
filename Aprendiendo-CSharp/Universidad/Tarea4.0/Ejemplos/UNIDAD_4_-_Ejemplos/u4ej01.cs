// Sigue los datos desde el mensaje «Sumatoria» hasta «Promedio».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int SIZE = 5;
        int[] numeros = { 34, 23, 33, 66, 45 };
        int sumaAcumulada = 0;

        for (int i = 0; i < SIZE; i++)
        {
            sumaAcumulada += numeros[i];
        }

        Console.WriteLine($"Sumatoria = {sumaAcumulada,6}");
        Console.WriteLine($"Promedio  = {(double)(sumaAcumulada) / SIZE,-6:F2}");

        return 0;
    }

}
