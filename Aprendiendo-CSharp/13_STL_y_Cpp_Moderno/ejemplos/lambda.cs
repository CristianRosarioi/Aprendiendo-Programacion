// Una función anónima calcula el cuadrado; la lista se ordena de menor a mayor.
using System;
using System.Collections.Generic;

Func<int, int> alCuadrado = x => x * x;

Console.WriteLine($"5 al cuadrado = {alCuadrado(5)}");

var notas = new List<int> { 7, 9, 8, 6 };

notas.Sort();
Console.Write("Notas ordenadas: ");

foreach (int n in notas)
    Console.Write($"{n} ");

Console.WriteLine();
