// Sigue print en el programa y observa la salida «comidas.size()».
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<string> comidas = new();
        List<string> bebidas = new();
        int ite = 0;

        bebidas.Add("Pina Colada");
        bebidas.Add("Vino Carbernet Sauvignon");
        bebidas.Add("Vino Pinot Noir");
        bebidas.Add("Vino Tempranillo");
        bebidas.Add("Vino Merlot");
        bebidas.Add("Cerveza Beck's");
        comidas.Add("Ravioli relleno de espinacas");
        comidas.Add("Canelones rellenos de carne");
        comidas.Add("Lasagna de pollo");
        comidas.Add("Crema de auyama");
        comidas.Add("Ravioli relleno de hongos");
        comidas.Add("Alitas en salsa BBQ");
        comidas.Add("Costillas Babyback");
        comidas.Add("Ribeye 16oz");
        comidas.Add("Chivo guisado picante");
        Console.WriteLine($"comidas.size()  : {comidas.Count}");
        Console.WriteLine($"comidas.empty() : {((((comidas.Count == 0) ? "Vacio" : "Tiene elementos")))}");
        Console.WriteLine($"comidas.at(5)   : {comidas[5]}");

        ite = comidas.IndexOf("Ribeye 16oz");

        Console.WriteLine($"comidas.find(\"Ribeye 16oz\"): {comidas[ite]}");

        // ite = 8
        mostrar(comidas);
        Console.WriteLine("comidas.erase(ite)");
        comidas.RemoveAt(ite);
        mostrar(comidas);
        Console.WriteLine("comidas.insert(ite - 4, \"Spaguetti a la bolognesa\")");
        comidas.Insert(ite - 4, "Spaguetti a la bolognesa");
        mostrar(comidas);
        Console.WriteLine("comidas.pop_back()");
        comidas.RemoveAt(comidas.Count - 1);
        mostrar(comidas);
        Console.WriteLine("comidas.swap(bebidas)");

        (comidas, bebidas) = (bebidas, comidas);

        mostrar(comidas);

        return 0;
    }

    static void mostrar(List<string> x)
    {
        Console.WriteLine();

        int ite = 0;

        while (ite != x.Count)
        {
            Console.WriteLine($"{x[ite]}");

            ite++;
        }

        Console.WriteLine("\n");
    }

}
