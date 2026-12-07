// Sigue los datos desde el mensaje «Cuantos dias de venta desea procesar?» hasta «Venta promedio: RD$».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double[] ventas = Array.Empty<double>();
        int indiceVentas = 0;
        double total = 0.0;
        double promedio = 0;

        // Promedio de ventas
        int numDias = 0;
        int contador = 0;

        // Variable contador
        // Lee el numero de dias de ventas
        Console.Write("Cuantos dias de venta desea procesar? ");
        numDias = int.Parse(LeerPalabra());

        // Asigna dinamicamente un arreglo lo suficientemente grande
        // para almacenar la cantidad de ventas
        ventas = new double[numDias];

        // Lee las ventas para cada dia
        contador = 0;

        while (contador < numDias)
        {
            Console.Write($"Dia {(contador + 1)}: ");
            ventas[indiceVentas + contador] = double.Parse(LeerPalabra());

            contador++;
        }

        // Calcula la venta total
        contador = 0;

        while (contador < numDias)
        {
            total += ventas[indiceVentas + contador];

            // total += *(ventas + contador);
            // total += *ventas++;
            contador++;
        }

        // Calcula el promedio
        promedio = total / numDias;

        // Despliega el resultado
        Console.WriteLine($"\n\nVentas totales: RD${total:F2}");
        Console.WriteLine($"Venta promedio: RD${promedio:F2}");

        // Libera la memoria dinamicamente asignada
        // La memoria se libera cuando el arreglo deja de tener referencias.
        ventas = Array.Empty<double>();

        // Hacemos que el puntero ventas apunte a NULL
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
