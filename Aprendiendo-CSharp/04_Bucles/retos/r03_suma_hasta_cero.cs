// Usa cero como señal de fin; no cuenta como dato.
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

int suma = 0;
int cantidad = 0;

while (true)
{
    Console.Write("Numero (0 para terminar): ");
    int numero = int.Parse(LeerPalabra());

    if (numero == 0)
        break;

    suma += numero;
    cantidad++;
}

Console.WriteLine($"Suma: {suma}");
Console.WriteLine($"Cantidad: {cantidad}");
