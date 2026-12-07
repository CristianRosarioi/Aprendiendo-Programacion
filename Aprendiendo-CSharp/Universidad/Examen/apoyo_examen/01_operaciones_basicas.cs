// Enunciado: Leer dos enteros y mostrar suma, resta, producto, cocientes y residuo. Conceptos: int, double, operadores + - * / %, cin, cout, if y división. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int primero = 0;

        // Primer operando, leído antes de hacer las cuentas.
        int segundo = 0;

        // Segundo operando; también será el divisor.
        Console.Write("Primer entero: ");
        primero = int.Parse(LeerPalabra());
        Console.Write("Segundo entero: ");
        segundo = int.Parse(LeerPalabra());
        Console.WriteLine($"Suma: {primero + segundo}");
        Console.WriteLine($"Resta: {primero - segundo}");
        Console.WriteLine($"Producto: {primero * segundo}");

        // == pregunta igualdad; = asignaría un valor. El cero no puede dividir.
        if (segundo != 0)
        {
            Console.WriteLine($"Division entera: {primero / segundo}");

            // Convertir ANTES de / produce un cociente double con decimales.
            double cocienteDecimal = (double)(primero) / segundo;

            Console.WriteLine($"Division decimal: {cocienteDecimal:g6}");

            // % calcula lo que sobra al dividir enteros: 10 % 3 vale 1.
            Console.WriteLine($"Residuo: {primero % segundo}");
        }
        else
        {
            Console.WriteLine("No se puede dividir ni obtener residuo entre cero.");
        }

        // / con dos int trunca la parte decimal: 10 / 3 da 3.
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
