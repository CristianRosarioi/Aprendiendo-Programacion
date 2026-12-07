// El tamaño se decide al ejecutar el programa.
using System;
using System.Collections.Generic;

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

Console.Write("Cantidad de productos: ");
int cantidad = int.Parse(LeerPalabra());

string[] productos = new string[Math.Max(0, cantidad)];

for (int i = 0; i < productos.Length; i++)
{
    Console.Write("Producto: ");
    productos[i] = LeerPalabra();
}

Console.WriteLine("Inventario:");

foreach (string producto in productos) Console.WriteLine(producto);
