// Enunciado: Leer un texto y un carácter; contar cuántas veces aparece. Conceptos: char frente a string, getline, for, at, comparación ==. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string texto = "";

        // Secuencia completa de caracteres a recorrer.
        char buscado = '\0';

        // Un solo carácter leído con cin >>; omite espacios.
        int apariciones = 0;

        // Ninguna coincidencia antes de recorrer.
        Console.Write("Texto: ");
        texto = (Console.ReadLine() ?? "");
        Console.Write("Caracter a buscar (sin espacios): ");
        buscado = LeerLetra();

        int longitud = (int)(texto.Length);

        // Textos de tamaño habitual.
        for (int i = 0; i < longitud; i++)
        {
            // Índices desde cero: el ciclo termina antes de i == longitud.
            if (texto[i] == buscado)
            {
                // == pregunta; = cambiaría el dato.
                apariciones++;

                // ++ suma una aparición al contador.
            }
        }

        Console.WriteLine($"Apariciones de '{buscado}': {apariciones}");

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
