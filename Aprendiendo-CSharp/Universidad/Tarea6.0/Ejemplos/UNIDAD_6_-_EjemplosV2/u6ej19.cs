// Sigue los datos desde el mensaje «Cuantos numeros?».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numeros = Array.Empty<int>();
        int cantidad = 0;

        do
        {
            Console.Write("Cuantos numeros? ");
            cantidad = int.Parse(LeerPalabra());

            if (cantidad == 0)
            {
                break;
            }
        }
        while (cantidad < 0);

        numeros = new int[cantidad];

        // El generador de números aleatorios ya se inicializa al arrancar.
        for (int i = 0; i < cantidad; i++)
        {
            numeros[i] = Random.Shared.Next() % 100 + 1;
        }

        Console.WriteLine();

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"{numeros[i]}");
        }

        // La memoria se libera cuando el arreglo deja de tener referencias.
        numeros = Array.Empty<int>();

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
