// Sigue mayor en el programa y observa la salida «El mayor es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int CANTIDAD = 6;
        int[] numeros = { 25, 9, 93, 33, 28, 55 };

        Console.WriteLine($"El mayor es: {mayor(numeros, CANTIDAD)}");

        return 0;
    }

    static int mayor(int[] arreglo, int cantidad)
    {
        int mayor = arreglo[0];

        for (int i = 0; i < cantidad; i++)
        {
            if (arreglo[i] > mayor)
            {
                mayor = arreglo[i];
            }
        }

        return mayor;
    }

}
