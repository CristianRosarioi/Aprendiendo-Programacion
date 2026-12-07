// Sigue los datos desde el mensaje «Total de argumentos» hasta «Primer argumento pasado».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Console.WriteLine($"Total de argumentos: {Environment.GetCommandLineArgs().Length}");
        Console.WriteLine($"Nombre del programa: {Environment.GetCommandLineArgs()[0]}");

        if (Environment.GetCommandLineArgs().Length > 1)
        {
            Console.WriteLine($"Primer argumento pasado: {Environment.GetCommandLineArgs()[1]}");
        }

        return 0;
    }

}
