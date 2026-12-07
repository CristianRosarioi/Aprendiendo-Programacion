// Sigue los datos desde el mensaje «Cantidad de caracteres» hasta «Cadena modificada».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string asignatura = "Introduccion a la Programacion";

        Console.WriteLine($"Cantidad de caracteres: {asignatura.Length}");
        Console.WriteLine($"Esta vacia la variable? {(((asignatura.Length == 0) ? 1 : 0))}");
        Console.WriteLine($"Dos caracteres a partir del indice 15: {asignatura.Substring(15, 2)}");

        asignatura += " con C++";

        Console.WriteLine($"Cadena modificada: {asignatura}\n");

        // Imprimiendo la cadena en mayusculas
        char letra = '\0';

        for (int i = 0; i < asignatura.Length; i++)
        {
            letra = char.ToUpperInvariant(asignatura[i]);

            Console.Write($"{letra}");
        }

        Console.WriteLine();

        return 0;
    }

}
