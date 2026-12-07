// El tamaño aleatorio está entre 10 y 30. Aquí las posiciones comienzan en cero; leerlas sin inicializar en C++ no produce un valor previsto.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        // El generador de números aleatorios ya se inicializa al arrancar.
        int tamano = Random.Shared.Next() % 21 + 10;

        // de 0 a 20
        Console.WriteLine($"Tamano del arreglo: {tamano}\n");

        int[] arreglo = new int[tamano];

        Console.Write("Imprimiendo el arreglo\n");

        for (int i = 0; i < tamano; i++)
        {
            Console.WriteLine($"{i}: {arreglo[i]}");
        }

        return 0;
    }

}
