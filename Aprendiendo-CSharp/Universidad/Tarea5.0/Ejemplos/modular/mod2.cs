// Sigue f2 en el programa y observa la salida «Entre un numero entero positivo [0, 16]».
using System;

partial class Programa
{
    static void f2()
    {
        int x = 0;

        Console.Write("\n\nEntre un numero entero positivo [0, 16]: ");
        x = int.Parse(LeerPalabra());
        Console.WriteLine($"\n\nEl factorial de x = {x}  es {factorial(x)}");
    }
}
