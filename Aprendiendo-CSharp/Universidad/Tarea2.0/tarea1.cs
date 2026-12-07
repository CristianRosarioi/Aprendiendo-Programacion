// Sigue los datos desde el mensaje «Ingrese el numero desde» hasta «No hay multiplos de 7 en ese intervalo».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int numDesde = 0;
        int numHasta = 0;

        Console.Write("Ingrese el numero desde: ");
        numDesde = int.Parse(LeerPalabra());
        Console.Write("Ingrese el numero hasta: ");
        numHasta = int.Parse(LeerPalabra());

        while (numDesde >= numHasta)
        {
            Console.WriteLine("El primer numero debe ser menor que el segundo.");
            Console.Write("Ingrese el numero desde: ");
            numDesde = int.Parse(LeerPalabra());
            Console.Write("Ingrese el numero hasta: ");
            numHasta = int.Parse(LeerPalabra());
        }

        double suma = 0;
        long cantidad = 0;
        long numero = numDesde;

        while (numero <= numHasta)
        {
            if (numero % 7 == 0)
            {
                suma += numero;
                cantidad++;
            }

            numero++;
        }

        if (cantidad > 0)
        {
            Console.WriteLine($"Promedio: {suma / cantidad:g6}");
        }
        else
        {
            Console.WriteLine("No hay multiplos de 7 en ese intervalo.");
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
