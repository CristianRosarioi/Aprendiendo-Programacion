// Una materia es la clave; recorre el diccionario en orden de clave, como std::map.
using System;
using System.Collections.Generic;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var notas = new SortedDictionary<string, float>(StringComparer.Ordinal)
{
    ["Matematicas"] = 8.5f,
    ["Programacion"] = 9.0f,
    ["Fisica"] = 7.5f
};
float programacion = notas["Programacion"];

Console.WriteLine($"Calificacion de Programacion: {programacion:g6}");
Console.WriteLine("\nTodas las calificaciones:");

foreach (var par in notas)
    Console.WriteLine($"{par.Key} -> {par.Value:g6}");
