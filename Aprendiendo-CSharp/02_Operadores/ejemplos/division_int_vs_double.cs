// La división entera y la decimal producen resultados distintos.
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int a = 7;
int b = 2;

Console.WriteLine($"7 / 2 (int)   = {a / b}");
Console.WriteLine($"7 % 2 (int)   = {a % b}");
Console.WriteLine($"7.0 / 2.0     = {7.0 / 2.0}");

double resultado = a / (double)b;

Console.WriteLine($"7 / (double)2 = {resultado}");
