// Aplica dos funciones distintas a las mismas dimensiones.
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

double Area(double ancho, double alto) => ancho * alto;
double Perimetro(double ancho, double alto) => 2 * (ancho + alto);

Console.Write("Ancho: ");
double ancho = double.Parse(LeerPalabra());
Console.Write("Alto: ");
double alto = double.Parse(LeerPalabra());
Console.WriteLine($"Area: {Area(ancho, alto):g6}");
Console.WriteLine($"Perimetro: {Perimetro(ancho, alto):g6}");
