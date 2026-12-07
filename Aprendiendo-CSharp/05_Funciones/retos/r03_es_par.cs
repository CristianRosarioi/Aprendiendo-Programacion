// Comprueba si el residuo al dividir entre dos es cero.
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

bool EsPar(int numero) => numero % 2 == 0;
Console.Write("Numero: ");
int numero = int.Parse(LeerPalabra());
Console.WriteLine(EsPar(numero) ? "Es par" : "Es impar");
