// Sigue los datos desde el mensaje «Cantidad de comida del dia» hasta «Mayor cantidad de comida».
using System;
using System.Linq;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double[][] comida = Enumerable.Range(0, 3).Select(_ => new double[7]).ToArray();
        double total = 0;
        double menor = 0;
        double mayor = 0;

        for (int mono = 0; mono < 3; mono++)
        {
            Console.WriteLine($"\nMONO {mono + 1}");

            for (int dia = 0; dia < 7; dia++)
            {
                do
                {
                    Console.Write($"Cantidad de comida del dia {dia + 1}: ");
                    comida[mono][dia] = double.Parse(LeerPalabra());

                    if (comida[mono][dia] < 0)
                    {
                        Console.WriteLine("La cantidad no puede ser negativa.");
                    }
                }
                while (comida[mono][dia] < 0);

                total = total + comida[mono][dia];

                if ((mono == 0) && (dia == 0))
                {
                    menor = comida[mono][dia];
                    mayor = comida[mono][dia];
                }
                else
                {
                    if (comida[mono][dia] < menor)
                    {
                        menor = comida[mono][dia];
                    }

                    if (comida[mono][dia] > mayor)
                    {
                        mayor = comida[mono][dia];
                    }
                }
            }
        }

        Console.WriteLine("\nREPORTE SEMANAL");
        Console.WriteLine($"Promedio diario de los tres monos: {total / 7:g6} libras");
        Console.WriteLine($"Menor cantidad de comida: {menor:g6} libras");
        Console.WriteLine($"Mayor cantidad de comida: {mayor:g6} libras");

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
