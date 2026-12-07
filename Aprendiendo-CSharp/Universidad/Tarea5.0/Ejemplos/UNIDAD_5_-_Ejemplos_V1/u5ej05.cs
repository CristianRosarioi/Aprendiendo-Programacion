// Sigue imprimeArreglo en el programa.
using System;

class Programa
{
    const int FILAS = 2;
    const int COLS = 2;

    static void imprimeArreglo(int filas, int cols, int[][] num)
    {
        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{num[i][j],10}");
            }

            Console.WriteLine();
        }
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[][] numeros = { new int[] { 1, 5 }, new int[] { 2, 3 } };

        imprimeArreglo(FILAS, COLS, numeros);

        return 0;
    }

}
