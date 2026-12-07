// Sigue mayuscula en el programa y observa la salida «Entre su nombre».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string nombre = "";

        do
        {
            Console.Write("Entre su nombre: ");
            nombre = (Console.ReadLine() ?? "");

            if (nombre == "*")
            {
                break;
            }

            Console.WriteLine($"Nombre leido: {mayuscula(nombre)}\n");
        }
        while (true);

        return 0;
    }

    static string mayuscula(string x)
    {
        string temp = "";

        for (int i = 0; i < x.Length; i++)
        {
            temp += char.ToUpperInvariant(x[i]);
        }

        return temp;
    }

}
