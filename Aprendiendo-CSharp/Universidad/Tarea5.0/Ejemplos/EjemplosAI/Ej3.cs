// Sigue sumar en el programa y observa la salida «Primer numero».
using System;

class Programa
{
    static int sumar(int a, int b)
    {
        int resultado = 0;

        resultado = a + b;

        return resultado;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int numero1 = 0;
        int numero2 = 0;
        int total = 0;

        Console.Write("Primer numero: ");
        numero1 = int.Parse(LeerPalabra());
        Console.Write("Segundo numero: ");
        numero2 = int.Parse(LeerPalabra());

        total = sumar(numero1, numero2);

        Console.WriteLine($"La suma es: {total}");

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
