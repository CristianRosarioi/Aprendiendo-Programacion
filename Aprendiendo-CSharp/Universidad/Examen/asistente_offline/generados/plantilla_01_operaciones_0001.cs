// Enunciado: Leer dos enteros y hacer operaciones basicas. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int primero = 0;
        int segundo = 0;

        // Operandos leidos por teclado.
        Console.Write("Dos enteros: ");
        primero = int.Parse(LeerPalabra());
        segundo = int.Parse(LeerPalabra());
        Console.WriteLine($"Suma: {primero + segundo}");
        Console.WriteLine($"Resta: {primero - segundo}");
        Console.WriteLine($"Producto: {primero * segundo}");

        // == compara; = asigna. Evitamos / y % cuando el divisor es cero.
        if (segundo == 0)
        {
            Console.WriteLine("No se puede dividir entre cero.");
        }
        else
        {
            Console.WriteLine($"Division entera: {primero / segundo}");
            Console.WriteLine($"Division decimal: {(double)(primero) / segundo:g6}");
            Console.WriteLine($"Residuo: {primero % segundo}");
        }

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
