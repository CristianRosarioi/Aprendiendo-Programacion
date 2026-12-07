// Distingue la captura de una palabra de la lectura de una línea completa.
using System;

Console.WriteLine("INICIO DE CAPTURA DE DATOS\n");
Console.Write("Pulse enter para comenzar");
Console.Read();
Console.Write("\n\nNombre  : ");
string nombre = Console.ReadLine() ?? "";

if (nombre.Length > 19) nombre = nombre[..19];

Console.WriteLine($"\n\nSu nombre: {nombre}");
