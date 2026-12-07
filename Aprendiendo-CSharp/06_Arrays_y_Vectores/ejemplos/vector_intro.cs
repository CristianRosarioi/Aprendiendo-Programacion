// Una colección de tamaño variable crece al agregar cada nota.
using System;
using System.Collections.Generic;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var notas = new List<float>();

notas.Add(8.5f);
notas.Add(9.0f);
notas.Add(7.5f);
Console.WriteLine($"Cantidad de notas: {notas.Count}");

for (int i = 0; i < notas.Count; i++)
    Console.WriteLine($"Nota {i + 1}: {notas[i]:g6}");

if (notas.Count == 0)
    Console.WriteLine("No hay notas");
