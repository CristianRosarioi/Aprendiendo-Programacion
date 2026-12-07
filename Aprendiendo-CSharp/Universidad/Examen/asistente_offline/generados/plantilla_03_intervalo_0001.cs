// Enunciado: Solicitar un intervalo con inicio estrictamente menor al final. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int inicio = 0;
        int final = 0;

        // Dos extremos leidos por teclado.
        Console.Write("Inicio y final: ");
        inicio = int.Parse(LeerPalabra());
        final = int.Parse(LeerPalabra());

        while (inicio >= final)
        {
            // Igualdad e inversion son invalidas.
            Console.Write("Intervalo invalido. Escriba ambos otra vez: ");
            inicio = int.Parse(LeerPalabra());
            final = int.Parse(LeerPalabra());

            // El ciclo termina cuando inicio < final.
        }

        Console.WriteLine($"Intervalo valido: {inicio} {final}");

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
