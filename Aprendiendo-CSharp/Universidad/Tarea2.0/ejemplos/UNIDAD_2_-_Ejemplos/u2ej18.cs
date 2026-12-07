// Sigue los datos desde el mensaje «Contador» hasta «Fin del programa».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int contador = 0;
        const int LIMITE = 20;

        contador++;

        while (contador <= LIMITE)
        {
            if (contador % 3 == 0)
            {
                contador++;

                continue;
            }

            Console.WriteLine($"Contador: {contador}");

            contador++;
        }

        Console.WriteLine("Fin del programa.");

        return 0;
    }

}
