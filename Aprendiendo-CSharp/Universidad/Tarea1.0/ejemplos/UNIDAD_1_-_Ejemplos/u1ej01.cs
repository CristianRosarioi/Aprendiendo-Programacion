// Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «Su nombre completo es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string nombre = "";
        string apellido = "";

        Console.WriteLine("INTRODUZCA LOS SIGUIENTES DATOS\n");
        Console.Write("Nombre  : ");
        nombre = LeerPalabra();
        Console.Write("Apellido: ");
        apellido = LeerPalabra();
        Console.WriteLine($"\n\nSu nombre completo es: {nombre} {apellido}");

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
