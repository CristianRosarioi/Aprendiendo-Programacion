// Edad en un año futuro, sin considerar el mes de nacimiento.
using System;
using System.Globalization;

Console.Write("caul es tu ano de nacimiento ?");
int anodenacimiento = int.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
Console.Write("dime un ano futuro");
int anofuturo = int.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

// El enunciado indica futuro - nacimiento; el C++ original invierte esta resta.
int edad = anofuturo - anodenacimiento;

Console.WriteLine(" en el futuro tu edad sera: " + edad + "anos");
