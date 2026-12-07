// Una función puede mostrar un mensaje sin devolver un valor.
using System;

void Saludar(string nombre)
{
    Console.WriteLine($"Bienvenido, {nombre}!");
}

Console.Write("Tu nombre: ");
string nombre = Console.ReadLine() ?? "";
Saludar(nombre);
