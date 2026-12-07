// Un curso guarda sus tres datos y se aprueba a partir de 70.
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

Console.Write("Curso: ");
string nombre = Console.ReadLine() ?? "";
Console.Write("Creditos: ");
int creditos = int.Parse(LeerPalabra());
Console.Write("Nota: ");
float nota = float.Parse(LeerPalabra());

var curso = new Curso(nombre, creditos, nota);

Console.WriteLine($"{curso.Nombre} | Creditos: {curso.Creditos} | Nota: {curso.Nota:g6}");
Console.WriteLine(curso.Nota >= 70 ? "Aprobado" : "Reprobado");

record struct Curso(string Nombre, int Creditos, float Nota);
