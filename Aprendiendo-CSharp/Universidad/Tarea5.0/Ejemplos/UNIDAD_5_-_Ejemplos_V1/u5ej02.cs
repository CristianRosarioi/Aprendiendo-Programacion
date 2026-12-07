// Sigue despliegaMensaje, suma en el programa y observa la salida «Bienvenido a nuestra prueba».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        despliegaMensaje();
        Console.WriteLine($"{suma(4, 15)}");

        return 0;
    }

    static void despliegaMensaje()
    {
        Console.Write("Bienvenido a nuestra prueba\n");
    }

    static int suma(int a, int b)
    {
        return a + b;
    }

}
