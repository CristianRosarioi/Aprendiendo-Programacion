// Una función recibe los operandos y devuelve el resultado al programa principal.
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

double promedio(double a, double b, double c)
{
    return (a + b + c) / 3.0;
}

Console.Write("Ingresa 3 notas: ");
double a = double.Parse(LeerPalabra());
double b = double.Parse(LeerPalabra());
double c = double.Parse(LeerPalabra());
Console.WriteLine($"Promedio: {promedio(a, b, c):g6}");
