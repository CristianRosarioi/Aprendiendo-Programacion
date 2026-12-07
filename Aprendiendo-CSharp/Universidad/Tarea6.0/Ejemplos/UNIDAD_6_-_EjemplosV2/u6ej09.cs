// Sigue imprimeArreglo en el programa y observa la salida «Aqui esta el contenido de los arreglos originales».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        // Define constantes para el tamano de cada arreglo a duplicar
        const int SIZE1 = 5;
        const int SIZE2 = 7;
        const int SIZE3 = 10;

        // Define tres arreglos de tamanos diferentes
        int[] array1 = { 100, 200, 300, 400, 500 };
        int[] array2 = { 10, 20, 30, 40, 50, 60, 70 };
        int[] array3 = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        // Define tres punteros para poder recibir los arreglos duplicados
        int[] dup1 = Array.Empty<int>();
        int[] dup2 = Array.Empty<int>();
        int[] dup3 = Array.Empty<int>();

        // Duplica los arreglos
        dup1 = duplicaArreglo(array1, SIZE1);
        dup2 = duplicaArreglo(array2, SIZE2);
        dup3 = duplicaArreglo(array3, SIZE3);

        // Despliega los arreglos originales
        Console.Write("Aqui esta el contenido de los arreglos originales:\n");
        imprimeArreglo(array1, SIZE1);
        imprimeArreglo(array2, SIZE2);
        imprimeArreglo(array3, SIZE3);

        // Despliega los nuevos arreglos
        Console.Write("\nAqui esta el contenido de los nuevos arreglos:\n");
        imprimeArreglo(dup1, SIZE1);
        imprimeArreglo(dup2, SIZE2);
        imprimeArreglo(dup3, SIZE3);

        // Libera la memoria dinamicamente asignada
        // La memoria se libera cuando el arreglo deja de tener referencias.
        // La memoria se libera cuando el arreglo deja de tener referencias.
        // La memoria se libera cuando el arreglo deja de tener referencias.
        dup1 = Array.Empty<int>();
        dup2 = Array.Empty<int>();
        dup3 = Array.Empty<int>();

        return 0;
    }

    static int[] duplicaArreglo(int[] arr, int size)
    {
        int indiceArr = 0;
        int[] newArray = Array.Empty<int>();
        int indiceNewArray = 0;

        // Valida el tamano del arreglo.  Si es cero o negativo retorna null
        if (size <= 0)
        {
            return null;
        }

        // Asigna de forma dinamica el nuevo arreglo
        newArray = new int[size];

        // Copia el contenido del arreglo argumento al nuevo arreglo
        for (int index = 0; index < size; index++)
        {
            newArray[indiceNewArray + index] = arr[indiceArr + index];
        }

        // *newArray++ = *arr++;
        // Retorna el puntero que apunta al nuevo arreglo
        return newArray;
    }

    static void imprimeArreglo(int[] arr, int size)
    {
        for (int index = 0; index < size; index++)
        {
            Console.Write($"{arr[index]} ");
        }

        Console.WriteLine();
    }

}
