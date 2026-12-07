// Ficha Universitaria Interactiva: nombre (una palabra), edad y promedio.
using System;
using System.Globalization;

Console.Write("Ingrese su nombre: ");
string nombre = (Console.ReadLine() ?? "").Split()[0];
Console.Write("Ingrese su edad: ");
int edad = int.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
Console.Write("Ingrese su promedio acumulado: ");
float promedio = float.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

Console.WriteLine("\n Ficha Universitaria Interactiva");
Console.WriteLine("Nombre: " + nombre);
Console.WriteLine("Edad: " + edad);

// G6 se aproxima a los seis dígitos significativos que imprime cout por defecto.
Console.WriteLine("Promedio acumulado: " + promedio.ToString("G6", CultureInfo.InvariantCulture));
Console.WriteLine("Edad en 5 años: " + (edad + 5));
