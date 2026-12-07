// Sigue suma en el programa y observa la salida «Invocando funcion con 2 parametros».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int num1 = 3;
        int num2 = 6;

        Console.WriteLine($"Invocando funcion con 2 parametros: {suma(num1, num2)}");
        Console.WriteLine($"Invocando funcion con 3 parametros: {suma(num1, num2, 1)}");

        return 0;
    }

    static int suma(int a, int b, int c = 0)
    {
        return a + b + c;
    }

}
