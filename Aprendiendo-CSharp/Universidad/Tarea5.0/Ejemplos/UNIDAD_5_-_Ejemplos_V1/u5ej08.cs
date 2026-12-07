// Sigue imprimeVector en el programa.
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<int> numeros = creaVector(10, 50);

        imprimeVector(numeros);

        return 0;
    }

    static List<int> creaVector(int cantidad, int limite)
    {
        // El generador de números aleatorios ya se inicializa al arrancar.
        List<int> temp = new();
        int numero = 0;

        for (int i = 0; i < cantidad; i++)
        {
            numero = Random.Shared.Next() % limite + 1;

            temp.Add(numero);
        }

        return temp;
    }

    static void imprimeVector(List<int> v)
    {
        int ite = 0;

        while (ite != v.Count)
        {
            Console.WriteLine($"{v[ite]}");

            ite++;
        }
    }

}
