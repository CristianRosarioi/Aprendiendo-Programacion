// Sigue los datos desde el mensaje «El mayor es» hasta «El menor es».
using System;

partial class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int SIZE = 5;
        int[] arr = { 25, 36, 8, 99, 45 };

        Console.WriteLine($"El mayor es: {mayor(arr, SIZE)}");
        Console.WriteLine($"El menor es: {menor(arr, SIZE)}");

        return 0;
    }
}
