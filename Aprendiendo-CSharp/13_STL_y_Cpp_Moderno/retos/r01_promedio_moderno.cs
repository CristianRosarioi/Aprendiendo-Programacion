// Acumula las cuatro notas recorriendo los valores directamente.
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

var notas = new List<double>();

for (int i = 0; i < 4; i++)
{
    Console.Write("Nota: ");
    double nota = double.Parse(LeerPalabra());
    notas.Add(nota);
}

double suma = 0;

foreach (var nota in notas) suma += nota;

var cantidad = notas.Count;

Console.WriteLine($"Promedio: {suma / cantidad:g6}");
