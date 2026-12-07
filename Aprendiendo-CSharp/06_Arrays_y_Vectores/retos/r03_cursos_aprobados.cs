// Cuenta las notas de al menos 70 y calcula la media de todas las materias.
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

Console.Write("Cantidad de materias: ");
int cantidad = int.Parse(LeerPalabra());

var notas = new List<float>();

for (int i = 0; i < cantidad; i++)
{
    Console.Write("Nota: ");
    float nota = float.Parse(LeerPalabra());
    notas.Add(nota);
}

int aprobadas = 0;
double suma = 0;

foreach (float nota in notas)
{
    suma += nota;

    if (nota >= 70)
        aprobadas++;
}

Console.WriteLine($"Materias: {notas.Count}");
Console.WriteLine($"Aprobadas: {aprobadas}");

if (notas.Count > 0)
    Console.WriteLine($"Promedio: {suma / notas.Count:g6}");
else
    Console.WriteLine("Sin notas para promediar");
