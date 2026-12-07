// Sigue leePuntuaciones, ordena, calculaPromedio en el programa y observa la salida «Cuantas puntuaciones desea introducir?».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int cantidad = 0;
        double[] puntuaciones = Array.Empty<double>();
        double promedio = 0;

        // Solicitar la cantidad de puntuaciones
        Console.Write("Cuantas puntuaciones desea introducir? ");
        cantidad = int.Parse(LeerPalabra());

        // Validar la cantidad
        while (cantidad <= 0)
        {
            Console.Write("Cantidad invalida. Introduzca otra: ");
            cantidad = int.Parse(LeerPalabra());
        }

        // Crear el arreglo dinamicamente
        puntuaciones = creaArreglo(cantidad);

        // Leer las puntuaciones
        leePuntuaciones(puntuaciones, cantidad);

        // Ordenar las puntuaciones
        ordena(puntuaciones, cantidad);

        // Calcular el promedio
        promedio = calculaPromedio(puntuaciones, cantidad);

        // Mostrar las puntuaciones ordenadas
        Console.WriteLine("\nPUNTUACIONES ORDENADAS");

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"{puntuaciones[i]:g6}");
        }

        // Mostrar el promedio
        Console.WriteLine($"\nPromedio de las puntuaciones: {promedio:F2}");

        // Liberar la memoria dinamica
        // La memoria se libera cuando el arreglo deja de tener referencias.
        puntuaciones = Array.Empty<double>();

        return 0;
    }

    static double[] creaArreglo(int cantidad)
    {
        double[] arreglo = Array.Empty<double>();

        arreglo = new double[cantidad];

        return arreglo;
    }

    static void leePuntuaciones(double[] arreglo, int cantidad)
    {
        for (int i = 0; i < cantidad; i++)
        {
            Console.Write($"Introduzca la puntuacion {i + 1}: ");
            arreglo[i] = double.Parse(LeerPalabra());
        }
    }

    static void ordena(double[] arreglo, int cantidad)
    {
        bool swap = false;
        double temp = 0;

        do
        {
            swap = false;

            for (int i = 0; i < cantidad - 1; i++)
            {
                if (arreglo[i] > arreglo[i + 1])
                {
                    temp = arreglo[i];
                    arreglo[i] = arreglo[i + 1];
                    arreglo[i + 1] = temp;
                    swap = true;
                }
            }
        }
        while (swap);
    }

    static double calculaPromedio(double[] arreglo, int cantidad)
    {
        double suma = 0;
        double promedio = 0;

        for (int i = 0; i < cantidad; i++)
        {
            suma += arreglo[i];
        }

        promedio = suma / cantidad;

        return promedio;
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
