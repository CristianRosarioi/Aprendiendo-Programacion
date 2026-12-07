// Práctica vect0: sigue los argumentos, los valores iniciales y el resultado del código.
using System;
using System.Collections.Generic;
using System.Linq;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        // Declaracion de vectores
        List<float> v1 = new();

        // Crea un vector vacio
        List<float> v2 = Enumerable.Repeat((float)(0), 10).ToList();

        // Crea un vector con 10 elementos con valor por defecto 0.0
        List<float> v3 = Enumerable.Repeat((float)(3.33), 5).ToList();

        // Crea un vector con 5 elementos, cada uno con valor 3.33
        List<string> v4 = new();

        // Crea un vector vacio de cadenas
        // push_back para agregar elementos al final del vector
        v1.Add((float)(1.23));
        v2.Add((float)(2.34));
        v3.Add((float)(103.44));
        v4.Add("Ferreiras");

        // at(), size()
        // at(indice)  para accesar  elementos de los vectores
        // indice en el rango [ 0, size() - 1) ]
        Console.WriteLine($"{v1[0]:g6}");
        Console.WriteLine($"{v2[1]:g6}");
        Console.WriteLine($"{v3[v3.Count - 1]:g6}");
        Console.WriteLine($"{v4[0]}");
        Console.WriteLine($"{v2[10]:g6}");

        return 0;
    }

}
