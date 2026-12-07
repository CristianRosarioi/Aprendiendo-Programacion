// Sigue print en el programa.
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<string> comidas = new();
        int v = 0;

        comidas.Add("Pincho de Camarones");
        comidas.Add("Chuleta Fresca a la Parrilla");
        comidas.Add("Fabada");
        comidas.Add("Paella Marinera");
        comidas.Add("Vino Pinot Noir");
        comidas.Add("Vino Late Harvest");

        v = 0;

        while (v != comidas.Count)
        {
            Console.WriteLine($"{comidas[v]}");

            v++;
        }

        v = 0;

        // cout << endl << *(v + 2) << endl << endl;
        comidas.RemoveAt(v + 2);
        mostrar(comidas);
        Console.WriteLine($"\n\n{comidas.Count}");
        comidas.Clear();
        Console.WriteLine($"\n\n{comidas.Count}");

        return 0;
    }

    static void mostrar(List<string> arr)
    {
        for (int i = 0; i < arr.Count; i++)
        {
            Console.WriteLine($"{arr[i]}");
        }
    }

}
