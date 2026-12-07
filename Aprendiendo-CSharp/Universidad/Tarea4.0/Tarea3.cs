// Sigue los datos desde el mensaje «DATOS DEL MONO» hasta «Mayor cantidad ingerida por un mono en un dia».
using System;
using System.Linq;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int MONOS = 3;
        const int DIAS = 7;
        double[][] comida = Enumerable.Range(0, MONOS).Select(_ => new double[DIAS]).ToArray();
        double totalComida = 0;
        double promedioDiario = 0;
        double menor = 0;
        double mayor = 0;
        int mono = 0;
        int dia = 0;

        // Capturar los datos de los tres monos.
        mono = 0;

        while (mono < MONOS)
        {
            Console.WriteLine($"\nDATOS DEL MONO {mono + 1}");

            dia = 0;

            while (dia < DIAS)
            {
                Console.Write($"Libras de comida del dia {dia + 1}: ");
                comida[mono][dia] = double.Parse(LeerPalabra());

                while (comida[mono][dia] < 0)
                {
                    Console.WriteLine("La cantidad no puede ser negativa.");
                    Console.Write("Ingrese nuevamente las libras: ");
                    comida[mono][dia] = double.Parse(LeerPalabra());
                }

                dia++;
            }

            mono++;
        }

        // Tomar el primer dato como referencia.
        menor = comida[0][0];
        mayor = comida[0][0];

        // Procesar las 21 cantidades almacenadas.
        mono = 0;

        while (mono < MONOS)
        {
            dia = 0;

            while (dia < DIAS)
            {
                totalComida += comida[mono][dia];

                if (comida[mono][dia] < menor)
                {
                    menor = comida[mono][dia];
                }

                if (comida[mono][dia] > mayor)
                {
                    mayor = comida[mono][dia];
                }

                dia++;
            }

            mono++;
        }

        // Promedio por dia de los tres monos juntos.
        promedioDiario = totalComida / DIAS;

        Console.WriteLine("\nREPORTE DE ALIMENTACION");
        Console.WriteLine($"Promedio diario de los tres monos juntos: {promedioDiario:F2} libras");
        Console.WriteLine($"Menor cantidad ingerida por un mono en un dia: {menor:F2} libras");
        Console.WriteLine($"Mayor cantidad ingerida por un mono en un dia: {mayor:F2} libras");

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
