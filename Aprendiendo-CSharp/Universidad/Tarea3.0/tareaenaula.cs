// Sigue los datos desde el mensaje «Cuantos anos tienes?» hasta «Sabias que tu nombre tiene».
using System;

class Programa
{
    static int edad = 0;
    static string nombre = "";
    static char sexo = '\0';
    static char vocal = '\0';
    static char letra = '\0';
    static int i = 0;
    static int cantidad = 0;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Console.Write("Cuantos anos tienes? ");
        edad = int.Parse(LeerPalabra());
        Console.Read();
        Console.Write("Cual es tu nombre completo? ");
        nombre = (Console.ReadLine() ?? "");
        Console.Write("Cual es tu sexo? [F o M] ");
        sexo = LeerLetra();

        if ((sexo == 'F') || (sexo == 'f'))
        {
            if (edad >= 18)
            {
                vocal = 'i';
            }
            else
            {
                vocal = 'a';
            }
        }
        else if ((sexo == 'M') || (sexo == 'm'))
        {
            if (edad >= 18)
            {
                vocal = 'e';
            }
            else
            {
                vocal = 'o';
            }
        }
        else
        {
            Console.WriteLine("Sexo no valido. Escriba F o M.");

            return 0;
        }

        i = 0;

        while (i < nombre.Length)
        {
            letra = nombre[i];

            if (char.ToLowerInvariant(letra) == vocal)
            {
                cantidad++;
            }

            i++;
        }

        Console.WriteLine($"Sabias que tu nombre tiene {cantidad} letras '{vocal}'?");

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

    static char LeerLetra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        return (char)Console.Read();
    }
}
