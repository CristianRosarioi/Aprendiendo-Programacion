// Sigue los datos desde el mensaje «Velocidad dentro del limite permitido» hasta «ALTO!».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double velocidad = 130.0;
        const double VELOCIDAD_PERMITIDA = 100.0;

        if (velocidad <= VELOCIDAD_PERMITIDA)
        {
            Console.WriteLine("Velocidad dentro del limite permitido.");
        }
        else
        {
            Console.Write("ALTO!\nDebe corregir su velocidad!\n");
        }

        return 0;
    }

}
