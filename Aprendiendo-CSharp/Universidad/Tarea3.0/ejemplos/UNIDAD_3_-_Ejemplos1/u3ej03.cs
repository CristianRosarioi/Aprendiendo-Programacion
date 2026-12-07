// Práctica u3ej03: sigue los argumentos, los valores iniciales y el resultado del código.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string opcion1 = "Ola";
        string opcion2 = "Hola";

        Console.WriteLine($"{((((string.CompareOrdinal(opcion1, opcion2) > 0)) ? 1 : 0))}");

        return 0;
    }

}
