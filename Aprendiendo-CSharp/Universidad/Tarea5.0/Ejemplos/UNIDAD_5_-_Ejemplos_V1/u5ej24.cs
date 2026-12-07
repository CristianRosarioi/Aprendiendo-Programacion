// Sigue los datos desde el mensaje «Direccion argv» hasta «Argumento [».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Console.WriteLine($"Direccion argv: Environment.GetCommandLineArgs()[{0}]\n");

        for (int i = 0; i < Environment.GetCommandLineArgs().Length; i++)
        {
            Console.WriteLine($"Argumento [{i}] (Environment.GetCommandLineArgs()[{i}]): {Environment.GetCommandLineArgs()[i]}");
        }

        return 0;
    }

}
