// Sigue mostrarTabla en el programa y observa la salida «Introduzca un numero».
using System;

class Programa
{
    static void mostrarTabla(int numero)
    {
        for (int i = 1; i <= 12; i++)
        {
            Console.WriteLine($"{numero} x {i} = {numero * i}");
        }
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int numero = 0;

        Console.Write("Introduzca un numero: ");
        numero = int.Parse(LeerPalabra());
        mostrarTabla(numero);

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
