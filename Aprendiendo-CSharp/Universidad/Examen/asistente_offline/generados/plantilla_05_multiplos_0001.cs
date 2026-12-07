// Enunciado: Calcular promedio de multiplos de 7 en un intervalo. 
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
        Console.Write("Inicio y final: ");
        inicio = int.Parse(LeerPalabra());
        final = int.Parse(LeerPalabra());

        // Se repite mientras inicio >= final: la igualdad tambien es invalida.
        while (inicio >= final)
        {
            Console.Write("Intervalo invalido. Inicio y final otra vez: ");
            inicio = int.Parse(LeerPalabra());
            final = int.Parse(LeerPalabra());
        }

        int divisor = 7;

        // Divisor no nulo elegido al generar.
        int suma = 0;

        // Acumulador: inicia en cero.
        int cantidad = 0;

        // Contador: inicia en cero.
        // Se prueba cada entero; las comparaciones de bordes deciden inclusion.
        int actual = inicio;

        // Valor en examen; avanzara uno a uno.
        while (actual <= final)
        {
            // % devuelve el residuo; == comprueba igualdad, = asigna.
            if ((true) && (actual % divisor == 0))
            {
                suma += actual;

                // Suma el valor seleccionado.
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

        if (cantidad == 0)
        {
            Console.WriteLine("No hay elementos; no existe promedio.");
        }
        else
        {
            // Convertir ANTES de dividir conserva la parte decimal.
            double promedio = (double)(suma) / cantidad;

            Console.WriteLine($"Promedio: {promedio:g6}");
        }

        return 0;
    }

    static string LeerPalabra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        if (Console.In.Peek() < 0)
            throw new System.IO.EndOfStreamException();

        string palabra = "";

        while (Console.In.Peek() >= 0 && !char.IsWhiteSpace((char)Console.In.Peek()))
            palabra += (char)Console.Read();

        return palabra;
    }

}
