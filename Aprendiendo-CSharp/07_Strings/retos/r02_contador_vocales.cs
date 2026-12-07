// Convierte cada letra a minúscula antes de buscarla entre las cinco vocales.
using System;

Console.Write("Nombre completo: ");
string nombre = Console.ReadLine() ?? "";

int total = 0;

foreach (char letra in nombre.ToLowerInvariant())
    if ("aeiou".Contains(letra))
        total++;

Console.WriteLine($"Vocales: {total}");
