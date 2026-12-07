// Agrupa nombre, edad y promedio en un registro para cada estudiante.
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var e1 = new Estudiante("Cristian", 20, 8.5f);
var e2 = new Estudiante("Ana", 19, 9.2f);

Console.WriteLine($"Estudiante 1: {e1.Nombre} ({e1.Edad} anos, promedio {e1.Promedio:g6})");
Console.WriteLine($"Estudiante 2: {e2.Nombre} ({e2.Edad} anos, promedio {e2.Promedio:g6})");

record struct Estudiante(string Nombre, int Edad, float Promedio);
