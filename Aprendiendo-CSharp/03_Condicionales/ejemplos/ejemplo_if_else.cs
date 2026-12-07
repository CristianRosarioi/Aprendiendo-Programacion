// Evalúa primero el intervalo válido y después los umbrales de la nota.
using System;
using System.Collections.Generic;
using System.Globalization;

// Al leer dos datos en una línea, conserva las palabras que faltan por usar.
var pendientes = new Queue<string>();

string LeerPalabra()
{
    while (pendientes.Count == 0)
    {
        string linea = Console.ReadLine() ?? throw new System.IO.EndOfStreamException();

        foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            pendientes.Enqueue(palabra);
    }

    return pendientes.Dequeue();
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.Write("Ingresa tu nota (0-100): ");
double nota = double.Parse(LeerPalabra());

if (nota < 0 || nota > 100)
    Console.WriteLine("Error: nota invalida");
else if (nota >= 90)
    Console.WriteLine("Excelente (A)");
else if (nota >= 70)
    Console.WriteLine("Aprobado (C)");
else
    Console.WriteLine("Reprobado (F)");
