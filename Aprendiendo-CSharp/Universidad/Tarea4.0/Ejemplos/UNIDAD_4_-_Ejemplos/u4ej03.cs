// Práctica u4ej03: sigue los argumentos, los valores iniciales y el resultado del código.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string comida = "Guineito con Spaguetti";
        int vIte = 0;

        while (vIte != comida.Length)
        {
            Console.WriteLine($"{comida[vIte]}");

            vIte++;
        }

        return 0;
    }

}
