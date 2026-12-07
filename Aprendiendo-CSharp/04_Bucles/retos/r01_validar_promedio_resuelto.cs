// Evalúa la edad y la calificación antes de imprimir la ficha.
using System;
using System.Collections.Generic;
using System.Globalization;

// Al leer dos datos en una línea, conserva las palabras que faltan por usar.
var pendientes = new Queue<string>();

string LeerPalabra()
{
    while (pendientes.Count == 0)
    {
        string linea = Console.ReadLine() ?? throw new System.IO.EndOfStreamException();

        foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            pendientes.Enqueue(palabra);
    }

    return pendientes.Dequeue();
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine("\n--------------------------");
Console.Write("Ingrese su nombre: ");
string nombre = LeerPalabra();
Console.Write("Ingrese su edad: ");
int edad = int.Parse(LeerPalabra());

if (edad >= 18)
    Console.WriteLine("Estado: Mayor de edad.");
else
    Console.WriteLine("Eres menor de edad.");

float promedio;

do
{
    Console.Write("Ingrese su promedio acumulado (0-100): ");
    promedio = float.Parse(LeerPalabra());

    if (promedio < 0 || promedio > 100)
        Console.WriteLine("Error: Promedio invalido. Por favor, ingrese un valor entre 0 y 100.");
} while (promedio < 0 || promedio > 100);

if (promedio >= 90)
    Console.WriteLine("Excelente - Calificacion A.");
else if (promedio >= 80)
    Console.WriteLine("Muy Bueno - Calificacion B.");
else if (promedio >= 70)
    Console.WriteLine("Bueno - Calificacion C.");
else
    Console.WriteLine("Reprobado - Calificacion F.");

Console.WriteLine("\n--------------------------------");
Console.WriteLine("\nFicha Universitaria Interactiva");
Console.WriteLine($"Nombre: {nombre}");
Console.WriteLine($"Edad: {edad}");
Console.WriteLine($"Promedio acumulado: {promedio:g6}");
Console.WriteLine($"Edad en 5 anios: {edad + 5}");
Console.WriteLine("\n--------------------------------");
