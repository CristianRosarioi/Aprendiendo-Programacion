// Enunciado: Elegir vocal por edad y sexo F/M; contarla en nombre completo. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int edad = 0;

        // La mayoria de edad comienza a los 18.
        string nombre = "";

        // Puede incluir espacios.
        char sexo = '\0';
        char vocal = ' ';

        // La vocal se elige tras validar F/M.
        int cantidad = 0;

        // Contador sin coincidencias inicialmente.
        Console.Write("Edad: ");
        edad = int.Parse(LeerPalabra());
        Console.Read();

        // Descarta ENTER si la edad se escribio sola en su linea.
        Console.Write("Nombre completo: ");
        nombre = (Console.ReadLine() ?? "");
        Console.Write("Sexo F/M: ");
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
            Console.WriteLine("Sexo invalido.");

            return 0;
        }

        // Indices 0..size()-1; en UTF-8 esto recorre bytes, no letras completas.
        int longitud = (int)(nombre.Length);

        for (int i = 0; i < longitud; i++)
        {
            // cctype requiere byte valido: convertir ANTES de tolower.
            int letra = char.ToLowerInvariant(nombre[i]);

            if (letra == vocal)
            {
                cantidad++;
            }

            // == compara; = asigna.
        }

        Console.WriteLine($"Vocal {vocal}: {cantidad}");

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
