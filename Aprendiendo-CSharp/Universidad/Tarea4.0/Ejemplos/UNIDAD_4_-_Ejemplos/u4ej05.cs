// Sigue los datos desde el mensaje «Entre edad».
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<int> edades = new();

        // vector<int> edades(4);
        // vector<int> edades(4, -9);
        int edad = 0;
        int cont = 1;

        do
        {
            Console.Write($"Entre edad {cont}: ");

            cont++;

            edad = int.Parse(LeerPalabra());

            if (edad == 0)
            {
                break;
            }

            edades.Add(edad);
        }
        while (true);

        for (int i = 0; i < edades.Count; i++)
        {
            Console.WriteLine($"{edades[i]}");
        }

        return 0;
    }

    static string LeerPalabra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        if (Console.In.Peek() < 0)
            throw new System.IO.EndOfStreamException();

        string palabra = "";

        while (Console.In.Peek() >= 0 && !char.IsWhiteSpace((char)Console.In.Peek()))
            palabra += (char)Console.Read();

        return palabra;
    }

}
