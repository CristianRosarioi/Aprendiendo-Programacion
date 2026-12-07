// Práctica vecterase0: sigue los argumentos, los valores iniciales y el resultado del código.
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<double> v = new();

        // CARGAMOS ALGUNOS ELEMENTOS EN v
        v.Add(1.23);
        v.Add(12.33);
        v.Add(13.44);
        v.Add(14.55);
        v.Add(15.66);
        v.Add(16.77);
        v.Add(17.88);

        // VEMOS EL CONTENIDO DEL VECTOR
        Console.Write("\n=> El contenido del <vector> es:\n\n");

        for (int k = 0; k < v.Count; k++)
        {
            Console.Write($"  {v[k]:g6}");
        }

        // BORRAMOS EL 6to. ELEMENTO
        v.RemoveAt(0 + 5);

        // begin() apunta a la posicion 1
        // VEMOS EL CONTENIDO DEL VECTOR
        Console.WriteLine("\n\n=> El contenido ahora es: \n");

        for (int k = 0; k < v.Count; k++)
        {
            Console.Write($"  {v[k]:g6}");
        }

        // BORRAMOS LOS ELEMENTOS EN EL RANGO [3,4]
        v.RemoveRange(0 + 2, (0 + 4) - (0 + 2));

        // VEMOS EL CONTENIDO DEL VECTOR
        Console.WriteLine("\n\n=> El contenido ahora es: \n");

        for (int k = 0; k < v.Count; k++)
        {
            Console.Write($"  {v[k]:g6}");
        }

        Console.WriteLine();

        return 0;
    }

}
