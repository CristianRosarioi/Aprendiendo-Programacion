// Sigue los datos desde el mensaje «ingrese el prime numero» hasta «el residuo es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int num1 = 0;
        int num2 = 0;

        Console.Write("ingrese el prime numero: ");
        num1 = int.Parse(LeerPalabra());
        Console.Write("ingrese el sefundo numero: ");
        num2 = int.Parse(LeerPalabra());
        Console.WriteLine($"la suma es: {num1 + num2}");
        Console.WriteLine($"la resta es:{num1 - num2}");
        Console.WriteLine($"la multiplicacion es:{num1 * num2}");
        Console.WriteLine($"la division es:{num1 / num2}");
        Console.WriteLine($"el residuo es:{num1 % num2}");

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
