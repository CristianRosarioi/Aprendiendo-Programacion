// Sigue los datos desde el mensaje «El valor de x es» hasta «Ahora el valor de x es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] x = new int[] { 25 };
        int[] ptr = Array.Empty<int>();

        ptr = x;

        Console.WriteLine($"El valor de x es: {x[0]}\nLa direccion de memoria de x es: x[{0}]\nEl valor al que apunta ptr es: {ptr[0]}");

        ptr[0] = 1974;

        Console.WriteLine($"\nAhora el valor de x es: {x[0]}\nEl valor al que apunta ptr es: {ptr[0]}\nY la direccion es: x[{0}]");

        return 0;
    }

}
