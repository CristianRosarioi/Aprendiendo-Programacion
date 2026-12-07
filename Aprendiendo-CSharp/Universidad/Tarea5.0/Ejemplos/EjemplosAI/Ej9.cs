// Sigue cambiarPorValor, cambiarPorReferencia en el programa y observa la salida «Edad inicial».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int edad = 20;

        Console.WriteLine($"Edad inicial: {edad}");
        cambiarPorValor(edad);
        Console.WriteLine($"Despues de pasar por valor: {edad}");
        cambiarPorReferencia(ref edad);
        Console.WriteLine($"Despues de pasar por referencia: {edad}");

        return 0;
    }

    static void cambiarPorValor(int numero)
    {
        numero = 30;
    }

    static void cambiarPorReferencia(ref int numero)
    {
        numero = 40;
    }

}
