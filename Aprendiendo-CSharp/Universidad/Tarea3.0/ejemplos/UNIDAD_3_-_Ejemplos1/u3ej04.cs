// Sigue los datos desde el mensaje «Cantidad de digitos».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string asignatura = "INF-510 Lenguaje C++";
        int contador = 0;

        for (int i = 0; i < asignatura.Length; i++)
        {
            if (char.IsAsciiDigit(asignatura[i]))
            {
                contador++;
            }
        }

        Console.WriteLine($"Cantidad de digitos: {contador}");

        return 0;
    }

}
