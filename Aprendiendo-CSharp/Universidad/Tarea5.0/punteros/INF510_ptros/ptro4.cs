// Incrementa un carácter, un entero y un real. El tipo, y no su tamaño, distingue los tres casos: int y float pueden ocupar los mismos bytes.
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

Console.Write("\nEntre un char : ");
string dato = LeerPalabra();
Console.Write("\nEntre un int : ");
int entero = int.Parse(LeerPalabra());
Console.Write("\nEntre un real : ");
float real = float.Parse(LeerPalabra());

char letra = (char)(dato[0] + 1);

entero++;
real++;

Console.WriteLine($"\n{letra}, {entero}, {real:g6}");
