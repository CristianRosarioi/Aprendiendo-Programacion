// Sigue calcularPromedio en el programa y observa la salida «Cuantos estudiantes desea registrar?».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int cantidad = 0;
        double promedio = 0;
        double[] notas = Array.Empty<double>();

        Console.Write("Cuantos estudiantes desea registrar? ");
        cantidad = int.Parse(LeerPalabra());

        while (cantidad <= 0)
        {
            Console.Write("Cantidad invalida: ");
            cantidad = int.Parse(LeerPalabra());
        }

        // Crear arreglo dinamico
        notas = new double[cantidad];

        // Registrar las notas
        for (int i = 0; i < cantidad; i++)
        {
            Console.Write($"Introduzca la nota {i + 1}: ");
            notas[i] = double.Parse(LeerPalabra());
        }

        // Calcular el promedio con una funcion
        promedio = calcularPromedio(notas, cantidad);

        Console.WriteLine($"\nPromedio general: {promedio:F2}");

        // Liberar memoria
        // La memoria se libera cuando el arreglo deja de tener referencias.
        notas = Array.Empty<double>();

        return 0;
    }

    static double calcularPromedio(double[] notas, int cantidad)
    {
        double suma = 0;

        for (int i = 0; i < cantidad; i++)
        {
            suma += notas[i];
        }

        return suma / cantidad;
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
