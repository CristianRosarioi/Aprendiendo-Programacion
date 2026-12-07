// Sigue los datos desde el mensaje «Contenido del vector».
using System;
using System.Linq;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string[] entradas = Enumerable.Repeat("", 5).ToArray();
        string[] p = entradas;
        int indiceP = 0;

        p[indiceP] = "Alitas Picantes Deshuesadas";
        indiceP++;

        // nos movemos a la segunda posicion
        p[indiceP] = "Palitos Mozarella";
        p[indiceP + 2] = "Bastoncitos de Camarones";

        // P ya esta movido, cae en la 4ta posicion
        Console.Write("Contenido del vector:\n\n");

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"[{i}]: {entradas[i]}");
        }

        Console.WriteLine();

        return 0;
    }

}
