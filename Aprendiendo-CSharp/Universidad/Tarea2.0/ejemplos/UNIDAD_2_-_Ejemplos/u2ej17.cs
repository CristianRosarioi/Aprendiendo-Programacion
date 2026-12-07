// Sigue los datos desde el mensaje «Entre la palabra magica (en mayusculas)».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string palabra = "";
        const string PALABRA_MAGICA = "SESAMO";
        int intentos = 0;

        while (true)
        {
            Console.Write("Entre la palabra magica (en mayusculas): ");
            palabra = (Console.ReadLine() ?? "");

            intentos++;

            if (palabra == PALABRA_MAGICA)
            {
                break;
            }
        }

        Console.WriteLine($"\nNecesitaste {intentos} para acertar la palabra magica.");

        return 0;
    }

}
