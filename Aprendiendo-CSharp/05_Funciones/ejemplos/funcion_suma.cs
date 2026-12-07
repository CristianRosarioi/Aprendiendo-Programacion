// Una función recibe los operandos y devuelve el resultado al programa principal.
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

int sumar(int a, int b)
{
    return a + b;
}

Console.Write("Ingresa dos numeros: ");
int a = int.Parse(LeerPalabra());
int b = int.Parse(LeerPalabra());
Console.WriteLine($"{a} + {b} = {sumar(a, b)}");
