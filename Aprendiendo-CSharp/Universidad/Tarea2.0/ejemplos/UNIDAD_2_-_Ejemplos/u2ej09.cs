// Sigue los datos desde el mensaje «contador».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int contador = 10;

        while (contador > 0)
        {
            Console.WriteLine($"contador = {contador}");

            contador--;
        }

        return 0;
    }

}
