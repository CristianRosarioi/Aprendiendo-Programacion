// Una segunda nota para la misma clave sustituye a la anterior.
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

var notas = new SortedDictionary<string, double>(StringComparer.Ordinal);

for (int i = 0; i < 4; i++)
{
    Console.Write("Materia: ");
    string materia = LeerPalabra();
    Console.Write("Nota: ");
    double nota = double.Parse(LeerPalabra());

    notas[materia] = nota;
}

double suma = 0;

foreach (var par in notas)
{
    Console.WriteLine($"{par.Key} -> {par.Value:g6}");

    suma += par.Value;
}

Console.WriteLine($"Promedio: {suma / notas.Count:g6}");
