// Sigue los datos desde el mensaje «Cantidad de elementos».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int cantidad = 0;
        int[] arreglo = Array.Empty<int>();

        Console.Write("Cantidad de elementos: ");
        cantidad = int.Parse(LeerPalabra());

        arreglo = new int[cantidad];

        // inicializar cada elemento
        for (int i = 0; i < cantidad; i++)
        {
            arreglo[i] = 0;
        }

        // arreglo[i] = 0;
        // imprimir el arreglo
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"[{i}]: {arreglo[i]}");
        }

        // La memoria se libera cuando el arreglo deja de tener referencias.
        arreglo = Array.Empty<int>();

        // arreglo = NULL;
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
