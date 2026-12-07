// Sigue calcularPromedio en el programa y observa la salida «Introduzca la primera nota».
using System;

class Programa
{
    static double calcularPromedio(double n1, double n2, double n3)
    {
        double promedio = 0;

        promedio = (n1 + n2 + n3) / 3.0;

        return promedio;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double nota1 = 0;
        double nota2 = 0;
        double nota3 = 0;
        double promedioFinal = 0;

        Console.Write("Introduzca la primera nota: ");
        nota1 = double.Parse(LeerPalabra());
        Console.Write("Introduzca la segunda nota: ");
        nota2 = double.Parse(LeerPalabra());
        Console.Write("Introduzca la tercera nota: ");
        nota3 = double.Parse(LeerPalabra());

        promedioFinal = calcularPromedio(nota1, nota2, nota3);

        Console.WriteLine($"Promedio final: {promedioFinal:F2}");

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
