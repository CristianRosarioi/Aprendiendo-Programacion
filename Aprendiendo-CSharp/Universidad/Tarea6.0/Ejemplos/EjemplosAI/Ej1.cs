// Sigue los datos desde el mensaje «Valor de numero» hasta «Direccion de numero». Las ubicaciones se muestran como etiquetas de variable e índice.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numero = new int[] { 25 };

        Console.WriteLine($"Valor de numero: {numero[0]}");
        Console.WriteLine($"Direccion de numero: numero[{0}]");

        return 0;
    }

}
