// Sigue los datos desde el mensaje «El valor de a es» hasta «La direccion de a es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] a = new int[] { 45 };

        Console.WriteLine($"El valor de a es: {a[0]}");
        Console.WriteLine($"La direccion de a es: a[{0}]");

        return 0;
    }

}
