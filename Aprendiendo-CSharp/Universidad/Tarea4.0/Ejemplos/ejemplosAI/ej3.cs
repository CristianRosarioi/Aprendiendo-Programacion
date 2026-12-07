// Sigue los datos desde el mensaje «Contenido final» hasta «Cantidad despues de clear».
using System;
using System.Collections.Generic;
using System.Linq;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<int> numeros = new();
        int i = 0;

        numeros.Add(10);
        numeros.Add(20);
        numeros.Add(30);

        // Contenido: 10, 20, 30
        numeros.Insert(0 + 1, 15);

        // Inserta antes del indice 1.
        // Contenido: 10, 15, 20, 30
        numeros.RemoveAt(0 + 2);

        // Elimina el elemento del indice 2.
        // Contenido: 10, 15, 30
        numeros.RemoveAt(numeros.Count - 1);

        // Elimina el ultimo.
        // Contenido: 10, 15
        if (numeros.Count > 4)
        {
            numeros.RemoveRange(4, numeros.Count - 4);
        }
        else
        {
            numeros.AddRange(Enumerable.Repeat(99, 4 - numeros.Count));
        }

        // Amplia hasta cuatro elementos; los nuevos valen 99.
        // Contenido: 10, 15, 99, 99
        Console.WriteLine("Contenido final:");

        i = 0;

        while (i < numeros.Count)
        {
            Console.Write($"{numeros[i]} ");

            i++;
        }

        Console.WriteLine($"\nPrimero: {numeros[0]}");
        Console.WriteLine($"Ultimo: {numeros[^1]}");
        Console.WriteLine($"Cantidad: {numeros.Count}");
        numeros.Clear();
        Console.WriteLine($"Cantidad despues de clear: {numeros.Count}");

        return 0;
    }

}
