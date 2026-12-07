// Enunciado: Calcular cantidad de multiplos de 5 en un intervalo. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int inicio = 0;

        // Primer extremo del intervalo.
        int final = 0;

        // Ultimo extremo del intervalo.
        inicio = 22;

        // Extremo fijo elegido al generar.
        final = 234;

        // Al ser fijos se verifico al generar que inicio < final.
        int divisor = 5;

        // Divisor no nulo elegido al generar.
        int cantidad = 0;

        // Contador: inicia en cero.
        // Se prueba cada entero; las comparaciones de bordes deciden inclusion.
        int actual = inicio;

        // Valor en examen; avanzara uno a uno.
        while (actual <= final)
        {
            // % devuelve el residuo; == comprueba igualdad, = asigna.
            if (actual % divisor == 0)
            {
                cantidad++;

                // Suma una coincidencia al contador.
            }

            // Sin este corte, incrementar final cuando vale INT_MAX desbordaria.
            if (actual == final)
            {
                break;
            }

            actual++;

            // Garantiza progreso hacia el final.
        }

        Console.WriteLine($"Cantidad: {cantidad}");

        return 0;
    }

}
