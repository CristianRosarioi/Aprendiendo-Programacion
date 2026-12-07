// Sigue suma en el programa.
using System;

class Programa
{
    static void suma(float[] psuma, float num1, float num2)
    {
        psuma[0] = num1 + num2;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        float[] x = new float[] { 0 };
        float y = (float)(1.23);
        float z = (float)(2.34);

        suma(x, y, z);
        Console.WriteLine($"\nLA SUMA ES: {x[0]:g6}");

        return 0;
    }

}
