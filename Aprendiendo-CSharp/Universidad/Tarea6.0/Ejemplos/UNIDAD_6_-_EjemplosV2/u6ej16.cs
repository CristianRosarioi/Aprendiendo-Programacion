// Sigue los datos desde el mensaje «La direccion de numero es» hasta «El valor de numero es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numero = new int[] { 19 };
        int[] puntero = numero;

        Console.WriteLine($"La direccion de numero es  : numero[{0}]\nEl contenido de puntero es : numero[{0}]\nLo que apunta el puntero es: {puntero[0]}");

        // cambiar valor de numero a traves del puntero
        puntero[0] += 3;

        Console.WriteLine($"El valor de numero es: {numero[0]}");

        return 0;
    }

}
