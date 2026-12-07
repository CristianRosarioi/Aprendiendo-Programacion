// Sigue los datos desde el mensaje «Direccion punteroA» hasta «punteroA es MENOR que punteroB». Las ubicaciones se muestran como etiquetas de variable e índice.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int SIZE = 5;
        int[] numeros = { 31, 19, 14, 74, 9 };
        int[] numerosPtr = numeros;
        int[] punteroA = numerosPtr;
        int indicePunteroA = 1;
        int[] punteroB = numerosPtr;
        int indicePunteroB = 4;

        Console.WriteLine($"Direccion punteroA: numeros[{indicePunteroA}]");
        Console.WriteLine($"Direccion punteroB: numeros[{indicePunteroB}]");
        Console.WriteLine();

        if (indicePunteroA > indicePunteroB)
        {
            Console.Write("punteroA es MAYOR que punteroB");
        }
        else if (indicePunteroA == indicePunteroB)
        {
            Console.Write("puntero es IGUAL que punteroB");
        }
        else
        {
            Console.Write("punteroA es MENOR que punteroB");
        }

        Console.WriteLine();

        return 0;
    }

}
