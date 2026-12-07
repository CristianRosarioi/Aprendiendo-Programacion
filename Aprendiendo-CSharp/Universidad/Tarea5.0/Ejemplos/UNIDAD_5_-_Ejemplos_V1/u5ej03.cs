// Sigue los datos desde el mensaje «Me pasaro».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Console.WriteLine($"Me pasaron {Environment.GetCommandLineArgs().Length} argumentos.");

        for (int i = 1; i < Environment.GetCommandLineArgs().Length; i++)
        {
            Console.WriteLine($"{Environment.GetCommandLineArgs()[i]}");
        }

        return 0;
    }

}
