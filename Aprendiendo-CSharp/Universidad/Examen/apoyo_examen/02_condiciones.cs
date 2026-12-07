// Enunciado: Comparar dos enteros y decir si el primero es mayor, menor o igual. Conceptos: if, else if, else; relaciones >, <, ==. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int primero = 0;

        // Número situado a la izquierda de las comparaciones.
        int segundo = 0;

        // Número contra el que se compara el primero.
        Console.Write("Primer entero: ");
        primero = int.Parse(LeerPalabra());
        Console.Write("Segundo entero: ");
        segundo = int.Parse(LeerPalabra());

        // Solo se ejecuta una rama: al cumplirse una, se omiten las demás.
        if (primero > segundo)
        {
            Console.WriteLine("El primero es mayor que el segundo.");
        }
        else if (primero < segundo)
        {
            Console.WriteLine("El primero es menor que el segundo.");
        }
        else
        {
            // Si no es mayor ni menor, necesariamente primero == segundo.
            Console.WriteLine("Son iguales.");
        }

        // == compara valores; = guarda un nuevo valor en una variable.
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
