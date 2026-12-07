// Sigue los datos desde el mensaje «Direccion de memoria en ptrNum1» hasta «El valor al que apunta ptrNum1 es». Las ubicaciones se muestran como etiquetas de variable e índice.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numeros = { -10, 38, 95, 1, -17, 22, 33, 85 };
        int[] ptrNum1 = numeros;
        int indicePtrNum1 = 4;

        // es -17
        int[] ptrNum2 = numeros;
        int indicePtrNum2 = 2;

        // es 95
        Console.WriteLine($"\nDireccion de memoria en ptrNum1: numeros[{indicePtrNum1}]\nDireccion de memoria en ptrNum2: numeros[{indicePtrNum2}]\n");

        if (indicePtrNum1 > indicePtrNum2)
        {
            Console.WriteLine("ptrNum1 es mayor que ptrNum2");
        }
        else if (indicePtrNum1 < indicePtrNum2)
        {
            Console.WriteLine("ptrNum1 es menor que ptrNum2");
        }
        else
        {
            Console.WriteLine("ptrNum1 es igual que ptrNum2");
        }

        Console.WriteLine($"\nEl valor al que apunta ptrNum1 es: {ptrNum1[indicePtrNum1]}\nEl valor al que apunta ptrNum2 es: {ptrNum2[indicePtrNum2]}");

        return 0;
    }

}
