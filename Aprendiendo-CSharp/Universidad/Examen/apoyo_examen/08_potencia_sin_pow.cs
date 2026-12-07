// Enunciado: Calcular base^exponente por multiplicaciones, sin pow. Conceptos: double, int, while, *=, exponentes positivos, cero y negativos. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double baseNumero = 0;

        // Número que se repite como factor.
        int exponente = 0;

        // Indica cuántas veces, y el signo indica si invertir.
        double potencia = 1.0;

        // Multiplicar por 1 no cambia nada; base^0 = 1.
        Console.Write("Base: ");
        baseNumero = double.Parse(LeerPalabra());
        Console.Write("Exponente entero: ");
        exponente = int.Parse(LeerPalabra());

        if ((baseNumero == 0.0) && (exponente < 0))
        {
            Console.WriteLine("No existe: requeriria dividir entre cero.");

            return 0;
        }

        if (exponente >= 0)
        {
            int pendientes = exponente;

            // Copia para conservar el dato original.
            while (pendientes > 0)
            {
                potencia *= baseNumero;

                // Equivale a potencia = potencia * base.
                pendientes--;

                // Restamos una multiplicación pendiente.
            }

            // Con exponente cero no entra: permanece en 1.
        }
        else
        {
            int pendientes = exponente;

            // Evitamos negar el mínimo valor de int.
            double inversa = 1.0 / baseNumero;

            // base no puede ser cero en esta rama.
            while (pendientes < 0)
            {
                potencia *= inversa;

                // Para -3, multiplica 1/base tres veces.
                pendientes++;

                // Se acerca a cero incluso para el mínimo int.
            }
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
