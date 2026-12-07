// Sigue los datos desde el mensaje «Address (» hasta «Es mayor?».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numeros = { 10, 80, 30, 40, 50 };

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Address (numeros[{i}]) - {i} : {numeros[i]}");
        }

        Console.WriteLine($"Es mayor? {((((1 > 3)) ? 1 : 0))}");

        return 0;
    }

}
