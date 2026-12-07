// Sigue los datos desde el mensaje «Uso: <numero> + <numero>».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int CANT_ARGS_PERMITIDOS = 4;
        const string SUMA = "+";
        double num1 = 0;
        double num2 = 0;

        if ((Environment.GetCommandLineArgs().Length == CANT_ARGS_PERMITIDOS) && (Environment.GetCommandLineArgs()[2] == SUMA))
        {
            num1 = double.Parse(Environment.GetCommandLineArgs()[1]);
            num2 = double.Parse(Environment.GetCommandLineArgs()[3]);

            Console.WriteLine($"{num1 + num2:g6}");
        }
        else
        {
            Console.WriteLine("Uso: <numero> + <numero>");
        }

        return 0;
    }

}
