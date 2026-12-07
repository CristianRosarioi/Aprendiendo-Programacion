// Cada función realiza una sola operación.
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

int Sumar(int a, int b) => a + b;
int Restar(int a, int b) => a - b;
int Multiplicar(int a, int b) => a * b;
double Dividir(double a, double b) => a / b;

Console.Write("Primer numero: ");
int x = int.Parse(LeerPalabra());
Console.Write("Segundo numero: ");
int y = int.Parse(LeerPalabra());
Console.WriteLine($"Suma: {Sumar(x, y)}");
Console.WriteLine($"Resta: {Restar(x, y)}");
Console.WriteLine($"Producto: {Multiplicar(x, y)}");

if (y != 0)
    Console.WriteLine($"Division: {Dividir(x, y):g6}");
else
    Console.WriteLine("Division no definida");
