// Sigue los datos desde el mensaje «umeros[».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numeros = { 10, 20, 30, 40, 50 };

        for (int i = 0; i < 5; i++)
        {
            // cout << "numeros[" << i << "] " << numeros[i] << endl;
            Console.WriteLine($"numeros[{i}]  {numeros[i]}  ==> [numeros[{i}]]");
        }

        return 0;
    }

}
