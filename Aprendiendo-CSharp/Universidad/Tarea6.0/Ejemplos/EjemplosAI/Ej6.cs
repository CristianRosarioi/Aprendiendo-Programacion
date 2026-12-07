// Sigue duplicarNumero en el programa y observa la salida «Introduzca un numero».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] valor = new int[] { 0 };

        Console.Write("Introduzca un numero: ");
        valor[0] = int.Parse(LeerPalabra());
        Console.WriteLine($"Antes: {valor[0]}");
        duplicarNumero(valor);
        Console.WriteLine($"Despues: {valor[0]}");

        return 0;
    }

    static void duplicarNumero(int[] numero)
    {
        numero[0] = numero[0] * 2;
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
