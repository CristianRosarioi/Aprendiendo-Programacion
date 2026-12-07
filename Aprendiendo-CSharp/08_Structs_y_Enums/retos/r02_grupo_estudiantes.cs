// Tras leer tres estudiantes, conserva el primero en caso de empate en la mayor nota.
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

var grupo = new Estudiante[3];

for (int i = 0; i < grupo.Length; i++)
{
    Console.Write("Nombre: ");
    string nombre = LeerPalabra();
    Console.Write("Nota: ");
    float nota = float.Parse(LeerPalabra());

    grupo[i] = new Estudiante(nombre, nota);
}

Estudiante mayor = grupo[0];
double suma = 0;

foreach (Estudiante estudiante in grupo)
{
    suma += estudiante.Nota;

    if (estudiante.Nota > mayor.Nota)
        mayor = estudiante;
}

Console.WriteLine($"Promedio: {suma / grupo.Length:g6}");
Console.WriteLine($"Mayor nota: {mayor.Nombre}");

record struct Estudiante(string Nombre, float Nota);
