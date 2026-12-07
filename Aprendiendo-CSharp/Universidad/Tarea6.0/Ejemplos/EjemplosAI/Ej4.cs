// Sigue los datos desde el mensaje «NUMEROS DEL ARREGLO».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numeros = { 10, 20, 30, 40, 50 };
        int[] ptr = numeros;

        Console.WriteLine("NUMEROS DEL ARREGLO");

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"{ptr[i]}");
        }

        return 0;
    }

}
