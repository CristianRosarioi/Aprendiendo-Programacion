// Sigue los datos desde el mensaje «Valor de fila» hasta «| Suma».
using System;
using System.Linq;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int FILAS = 2;
        const int COLUMNAS = 3;
        double[][] tabla = Enumerable.Range(0, FILAS).Select(_ => new double[COLUMNAS]).ToArray();
        double sumaFila = 0;
        int fila = 0;
        int columna = 0;

        fila = 0;

        while (fila < FILAS)
        {
            columna = 0;

            while (columna < COLUMNAS)
            {
                Console.Write($"Valor de fila {fila + 1}, columna {columna + 1}: ");
                tabla[fila][columna] = double.Parse(LeerPalabra());

                columna++;
            }

            fila++;
        }

        Console.WriteLine("\nTabla y suma de cada fila:");

        fila = 0;

        while (fila < FILAS)
        {
            sumaFila = 0;
            columna = 0;

            while (columna < COLUMNAS)
            {
                Console.Write($"{tabla[fila][columna]:g6} ");

                sumaFila += tabla[fila][columna];
                columna++;
            }

            Console.WriteLine($"| Suma: {sumaFila:g6}");

            fila++;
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
