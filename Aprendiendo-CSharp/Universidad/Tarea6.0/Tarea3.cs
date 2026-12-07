// Sigue leerNumeros, calcularModa en el programa y observa la salida «Cuantos numeros desea introducir?».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int cantidad = 0;
        int moda = 0;
        int[] numeros = Array.Empty<int>();

        // Solicitar la cantidad de numeros
        Console.Write("Cuantos numeros desea introducir? ");
        cantidad = int.Parse(LeerPalabra());

        // Validar la cantidad
        while (cantidad <= 0)
        {
            Console.Write("Cantidad invalida. Introduzca otra: ");
            cantidad = int.Parse(LeerPalabra());
        }

        // Crear el arreglo dinamico
        numeros = new int[cantidad];

        // Llamar a la funcion para registrar los numeros
        leerNumeros(numeros, cantidad);

        // Calcular la moda
        moda = calcularModa(numeros, cantidad);

        // Mostrar los numeros introducidos
        Console.WriteLine("\nNUMEROS INTRODUCIDOS");

        for (int i = 0; i < cantidad; i++)
        {
            Console.Write($"{numeros[i]} ");
        }

        Console.WriteLine();

        // Mostrar el resultado
        if (moda == -1)
        {
            Console.WriteLine("\nEl arreglo no tiene moda.");
        }
        else
        {
            Console.WriteLine($"\nLa moda del arreglo es: {moda}");
        }

        // Liberar la memoria dinamica
        // La memoria se libera cuando el arreglo deja de tener referencias.
        numeros = Array.Empty<int>();

        return 0;
    }

    static void leerNumeros(int[] arreglo, int cantidad)
    {
        for (int i = 0; i < cantidad; i++)
        {
            Console.Write($"Introduzca el numero {i + 1}: ");
            arreglo[i] = int.Parse(LeerPalabra());

            // Validar que el numero sea positivo
            while (arreglo[i] <= 0)
            {
                Console.Write("Numero invalido. Introduzca uno positivo: ");
                arreglo[i] = int.Parse(LeerPalabra());
            }
        }
    }

    static int calcularModa(int[] arreglo, int cantidad)
    {
        int moda = -1;
        int mayorFrecuencia = 1;
        int frecuencia = 0;

        // Recorrer cada numero del arreglo
        for (int i = 0; i < cantidad; i++)
        {
            frecuencia = 0;

            // Comparar el numero actual con todos los demas
            for (int j = 0; j < cantidad; j++)
            {
                if (arreglo[i] == arreglo[j])
                {
                    frecuencia++;
                }
            }

            // Actualizar la moda si encontramos
            // un numero con mayor frecuencia
            if (frecuencia > mayorFrecuencia)
            {
                mayorFrecuencia = frecuencia;
                moda = arreglo[i];
            }
        }

        return moda;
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
