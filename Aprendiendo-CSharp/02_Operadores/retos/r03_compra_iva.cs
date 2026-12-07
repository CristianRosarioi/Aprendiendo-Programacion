// Calcula el ITBIS del 18 % sobre el subtotal de la compra.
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

const double ITBIS = 0.18;

Console.Write("Precio: ");
double precio = double.Parse(LeerPalabra());
Console.Write("Cantidad: ");
int cantidad = int.Parse(LeerPalabra());

double subtotal = precio * cantidad;
double impuesto = subtotal * ITBIS;

Console.WriteLine($"Subtotal: {subtotal:g6}");
Console.WriteLine($"ITBIS: {impuesto:g6}");
Console.WriteLine($"Total: {subtotal + impuesto:g6}");
