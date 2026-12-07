// Sigue mayor en el programa y observa la salida «El mayor es».
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<int> numeros = new();

        numeros.Add(34);
        numeros.Add(55);
        numeros.Add(47);
        Console.WriteLine($"El mayor es: {mayor(numeros)}");

        return 0;
    }

    static int mayor(List<int> arreglo)
    {
        int mayor = arreglo[0];

        for (int i = 0; i < arreglo.Count; i++)
        {
            if (arreglo[i] > mayor)
            {
                mayor = arreglo[i];
            }
        }

        return mayor;
    }

}
