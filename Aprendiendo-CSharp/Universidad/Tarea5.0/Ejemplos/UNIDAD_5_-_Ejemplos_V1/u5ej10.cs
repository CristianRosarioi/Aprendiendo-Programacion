// Sigue imprimePostre en el programa y observa la salida «Postre 1».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        imprimePostre("Chocolate");

        return 0;
    }

    static void imprimePostre(string a = "Brownie", string b = "Tres leche", string c = "Frape de Macadamia")
    {
        Console.WriteLine($"Postre 1: {a}");
        Console.WriteLine($"Postre 2: {b}");
        Console.WriteLine($"Postre 3: {c}");
    }

}
