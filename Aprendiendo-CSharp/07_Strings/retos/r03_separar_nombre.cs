// El primer espacio separa el nombre del resto de los apellidos.
using System;

Console.Write("Nombre completo: ");
string completo = Console.ReadLine() ?? "";

int posicion = completo.IndexOf(' ');
string nombre = posicion < 0 ? completo : completo[..posicion];
string apellido = posicion < 0 ? "" : completo[(posicion + 1)..];

Console.WriteLine($"Nombre: {nombre}");
Console.WriteLine($"Apellido: {apellido}");
