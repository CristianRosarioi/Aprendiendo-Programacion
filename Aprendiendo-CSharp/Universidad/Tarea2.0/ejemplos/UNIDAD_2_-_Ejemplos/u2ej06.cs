// Sigue los datos desde el mensaje «Entre un numero» hasta «Negativo o Cero».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int numero = 0;

        Console.Write("Entre un numero: ");
        numero = int.Parse(LeerPalabra());

        if (numero > 0)
        {
            Console.Write("Positivo");
        }
        else
        {
            Console.Write("Negativo o Cero");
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
