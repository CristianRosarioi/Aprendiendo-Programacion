// Un contador controla cuántos números se suman.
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

Console.Write("Cuantos numeros quiere sumar? ");
int cantidad = int.Parse(LeerPalabra());

int suma = 0;
int i = 0;

while (i < cantidad)
{
    Console.Write($"Numero {i + 1}: ");
    int num = int.Parse(LeerPalabra());

    suma += num;
    i++;
}

Console.WriteLine($"Suma total: {suma}");
