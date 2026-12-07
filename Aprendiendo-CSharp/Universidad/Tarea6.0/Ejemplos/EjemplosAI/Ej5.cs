// Sigue los datos desde el mensaje «Primer valor» hasta «Arreglo completo».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numeros = { 10, 20, 30 };
        int[] ptr = numeros;
        int indicePtr = 0;

        Console.WriteLine($"Primer valor: {ptr[indicePtr]}");

        // Avanzar a la siguiente posicion
        indicePtr++;

        Console.WriteLine($"Segundo valor: {ptr[indicePtr]}");

        // Aumentar el valor apuntado
        ptr[indicePtr]++;

        Console.WriteLine($"Segundo valor aumentado: {ptr[indicePtr]}");
        Console.WriteLine("Arreglo completo: ");

        for (int i = 0; i < 3; i++)
        {
            Console.Write($"{numeros[i]} ");
        }

        Console.WriteLine();

        return 0;
    }

}
