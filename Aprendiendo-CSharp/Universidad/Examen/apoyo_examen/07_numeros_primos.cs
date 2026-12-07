// Enunciado: Mostrar todos los números primos desde 30 hasta 300. Conceptos: ciclos for anidados, %, divisibilidad, contador de divisores. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        for (int numero = 30; numero <= 300; numero++)
        {
            int divisores = 0;

            // Se reinicia para cada nuevo candidato.
            for (int posible = 1; posible <= numero; posible++)
            {
                // % devuelve el residuo; == 0 comprueba división exacta.
                if (numero % posible == 0)
                {
                    divisores++;

                    // Cada divisor exacto aumenta el conteo.
                }
            }

            // Después de examinar el propio número, ya están todos.
            if (divisores == 2)
            {
                // 1 y el propio número: definición de primo.
                Console.Write($"{numero} ");
            }
        }

        // El último candidato es 300; después termina el for.
        Console.WriteLine();

        return 0;
    }

}
