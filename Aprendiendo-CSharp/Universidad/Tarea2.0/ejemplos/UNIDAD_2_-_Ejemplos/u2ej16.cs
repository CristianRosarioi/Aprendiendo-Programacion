// Sigue los datos desde el mensaje «No tirare papeles en el curso».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        for (int i = 0; i < 500; i++)
        {
            Console.Write("No tirare papeles en el curso.\n");
        }

        return 0;
    }

}
