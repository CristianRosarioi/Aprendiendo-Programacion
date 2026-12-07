// Promedia tres notas enteras y calcula el residuo de las dos primeras.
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

Console.Write("Tres notas: ");
int primera = int.Parse(LeerPalabra());
int segunda = int.Parse(LeerPalabra());
int tercera = int.Parse(LeerPalabra());

double promedio = (primera + segunda + tercera) / 3.0;

Console.WriteLine($"Promedio: {promedio:g6}");

if (segunda == 0)
    Console.WriteLine("No hay residuo al dividir entre cero");
else
    Console.WriteLine($"Residuo: {primera % segunda}");
