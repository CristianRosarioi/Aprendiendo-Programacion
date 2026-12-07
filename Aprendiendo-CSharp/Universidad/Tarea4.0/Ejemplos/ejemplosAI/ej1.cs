// Sigue los datos desde el mensaje «Ingrese la nota» hasta «Promedio».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int TAMANO = 4;
        double[] notas = new double[TAMANO];
        double suma = 0;
        int i = 0;

        i = 0;

        while (i < TAMANO)
        {
            Console.Write($"Ingrese la nota {i + 1}: ");
            notas[i] = double.Parse(LeerPalabra());

            i++;
        }

        Console.WriteLine("\nNotas ingresadas:");

        i = 0;

        while (i < TAMANO)
        {
            Console.WriteLine($"{notas[i]:g6}");

            suma += notas[i];
            i++;
        }

        Console.WriteLine($"Promedio: {suma / TAMANO:g6}");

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
