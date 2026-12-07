// Multiplica las dos dimensiones y divide entre dos.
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

Console.WriteLine("INTRODUZCA LOS SIGUIENTES DATOS\n");
Console.Write("Base  : ");
double baseTriangulo = double.Parse(LeerPalabra());
Console.Write("Altura: ");
double altura = double.Parse(LeerPalabra());

double area = baseTriangulo * altura / 2;

Console.WriteLine($"\n\nEl area del triangulo es: {area:g6}");
