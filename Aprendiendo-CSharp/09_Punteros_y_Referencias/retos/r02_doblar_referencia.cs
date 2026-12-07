// Contrasta modificar una copia local con cambiar el valor que conserva el llamador.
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

void DoblarPorValor(int numero)
{
    numero *= 2;
}
void DoblarPorReferencia(ref int numero)
{
    numero *= 2;
}

Console.Write("Numero: ");
int numero = int.Parse(LeerPalabra());
DoblarPorValor(numero);
Console.WriteLine($"Por valor: {numero}");
DoblarPorReferencia(ref numero);
Console.WriteLine($"Por referencia: {numero}");
