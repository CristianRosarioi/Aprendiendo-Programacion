// Ordena cinco calificaciones y cuenta las aprobadas con un predicado.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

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

var notas = new List<double>();

for (int i = 0; i < 5; i++)
{
    Console.Write("Nota: ");
    double nota = double.Parse(LeerPalabra());
    notas.Add(nota);
}

notas.Sort();

foreach (double nota in notas)
    Console.WriteLine($"{nota:g6}");

int aprobadas = notas.Count(nota => nota >= 70);

Console.WriteLine($"Aprobadas: {aprobadas}");
