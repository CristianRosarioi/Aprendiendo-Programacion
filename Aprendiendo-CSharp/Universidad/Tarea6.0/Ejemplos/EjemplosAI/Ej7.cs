// Sigue intercambiar en el programa y observa la salida «ANTES DEL INTERCAMBIO».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numero1 = new int[] { 10 };
        int[] numero2 = new int[] { 20 };

        Console.WriteLine("ANTES DEL INTERCAMBIO");
        Console.WriteLine($"Numero 1: {numero1[0]}");
        Console.WriteLine($"Numero 2: {numero2[0]}");
        intercambiar(numero1, numero2);
        Console.WriteLine("\nDESPUES DEL INTERCAMBIO");
        Console.WriteLine($"Numero 1: {numero1[0]}");
        Console.WriteLine($"Numero 2: {numero2[0]}");

        return 0;
    }

    static void intercambiar(int[] a, int[] b)
    {
        int temporal = 0;

        temporal = a[0];
        a[0] = b[0];
        b[0] = temporal;
    }

}
