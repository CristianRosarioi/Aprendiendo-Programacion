// Sigue getSize, print en el programa y observa la salida «Cuantos numeros?».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int cantidad = getSize();

        if (cantidad > 0)
        {
            int[] numeros = create(cantidad);

            mostrar(numeros, cantidad);
        }

        return 0;
    }

    static int getSize()
    {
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

        return cantidad;
    }

    static int[] create(int qty)
    {
        int[] numeros = Array.Empty<int>();

        numeros = new int[qty];

        // El generador de números aleatorios ya se inicializa al arrancar.
        for (int i = 0; i < qty; i++)
        {
            numeros[i] = Random.Shared.Next() % 100 + 1;
        }

        return numeros;
    }

    static void mostrar(int[] nums, int qty)
    {
        Console.WriteLine();

        for (int i = 0; i < qty; i++)
        {
            Console.WriteLine($"{nums[i]}");
        }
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
