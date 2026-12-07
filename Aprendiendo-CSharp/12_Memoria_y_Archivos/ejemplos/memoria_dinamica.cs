// El entorno libera la memoria cuando deja de haber referencias al arreglo.
using System;

int numero = 42;

Console.WriteLine($"Valor dinamico: {numero}");

int[] arreglo = { 10, 20, 30 };

Console.Write("Elementos del arreglo dinamico: ");

foreach (int valor in arreglo)
    Console.Write($"{valor} ");

Console.WriteLine();
