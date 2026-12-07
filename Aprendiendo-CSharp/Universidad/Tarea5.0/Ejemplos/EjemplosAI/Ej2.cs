// Sigue mostrarEdad en el programa y observa la salida «Su edad es».
using System;

class Programa
{
    static void mostrarEdad(int edad)
    {
        Console.WriteLine($"Su edad es: {edad}");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int edadUsuario = 0;

        Console.Write("Introduzca su edad: ");
        edadUsuario = int.Parse(LeerPalabra());
        mostrarEdad(edadUsuario);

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
