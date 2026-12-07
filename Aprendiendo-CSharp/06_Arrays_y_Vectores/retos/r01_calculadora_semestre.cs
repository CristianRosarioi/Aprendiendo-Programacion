// Guarda cuatro notas por índice y acumula su suma para obtener el promedio.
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

const int TOTAL = 4;
float[] notas = new float[TOTAL];
float suma = 0;

for (int i = 0; i < TOTAL; i++)
{
    Console.Write($"Ingrese la calificacion de la materia {i + 1}: ");
    notas[i] = float.Parse(LeerPalabra());

    suma += notas[i];
}

float promedio = suma / TOTAL;

Console.WriteLine("\n--- Notas del semestre ---");

for (int i = 0; i < TOTAL; i++)
{
    Console.WriteLine($"Materia {i + 1}: {notas[i]:g6}");
}

Console.WriteLine($"Promedio final: {promedio:g6}");

char letra;

if (promedio >= 90)
    letra = 'A';
else if (promedio >= 80)
    letra = 'B';
else if (promedio >= 70)
    letra = 'C';
else
    letra = 'F';

Console.WriteLine($"Calificacion: {letra}");
