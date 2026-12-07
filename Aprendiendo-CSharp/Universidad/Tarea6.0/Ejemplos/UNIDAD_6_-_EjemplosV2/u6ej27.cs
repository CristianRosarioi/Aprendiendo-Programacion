// Sigue los datos desde el mensaje «Imprimiendo arreglo del primero al ultimo» hasta «Imprimiendo arreglo del ultimo al primero».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int SIZE = 5;
        int[] numeros = { 31, 19, 14, 74, 9 };
        int[] numerosPtr = numeros;
        int indiceNumerosPtr = 0;

        Console.Write("Imprimiendo arreglo del primero al ultimo\n");

        int indice = 0;

        while (indice < SIZE)
        {
            Console.WriteLine($"[{indice}] (numeros[{indiceNumerosPtr}]): {numerosPtr[indiceNumerosPtr]}");

            indice++;
            indiceNumerosPtr++;
        }

        Console.Write("\nImprimiendo arreglo del ultimo al primero\n");

        indice = SIZE - 1;
        indiceNumerosPtr--;

        while (indice >= 0)
        {
            Console.WriteLine($"[{indice}] (numeros[{indiceNumerosPtr}]): {numerosPtr[indiceNumerosPtr]}");

            indice--;
            indiceNumerosPtr--;
        }

        return 0;
    }

}
