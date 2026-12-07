// Práctica tarea2: sigue los argumentos, los valores iniciales y el resultado del código.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        for (int numero = 30; numero <= 300; numero++)
        {
            bool esPrimo = true;
            int divisor = 2;

            while (divisor <= numero / divisor)
            {
                if (numero % divisor == 0)
                {
                    esPrimo = false;

                    break;
                }

                divisor++;
            }

            if (esPrimo)
            {
                Console.Write($"{numero} ");
            }
        }

        Console.WriteLine();

        return 0;
    }

}
