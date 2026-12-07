// Sigue leeArreglo, imprimeArreglo en el programa y observa la salida «Entre cuatro numeros enteros positivos».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int SIZE = 4;
        int[] numeros = new int[SIZE];

        leeArreglo(numeros, SIZE);

        int[] newArr1 = Array.Empty<int>();
        int[] newArr2 = Array.Empty<int>();
        int[] newArr3 = Array.Empty<int>();
        int[] newArr4 = Array.Empty<int>();

        newArr1 = creaArreglo(numeros[0]);
        newArr2 = creaArreglo(numeros[1]);
        newArr3 = creaArreglo(numeros[2]);
        newArr4 = creaArreglo(numeros[3]);

        imprimeArreglo(newArr1, numeros[0]);
        imprimeArreglo(newArr2, numeros[1]);
        imprimeArreglo(newArr3, numeros[2]);
        imprimeArreglo(newArr4, numeros[3]);

        // La memoria se libera cuando el arreglo deja de tener referencias.
        // La memoria se libera cuando el arreglo deja de tener referencias.
        // La memoria se libera cuando el arreglo deja de tener referencias.
        // La memoria se libera cuando el arreglo deja de tener referencias.
        newArr1 = Array.Empty<int>();
        newArr2 = Array.Empty<int>();
        newArr3 = Array.Empty<int>();
        newArr4 = Array.Empty<int>();

        return 0;
    }

    static void leeArreglo(int[] arr, int size)
    {
        Console.Write("Entre cuatro numeros enteros positivos.\n\n");

        for (int contador = 0; contador < size; contador++)
        {
            do
            {
                Console.Write($"Entre el elemento {(contador + 1)}: ");
                arr[contador] = int.Parse(LeerPalabra());
            }
            while (arr[contador] <= 0);
        }
    }

    static void imprimeArreglo(int[] arr, int size)
    {
        Console.Write($"\n\nArreglo de <{size}> elementos:\n ");

        for (int contador = 0; contador < size; contador++)
        {
            Console.Write($"{arr[contador]}   ");
        }
    }

    static int[] creaArreglo(int size)
    {
        int[] arr = Array.Empty<int>();

        // Arreglo para almacenar los numeros
        // Retorna NULL si size es cero o negativo
        if (size <= 0)
        {
            return null;
        }

        // Asigna dinamicamente el arreglo
        arr = new int[size];

        if (arr != null)
        {
            // Coloca la semilla para la generacion aleatoria
            // de los numeros
            // El generador de números aleatorios ya se inicializa al arrancar.
            // Poblar el arreglo con numeros aleatorios
            for (int contador = 0; contador < size; contador++)
            {
                arr[contador] = 1 + Random.Shared.Next() % size;
            }
        }

        // retorna el puntero
        return arr;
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
