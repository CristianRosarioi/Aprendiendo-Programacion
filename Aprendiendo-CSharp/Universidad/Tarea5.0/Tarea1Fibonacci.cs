// Sucesion de Fibonacci
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        long terminoBuscado = 0;
        long cantidad = 0;

        Console.Write("Ingrese el termino de Fibonacci: ");
        terminoBuscado = long.Parse(LeerPalabra());

        // Validar que el termino sea positivo
        while (terminoBuscado <= 0)
        {
            Console.Write("El termino debe ser mayor que cero: ");
            terminoBuscado = long.Parse(LeerPalabra());
        }

        // Llamar la funcion y guardar el resultado
        cantidad = fibonacci(terminoBuscado);

        Console.WriteLine($"Cantidad: {cantidad}");

        return 0;
    }

    static long fibonacci(long n)
    {
        long anterior = 0;
        long actual = 1;
        long siguiente = 0;

        if (n == 1)
        {
            return anterior;
        }

        if (n == 2)
        {
            return actual;
        }

        for (long i = 3; i <= n; i++)
        {
            siguiente = anterior + actual;
            anterior = actual;
            actual = siguiente;
        }

        return actual;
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
