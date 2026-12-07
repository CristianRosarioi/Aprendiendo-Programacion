// Escriba un programa que lea dos números: double base y int exponente. El programa debe calcular la potencia de base elevado a exponente, considere además que el exponente puede ser negativo. Si exponente < 0; entonces potencia = 1 / base elevado al exponente positivo. La idea es no usar la función pow de la librería <cmath>, el objetivo es escribir un algoritmo que calcule la potencia.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double baseNumero = 0;
        int exponente = 0;

        Console.Write("Ingrese la base: ");
        baseNumero = double.Parse(LeerPalabra());
        Console.Write("Ingrese el exponente: ");
        exponente = int.Parse(LeerPalabra());

        if ((baseNumero == 0) && (exponente < 0))
        {
            Console.WriteLine("No se puede dividir entre cero.");

            return 0;
        }

        double potencia = 1;
        long repeticiones = exponente;

        if (repeticiones < 0)
        {
            repeticiones = -repeticiones;
        }

        for (long i = 0; i < repeticiones; i++)
        {
            potencia *= baseNumero;
        }

        if (exponente < 0)
        {
            potencia = 1 / potencia;
        }

        Console.WriteLine($"Resultado: {potencia:g6}");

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
