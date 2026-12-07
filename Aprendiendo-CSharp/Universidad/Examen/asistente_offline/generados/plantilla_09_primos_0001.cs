// Enunciado: Mostrar numeros primos en el intervalo elegido. 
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

        Console.Write("Primos: ");

        int actual = inicio;

        while (actual <= final)
        {
            if ((true) && (actual >= 2))
            {
                int divisores = 0;

                // Se reinicia por cada candidato.
                // Basta buscar entre 2 y actual/2: no hay otros divisores propios.
                for (int posible = 2; posible <= actual / 2; posible++)
                {
                    if (actual % posible == 0)
                    {
                        divisores++;
                    }
                }

                if (divisores == 0)
                {
                    Console.Write($"{actual} ");
                }
            }

            if (actual == final)
            {
                break;
            }

            // Evita desbordar al avanzar.
            actual++;
        }

        Console.WriteLine();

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
