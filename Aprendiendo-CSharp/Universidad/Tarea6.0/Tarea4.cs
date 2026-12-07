// Sigue leerNumeros, mostrarArreglo en el programa y observa la salida «Cuantos numeros desea introducir?».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int cantidad = 0;
        int[] numeros = Array.Empty<int>();
        int[] invertido = Array.Empty<int>();

        // Solicitar la cantidad de numeros
        Console.Write("Cuantos numeros desea introducir? ");
        cantidad = int.Parse(LeerPalabra());

        // Validar la cantidad
        while (cantidad <= 0)
        {
            Console.Write("Cantidad invalida. Introduzca otra: ");
            cantidad = int.Parse(LeerPalabra());
        }

        // Crear el arreglo original dinamicamente
        numeros = new int[cantidad];

        // Registrar los numeros
        leerNumeros(numeros, cantidad);

        // Crear la copia invertida
        invertido = invertirArreglo(numeros, cantidad);

        // Mostrar el arreglo original
        Console.WriteLine("\nARREGLO ORIGINAL");
        mostrarArreglo(numeros, cantidad);

        // Mostrar el arreglo invertido
        Console.WriteLine("\nARREGLO INVERTIDO");
        mostrarArreglo(invertido, cantidad);

        // Liberar la memoria dinamica
        // La memoria se libera cuando el arreglo deja de tener referencias.
        // La memoria se libera cuando el arreglo deja de tener referencias.
        numeros = Array.Empty<int>();
        invertido = Array.Empty<int>();

        return 0;
    }

    static void leerNumeros(int[] arreglo, int cantidad)
    {
        for (int i = 0; i < cantidad; i++)
        {
            Console.Write($"Introduzca el numero {i + 1}: ");
            arreglo[i] = int.Parse(LeerPalabra());
        }
    }

    static int[] invertirArreglo(int[] arreglo, int cantidad)
    {
        // Crear un nuevo arreglo dinamico
        int[] nuevo = new int[cantidad];

        // Copiar los elementos en orden inverso
        for (int i = 0; i < cantidad; i++)
        {
            nuevo[i] = arreglo[cantidad - 1 - i];
        }

        // Devolver el puntero al nuevo arreglo
        return nuevo;
    }

    static void mostrarArreglo(int[] arreglo, int cantidad)
    {
        for (int i = 0; i < cantidad; i++)
        {
            Console.Write($"{arreglo[i]} ");
        }

        Console.WriteLine();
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
