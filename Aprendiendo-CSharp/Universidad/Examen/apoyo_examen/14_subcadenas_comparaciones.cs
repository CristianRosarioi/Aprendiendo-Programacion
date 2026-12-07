// Enunciado: Mostrar substr, empty y comparaciones lexicográficas de string. Conceptos: índices desde cero, subcadena (inicio, cantidad), < y ==. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string palabra = "casa";

        // Sus índices son 0:c, 1:a, 2:s, 3:a.
        string otra = "caso";

        // Difiere de palabra solo en la última letra.
        string vacia = "";

        // Sin caracteres: empty() será verdadero.
        Console.WriteLine($"Subcadena: {palabra.Substring(1, 2)}");

        // substr(1,2) empieza en 1 y toma DOS caracteres; no termina en 2.
        if (vacia.Length == 0)
        {
            Console.WriteLine("La tercera cadena esta vacia.");
        }

        if (string.CompareOrdinal(palabra, otra) < 0)
        {
            // 'a' va antes de 'o'; los tres primeros caracteres coinciden.
            Console.WriteLine("casa va antes que caso.");
        }

        if (palabra == otra)
        {
            Console.WriteLine("Las palabras son iguales.");
        }
        else
        {
            Console.WriteLine("Las palabras son distintas.");
        }

        // == compara; = asignaría otra cadena. La longitud no decide el orden.
        return 0;
    }

}
