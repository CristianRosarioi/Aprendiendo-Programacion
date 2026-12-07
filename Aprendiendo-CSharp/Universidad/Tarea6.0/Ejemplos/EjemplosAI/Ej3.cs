// Sigue los datos desde el mensaje «Valor original» hasta «Valor final».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numero = new int[] { 10 };
        int[] ptr = numero;

        Console.WriteLine($"Valor original: {numero[0]}");

        ptr[0] = 50;

        Console.WriteLine($"Nuevo valor: {numero[0]}");

        ptr[0] += 10;

        Console.WriteLine($"Valor final: {numero[0]}");

        return 0;
    }

}
