// Dos nombres permiten modificar la misma posición; la etiqueta identifica esa posición.
using System;

int edad = 20;
ref int referencia = ref edad;

Console.WriteLine($"Valor de edad:        {edad}");
Console.WriteLine("Direccion (&edad):    celda[0]");
Console.WriteLine("Valor de ptr:         celda[0]");
Console.WriteLine($"Desreferencia (*ptr): {referencia}");

referencia = 99;

Console.WriteLine($"edad ahora es:        {edad}");
