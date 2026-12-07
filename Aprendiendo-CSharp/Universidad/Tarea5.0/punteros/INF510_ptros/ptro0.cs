// Práctica ptro0: sigue los argumentos, los valores iniciales y el resultado del código.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        float[] x = new float[] { (float)(1.234) };
        float[] py = x;

        // La direccion de una variable del mismo tipo
        float[] pz = Array.Empty<float>();

        pz = py;

        // Otro puntero valido del mismo tipo
        // pz y py apuntan a la misma variable
        Console.WriteLine($"\n *pz = {pz[0]:g6}\n\n *py = {py[0]:g6}");

        return 0;
    }

}
