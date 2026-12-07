// Este fue el que yo hice en el aula, pero tuve que corregir varias cosas y abajo esta el otro.
using System;
using System.Collections.Generic;
using System.Linq;

class Programa
{
    class Perfumes
    {
        public string nombrePerfume = "";
        public double precioPerfume = 0;
    }

    static void NombredeNegocio()
    {
        Console.WriteLine("Accesorios Mashiaj: tu perfumeria preferida");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<Perfumes> perfume = Enumerable.Range(0, 5).Select(_ => new Perfumes()).ToList();
        int opcion = 0;
        int i = 0;

        // Datos iniciales de los 5 perfumes
        perfume[0].nombrePerfume = "One Million 3.4 oz";
        perfume[0].precioPerfume = 5000;
        perfume[1].nombrePerfume = "Armari Aqua di Gio 3.4 oz";
        perfume[1].precioPerfume = 7500;
        perfume[2].nombrePerfume = "Dolce Gabanna Light blue 4.2 oz";
        perfume[2].precioPerfume = 4200;
        perfume[3].nombrePerfume = "Nautica Voyage 3.4 oz";
        perfume[3].precioPerfume = 2500;
        perfume[4].nombrePerfume = "Valentino Born in roma 3.4 oz";
        perfume[4].precioPerfume = 6500;

        Console.WriteLine("\nBienvenidos a");
        NombredeNegocio();
        Console.WriteLine("+-------------------------------------------------------------+");
        Console.WriteLine($"|  {"Opcion  ",-6}| {"        Perfume",-40}| {" Precio",-8}");
        Console.WriteLine("+-------------------------------------------------------------+");

        i = 0;

        while (i < perfume.Count)
        {
            Console.WriteLine($"| {i + 1,-8} | {perfume[i].nombrePerfume,-40} | {perfume[i].precioPerfume,-8:F2} |");

            i++;
        }

        Console.WriteLine("+----------+-----------------------------------------------------+");
        Console.Write("\n\nSeleccione Una Opcion (1, 2, 3, 4, 5,): ");
        opcion = int.Parse(LeerPalabra());

        if (opcion == 1)
        {
            Console.WriteLine("\nAqui esta su perfume: One Million 3.4 oz");
        }
        else if (opcion == 2)
        {
            Console.WriteLine("\nAqui esta su perfume: Armari Aqua di Gio 3.4 oz");
        }
        else if (opcion == 3)
        {
            Console.WriteLine("\nAqui esta su perfume: Dolce Gabanna Light blue 4.2 oz");
        }
        else if (opcion == 4)
        {
            Console.WriteLine("\nAqui esta su perfume: Nautica Voyage 3.4 oz");
        }
        else if (opcion == 5)
        {
            Console.WriteLine("\nAqui esta su perfume: Valentino Born in roma 3.4 oz");
        }
        else
        {
            Console.WriteLine($"\npor favor Presta Atencion a lo que haces: {opcion} NO ESTA ENTRE ESTOS NUMEROS (1,2,3,4,5,)");
        }

        return 0;
    }

    static string LeerPalabra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        if (Console.In.Peek() < 0)
            throw new System.IO.EndOfStreamException();

        string palabra = "";

        while (Console.In.Peek() >= 0 && !char.IsWhiteSpace((char)Console.In.Peek()))
            palabra += (char)Console.Read();

        return palabra;
    }

}
