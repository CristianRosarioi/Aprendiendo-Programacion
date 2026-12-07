// Parte del primer dato: usar cero como extremo fallaría en una lista de negativos.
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

int[] numeros = new int[5];

for (int i = 0; i < numeros.Length; i++)
{
    Console.Write("Numero: ");
    numeros[i] = int.Parse(LeerPalabra());
}

int mayor = numeros[0];

foreach (int numero in numeros)
    if (numero > mayor)
        mayor = numero;

int menor = numeros[0];

foreach (int numero in numeros)
    if (numero < menor)
        menor = numero;

Console.WriteLine($"Mayor: {mayor}");
Console.WriteLine($"Menor: {menor}");
