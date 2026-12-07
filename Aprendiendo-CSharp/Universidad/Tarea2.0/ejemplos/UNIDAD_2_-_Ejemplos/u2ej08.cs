// Sigue los datos desde el mensaje «Primavera» hasta «Parametro invalido».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int estacion = 3;

        if (estacion == 1)
        {
            Console.WriteLine("Primavera");
        }
        else if (estacion == 2)
        {
            Console.WriteLine("Verano");
        }
        else if (estacion == 3)
        {
            Console.WriteLine("Otono");
        }
        else if (estacion == 4)
        {
            Console.WriteLine("Invierno");
        }
        else
        {
            Console.WriteLine("Parametro invalido.");
        }

        return 0;
    }

}
