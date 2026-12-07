// Sigue los datos desde el mensaje «Entre numeros, <CTRL>+Z dos veces termina» hasta «DESPUES DE pop_back».
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<float> vect1 = new();
        float num = (float)(0.0);

        Console.WriteLine("\n\nEntre numeros, <CTRL>+Z dos veces termina\n");

        while (true)
        {
            bool datoValido1 = true;

            try
            {
                num = float.Parse(LeerPalabra());
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido1 = false;
            }

            if (!(datoValido1))
            {
                break;
            }

            vect1.Add(num);
        }

        Console.WriteLine($"\n\nDEL VECTOR vect1:\n\ncapacity() es: {vect1.Capacity}\n    size() es: {vect1.Count}\nmax_size() es: {Array.MaxLength.ToString()}\n    back() es: {vect1[^1]:g6}");
        vect1.RemoveAt(vect1.Count - 1);
        Console.WriteLine($"\n\nDESPUES DE pop_back:\n\ncapacity() es: {vect1.Capacity}\n    size() es: {vect1.Count}\nmax_size() es: {Array.MaxLength.ToString()}\n    back() es: {vect1[^1]:g6}\n");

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
