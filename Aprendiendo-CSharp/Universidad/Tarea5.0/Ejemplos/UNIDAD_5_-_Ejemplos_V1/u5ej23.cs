// Sigue imprimeVector en el programa.
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<int> numeros = new();

        numeros = new List<int>(creaVector(5));

        imprimeVector(numeros);

        return 0;
    }

    static List<int> creaVector(int cantidad)
    {
        // El generador de números aleatorios ya se inicializa al arrancar.
        int numero = 0;
        List<int> arreglo = new();

        for (int i = 0; i < cantidad; i++)
        {
            numero = Random.Shared.Next() % 100 + 1;

            arreglo.Add(numero);
        }

        return arreglo;
    }

    static void imprimeVector(List<int> arr)
    {
        for (int i = 0; i < arr.Count; i++)
        {
            Console.WriteLine($"{arr[i]}");
        }
    }

}
