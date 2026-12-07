// Sigue los datos desde el mensaje «Nombre».
using System;

class Programa
{
    class Perro
    {
        public string nombre = "";
        public int edad = 0;
        public string raza = "";
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Perro miPerro = new();

        Console.Write("Nombre : ");
        miPerro.nombre = (Console.ReadLine() ?? "");
        Console.Write("Edad   : ");
        miPerro.edad = int.Parse(LeerPalabra());
        Console.Read();
        Console.Write("Raza   : ");
        miPerro.raza = (Console.ReadLine() ?? "");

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
