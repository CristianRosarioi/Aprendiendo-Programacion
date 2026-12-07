// Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «El area del triangulo es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double baseNumero = 0;
        double altura = 0;
        double areaTriangulo = 0;

        Console.WriteLine("INTRODUZCA LOS SIGUIENTES DATOS\n");
        Console.Write("Base  : ");
        baseNumero = double.Parse(LeerPalabra());
        Console.Write("Altura: ");
        altura = double.Parse(LeerPalabra());

        areaTriangulo = (baseNumero * altura) / 2;

        Console.WriteLine($"\n\nEl area del triangulo es: {areaTriangulo:g6}");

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
