// Sigue leeVentas, totalVentas en el programa y observa la salida «Las ventas totales del ano so».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int CANTIDAD = 4;
        double[] ventas = new double[CANTIDAD];

        leeVentas(ventas, CANTIDAD);
        Console.WriteLine($"Las ventas totales del ano son: {totalVentas(ventas, CANTIDAD):F2}");

        return 0;
    }

    static void leeVentas(double[] arr, int size)
    {
        int indiceArr = 0;

        for (int i = 0; i < size; i++)
        {
            Console.Write($"Entre las ventas para el Q{(i + 1)}: ");
            arr[indiceArr + i] = double.Parse(LeerPalabra());

            // cin << *arr++;
        }
    }

    static double totalVentas(double[] arr, int size)
    {
        int indiceArr = 0;
        double sumaAcumulada = 0.0;

        for (int i = 0; i < size; i++)
        {
            sumaAcumulada += arr[indiceArr];
            indiceArr++;
        }

        return sumaAcumulada;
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
