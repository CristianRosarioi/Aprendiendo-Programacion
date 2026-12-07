// Enunciado: Demostrar insert, erase y push_back en una misma cadena. Conceptos: string, índices desde cero, modificación acumulativa. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string texto = "Sol";

        // Valor inicial sobre el que actúan los tres pasos.
        Console.WriteLine($"Inicial: {texto}");

        // Índice 3 está justo después de 'l'; se añaden tres caracteres.
        texto = texto.Insert(3, " de");

        Console.WriteLine($"Tras insert(3, \" de\"): {texto}");

        // erase(3,3) quita desde índice 3 exactamente tres caracteres.
        // Trabaja sobre el texto ya modificado, no sobre una copia original.
        texto = texto.Remove(3, 3);

        Console.WriteLine($"Tras erase(3, 3): {texto}");

        texto += '!';

        // Un char (comillas simples) al final.
        Console.WriteLine($"Tras push_back('!'): {texto}");

        return 0;
    }

}
