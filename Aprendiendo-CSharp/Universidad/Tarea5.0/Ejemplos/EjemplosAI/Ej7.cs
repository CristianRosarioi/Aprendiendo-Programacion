// Sigue calcularPromedio en el programa y observa la salida «Introduzca la nota».
using System;
using System.Collections.Generic;
using System.Linq;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<double> notas = Enumerable.Repeat((double)(0), 5).ToList();
        double promedio = 0;

        for (int i = 0; i < notas.Count; i++)
        {
            Console.Write($"Introduzca la nota {i + 1}: ");
            notas[i] = double.Parse(LeerPalabra());
        }

        promedio = calcularPromedio(notas);

        Console.WriteLine($"El promedio es: {promedio:g6}");

        return 0;
    }

    static double calcularPromedio(List<double> notas)
    {
        double suma = 0;

        for (int i = 0; i < notas.Count; i++)
        {
            suma += notas[i];
        }

        return suma / notas.Count;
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
