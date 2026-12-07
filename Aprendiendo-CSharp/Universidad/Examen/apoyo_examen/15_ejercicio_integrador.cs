// Enunciado: Leer edad, nombre completo y sexo F/M; elegir y contar vocal. Mujer adulta: i; mujer menor: a; hombre adulto: e; hombre menor: o. Conceptos: cin.ignore, getline, if anidados, for, tolower y contador. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int edad = 0;

        // Decide si se utiliza la vocal para mayor o menor de edad.
        string nombre = "";

        // Guarda nombre y apellido, incluidos los espacios.
        char sexo = '\0';

        // F o M; se permiten también f y m.
        char vocal = ' ';

        // Se reemplaza al determinar sexo y edad.
        int cantidad = 0;

        // Ninguna coincidencia antes del recorrido.
        Console.Write("Edad: ");
        edad = int.Parse(LeerPalabra());
        Console.Read();

        // Descarta ENTER antes de leer la línea completa.
        Console.Write("Nombre completo: ");
        nombre = (Console.ReadLine() ?? "");
        Console.Write("Sexo (F/M): ");
        sexo = LeerLetra();

        // Condiciones anidadas: primero sexo, luego edad dentro de cada caso.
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
            Console.WriteLine("Sexo invalido: escriba F o M.");

            return 0;

            // Sin vocal elegida no se debe contar.
        }

        int longitud = (int)(nombre.Length);

        // Nombre de tamaño habitual.
        for (int i = 0; i < longitud; i++)
        {
            // at(i) recorre desde 0 hasta longitud-1; incluye los espacios.
            // Convertir cada byte antes de tolower evita un argumento negativo.
            int letra = char.ToLowerInvariant(nombre[i]);

            if (letra == vocal)
            {
                // == compara; = asigna un nuevo valor.
                cantidad++;

                // ++ agrega una coincidencia.
            }
        }

        Console.WriteLine($"La vocal '{vocal}' aparece {cantidad} veces en el nombre.");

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
