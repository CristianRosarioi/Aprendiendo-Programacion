// Sigue los datos desde el mensaje «Usted ha ganado un incentivo especial» hasta «Las ventas fuero».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double ventas = 325350.00;
        double incentivo = 0;
        const int TASA_INCENTIVO = 4;

        if (ventas >= 500000.0)
        {
            incentivo = ventas * (TASA_INCENTIVO / 100.0);

            Console.WriteLine($"Usted ha ganado un incentivo especial.\nEl monto de su incentivo es: {incentivo:g6}");
        }

        Console.WriteLine($"Las ventas fueron: {ventas:g6}");

        return 0;
    }

}
