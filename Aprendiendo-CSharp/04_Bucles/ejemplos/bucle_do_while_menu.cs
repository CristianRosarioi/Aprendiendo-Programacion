// Muestra el menú al menos una vez y termina solo con la opción 3.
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

int opcion;

do
{
    Console.WriteLine("Menu:");
    Console.WriteLine("1. Notas");
    Console.WriteLine("2. Horario");
    Console.WriteLine("3. Salir");
    Console.Write("Opcion: ");
    opcion = int.Parse(LeerPalabra());

    if (opcion < 1 || opcion > 3)
        Console.WriteLine("Opcion invalida, intente de nuevo.");
} while (opcion != 3);

Console.WriteLine("Hasta luego");
