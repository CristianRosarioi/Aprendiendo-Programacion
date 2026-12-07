// Sigue los datos desde el mensaje «Soy mayor de edad» hasta «Fin del programa».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int edad = 13;

        if (edad >= 18)
        {
            Console.WriteLine("Soy mayor de edad.");
        }

        Console.WriteLine("Fin del programa.");

        return 0;
    }

}
