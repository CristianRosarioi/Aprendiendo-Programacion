// Sigue cambia en el programa y observa la salida «En main()».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int numero = 5;

        cambia(ref numero);
        Console.WriteLine($"En main() = {numero}");

        return 0;
    }

    static void cambia(ref int valor)
    {
        valor += 8;

        Console.WriteLine($"En cambia() = {valor}");
    }

}
