// Distingue la captura de una palabra de la lectura de una línea completa.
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

Console.WriteLine("INTRODUZCA LOS SIGUIENTES DATOS\n");
Console.Write("Nombre  : ");
string nombre = LeerPalabra();
Console.Write("Apellido: ");
string apellido = LeerPalabra();
Console.WriteLine($"\n\nSu nombre completo es: {nombre} {apellido}");
