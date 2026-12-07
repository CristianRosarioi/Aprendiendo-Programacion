// Distingue la captura de una palabra de la lectura de una línea completa.
using System;

Console.WriteLine("INTRODUZCA LOS SIGUIENTES DATOS\n");
Console.Write("Nombre  : ");
string nombre = Console.ReadLine() ?? "";

if (nombre.Length > 19) nombre = nombre[..19];

Console.WriteLine($"\n\nSu nombre: {nombre}");
