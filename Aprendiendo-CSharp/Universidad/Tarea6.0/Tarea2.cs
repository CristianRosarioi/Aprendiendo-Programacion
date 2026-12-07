// Sigue mostrarArreglo en el programa y observa la salida «Introduzca el tamano del arreglo».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int tamanoActual = 0;
        int nuevoTamano = 0;
        int[] numeros = Array.Empty<int>();
        int[] nuevoArreglo = Array.Empty<int>();

        // Solicitar el tamaño del arreglo original
        Console.Write("Introduzca el tamano del arreglo: ");
        tamanoActual = int.Parse(LeerPalabra());

        // Validar el tamaño
        while (tamanoActual <= 0)
        {
            Console.Write("Tamano invalido. Introduzca otro: ");
            tamanoActual = int.Parse(LeerPalabra());
        }

        // Crear el arreglo original
        numeros = new int[tamanoActual];

        // Registrar los valores
        for (int i = 0; i < tamanoActual; i++)
        {
            Console.Write($"Introduzca el numero {i + 1}: ");
            numeros[i] = int.Parse(LeerPalabra());
        }

        // Mostrar el arreglo original
        Console.WriteLine("\nARREGLO ORIGINAL");
        mostrarArreglo(numeros, tamanoActual);

        // Solicitar el nuevo tamaño
        Console.Write("\nIntroduzca el nuevo tamano del arreglo: ");
        nuevoTamano = int.Parse(LeerPalabra());

        // Validar el nuevo tamaño
        while (nuevoTamano <= 0)
        {
            Console.Write("Tamano invalido. Introduzca otro: ");
            nuevoTamano = int.Parse(LeerPalabra());
        }

        // Llamar a la funcion para redimensionar
        nuevoArreglo = redimensionarArreglo(numeros, tamanoActual, nuevoTamano);

        // Mostrar el nuevo arreglo
        Console.WriteLine("\nARREGLO REDIMENSIONADO");
        mostrarArreglo(nuevoArreglo, nuevoTamano);

        // Liberar la memoria de los dos arreglos
        // La memoria se libera cuando el arreglo deja de tener referencias.
        // La memoria se libera cuando el arreglo deja de tener referencias.
        numeros = Array.Empty<int>();
        nuevoArreglo = Array.Empty<int>();

        return 0;
    }

    static int[] redimensionarArreglo(int[] arreglo, int tamanoActual, int nuevoTamano)
    {
        // Crear un nuevo arreglo dinamico
        int[] nuevo = new int[nuevoTamano];

        // Inicializar todas las posiciones en cero
        for (int i = 0; i < nuevoTamano; i++)
        {
            nuevo[i] = 0;
        }

        // Determinar cuantos elementos podemos copiar
        int cantidadCopiar = 0;

        if (nuevoTamano < tamanoActual)
        {
            cantidadCopiar = nuevoTamano;
        }
        else
        {
            cantidadCopiar = tamanoActual;
        }

        // Copiar los elementos del arreglo original
        for (int i = 0; i < cantidadCopiar; i++)
        {
            nuevo[i] = arreglo[i];
        }

        // Devolver el puntero al nuevo arreglo
        return nuevo;
    }

    static void mostrarArreglo(int[] arreglo, int tamano)
    {
        for (int i = 0; i < tamano; i++)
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
