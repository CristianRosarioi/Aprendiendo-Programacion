// Enunciado: Contar apariciones de un caracter en una cadena. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string texto = "";

        // Texto completo que se examina.
        Console.Write("Texto (puede incluir espacios): ");
        texto = (Console.ReadLine() ?? "");

        char buscado = '\0';

        // Se lee al ejecutar; cin >> omite blancos.
        Console.Write("Caracter a buscar (sin espacios): ");
        buscado = LeerLetra();

        int apariciones = 0;

        // Empieza sin coincidencias.
        // Textos habituales: size() devuelve bytes y cabe en int.
        int longitud = (int)(texto.Length);

        for (int i = 0; i < longitud; i++)
        {
            // Indices: 0..longitud-1.
            if (texto[i] == buscado)
            {
                apariciones++;
            }

            // == compara.
        }

        Console.WriteLine($"Apariciones: {apariciones}");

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
