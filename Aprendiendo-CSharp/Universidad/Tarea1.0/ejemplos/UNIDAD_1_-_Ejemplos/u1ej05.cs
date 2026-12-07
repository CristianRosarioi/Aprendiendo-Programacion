// Sigue los datos desde el mensaje «letra1».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        char letra1 = (char)(72);
        char letra2 = 'B';

        Console.WriteLine($"letra1 = {letra1}\nletra2 = {letra2}");

        return 0;
    }

}
