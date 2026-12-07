// Sigue los datos desde el mensaje «Contenido del arreglo -numeros» hasta «Despliega el contenido del arreglo desde».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int SIZE = 8;
        int[] numeros = { 5, 10, 15, 20, 25, 30, 35, 40 };
        int[] numPtr = Array.Empty<int>();
        int indiceNumPtr = 0;
        int contador = 0;

        indiceNumPtr = 0;
        numPtr = numeros;

        Console.Write("Contenido del arreglo -numeros-\n");

        contador = 0;

        while (contador < SIZE)
        {
            Console.Write($"{numPtr[indiceNumPtr]}  ");

            indiceNumPtr++;
            contador++;
        }

        Console.Write("\n\nDespliega el contenido del arreglo desde\nel ultimo elemento hasta el primero:\n");

        contador = 0;

        while (contador < SIZE)
        {
            indiceNumPtr--;

            Console.Write($"{numPtr[indiceNumPtr]}  ");

            contador++;
        }

        return 0;
    }

}
