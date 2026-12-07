// Práctica u3ej08: sigue los argumentos, los valores iniciales y el resultado del código.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string pais = "Republica Dominicana";
        int ite = 0;

        while (ite != pais.Length)
        {
            Console.WriteLine($"{pais[ite]}");

            ite++;
        }

        return 0;
    }

}
