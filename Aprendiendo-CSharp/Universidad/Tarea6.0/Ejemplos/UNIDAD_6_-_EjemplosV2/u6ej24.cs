// Práctica u6ej24: sigue los argumentos, los valores iniciales y el resultado del código.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numeros = { 31, 19, 14, 74, 9 };
        int[] numerosPtr = numeros;
        int indice = 0;

        while (indice < 5)
        {
            numerosPtr[indice] *= 2;

            Console.WriteLine($"{indice}: {numerosPtr[indice]}");

            indice++;
        }

        return 0;
    }

}
