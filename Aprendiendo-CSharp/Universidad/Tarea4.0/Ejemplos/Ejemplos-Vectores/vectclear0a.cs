// Sigue los datos desde el mensaje «> La capacidad del <vector> actual es» hasta «> Me han empujado elementos y ahora tengo».
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<string> v = new();

        Console.WriteLine($"\n=> La capacidad del <vector> actual es: {v.Capacity}");
        v.Add("Estamos en <vector>, ! que bien !");
        v.Add("Y tenemos 6 puntos");
        v.Add("Para el next lab");
        Console.WriteLine($"\n=> La capacidad del <vector> actual es: {v.Capacity}");
        Console.Write("\n=> El contenido actual en el <vector> es:\n\n");

        for (int i = 0; i < v.Count; i++)
        {
            Console.WriteLine($"  {v[i]}");
        }

        v.Clear();

        if (v.Count == 0)
        {
            Console.WriteLine($"\n=> Estoy vacio, mi size es: {v.Count}  elementos");
        }
        else
        {
            Console.WriteLine($"\n=> Estoy lleno con {v.Count} elementos\n\n Los cuales son: ");

            for (int k = 0; k < v.Count; k++)
            {
                Console.WriteLine($"   {v[k]}");
            }
        }

        Console.WriteLine($"\n=> La capacidad del <vector> actual es: {v.Capacity}");
        v.Add("Ahora le cargo un elemento");
        v.Add("Otro elemento");
        Console.WriteLine($"\n=> La capacidad del <vector> actual es: {v.Capacity}");

        if (v.Count == 0)
        {
            Console.WriteLine($"\n=> Estoy vacio, mi size es: {v.Count}  elementos");
        }
        else
        {
            Console.WriteLine($"\n=> Me han empujado elementos y ahora tengo {v.Count}, los cuales son: \n");

            for (int k = 0; k < v.Count; k++)
            {
                Console.WriteLine($"   {v[k]}");
            }
        }

        return 0;
    }

}
