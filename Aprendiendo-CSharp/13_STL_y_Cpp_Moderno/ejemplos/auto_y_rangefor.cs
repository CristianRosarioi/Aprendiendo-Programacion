// Recorre los valores directamente sin usar índices.
using System;
using System.Collections.Generic;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var x = 42;
var nota = 8.5;

Console.WriteLine($"x = {x}, nota = {nota:g6}");

var notas = new List<int> { 8, 9, 7, 6 };

Console.Write("Mis notas: ");

foreach (var n in notas)
    Console.Write($"{n} ");

Console.WriteLine();
