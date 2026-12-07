// Sigue notaValida en el programa y observa la salida «Introduzca una nota de 0 a 100».
using System;

class Programa
{
    static bool notaValida(double nota)
    {
        if ((nota >= 0) && (nota <= 100))
        {
            return true;
        }

        return false;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double nota = 0;

        Console.Write("Introduzca una nota de 0 a 100: ");
        nota = double.Parse(LeerPalabra());

        while (!(notaValida(nota)))
        {
            Console.Write("Nota invalida. Intente otra vez: ");
            nota = double.Parse(LeerPalabra());
        }

        Console.WriteLine("La nota introducida es valida.");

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
