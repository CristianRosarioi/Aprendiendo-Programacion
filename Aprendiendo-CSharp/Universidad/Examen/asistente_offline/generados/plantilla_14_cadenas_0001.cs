// Enunciado: Demostrar insert, erase, push_back, substr, empty y comparar. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string texto = "Sol";

        // Texto fijo validado al generar.
        Console.WriteLine($"Inicial: {texto}");

        // size() apunta justo despues del ultimo caracter: agregamos ' de'.
        texto = texto.Insert(texto.Length, " de");

        Console.WriteLine($"Tras insert: {texto}");

        // erase elimina los tres caracteres que acabamos de insertar.
        texto = texto.Remove(texto.Length - 3, 3);

        Console.WriteLine($"Tras erase: {texto}");

        texto += '!';

        // Un char al final del estado ACTUAL.
        Console.WriteLine($"Tras push_back: {texto}");

        // substr(0, 2) toma como maximo dos caracteres desde indice 0.
        Console.WriteLine($"Primeros dos: {texto.Substring(0, 2)}");

        if (texto.Length == 0)
        {
            Console.WriteLine("Vacia");
        }
        else
        {
            Console.WriteLine("No vacia");
        }

        if (string.CompareOrdinal(texto, "sol") < 0)
        {
            Console.WriteLine("Antes de sol (orden lexicografico)");
        }
        else
        {
            Console.WriteLine("Igual o despues de sol (orden lexicografico)");
        }

        return 0;
    }

}
