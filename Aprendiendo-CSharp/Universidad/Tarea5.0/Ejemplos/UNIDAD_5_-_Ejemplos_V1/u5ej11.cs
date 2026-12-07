// Sigue cambiaNumero en el programa y observa la salida «El valor de numero es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numero = new int[] { 5 };

        Console.WriteLine($"El valor de numero es: {numero[0]}");
        Console.WriteLine($"Numero esta en la siguiente direccion de RAM: numero[{0}]");
        cambiaNumero(ref numero[0]);
        Console.WriteLine($"Dentro de main: {numero[0]}");

        return 0;
    }

    static void cambiaNumero(ref int valor)
    {
        valor += 2;

        Console.WriteLine($"Estoy dentro de la funcion: {valor}");
    }

}
