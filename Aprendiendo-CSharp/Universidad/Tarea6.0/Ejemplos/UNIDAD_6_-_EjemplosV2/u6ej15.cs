// Amplía la colección conservando los cinco valores y rellenando los cinco nuevos con cero. El ciclo del original deja esas posiciones sin inicializar.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double[] arreglo = { 23, 45, 98, 78, 69 };
        double[] arr = redim(arreglo, 5, 5);

        mostrar(arr, 10);

        return 0;
    }

    static double[] redim(double[] arr, int longitud, int more)
    {
        double[] new_array = new double[longitud + more];

        for (int i = 0; i < longitud; i++)
        {
            new_array[i] = arr[i];
        }

        for (int i = longitud; i < longitud + more; i++)
        {
            new_array[i] = 0;
        }

        return new_array;
    }

    static void mostrar(double[] arr, int longitud)
    {
        int indiceArr = 0;

        for (int i = 0; i < longitud; i++)
        {
            // cout << "i: " << *arr++ << endl;
            Console.Write($"{i}: {arr[indiceArr + i]:g6} ==> ");
            Console.WriteLine($"arr[{indiceArr + i}]");
        }
    }

}
