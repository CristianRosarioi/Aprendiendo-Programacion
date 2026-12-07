// Sigue los datos desde el mensaje «Ingrese el primer numero» hasta «El promedio es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double num1 = 0;
        double num2 = 0;
        double num3 = 0;
        double promedio = 0;

        Console.Write("Ingrese el primer numero: ");
        num1 = double.Parse(LeerPalabra());
        Console.Write("Ingrese el segundo numero: ");
        num2 = double.Parse(LeerPalabra());
        Console.Write("Ingrese el tercer numero: ");
        num3 = double.Parse(LeerPalabra());

        promedio = (num1 + num2 + num3) / 3;

        Console.WriteLine($"El promedio es: {promedio:g6}");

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
