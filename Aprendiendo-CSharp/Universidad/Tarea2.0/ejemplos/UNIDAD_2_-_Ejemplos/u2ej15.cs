// Sigue los datos desde el mensaje «Entre un numero >= cero» hasta «El factorial de».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int numero = 0;
        long factorial = 1;

        do
        {
            Console.Write("Entre un numero >= cero: ");
            numero = int.Parse(LeerPalabra());
        }
        while (numero < 0);

        for (int cnt = 1; cnt <= numero; cnt++)
        {
            factorial *= cnt;
        }

        Console.WriteLine($"El factorial de {numero} es: {factorial}");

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
