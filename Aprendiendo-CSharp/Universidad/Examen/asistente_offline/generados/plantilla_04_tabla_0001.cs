// Enunciado: Mostrar la tabla de multiplicar del 1 al 10. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int numero = 0;

        // Numero elegido al ejecutar.
        Console.Write("Numero: ");
        numero = int.Parse(LeerPalabra());

        // Inicio 1; <= incluye 10; ++ aumenta el factor en uno.
        for (int factor = 1; factor <= 10; factor++)
        {
            Console.WriteLine($"{numero} x {factor} = {numero * factor}");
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
