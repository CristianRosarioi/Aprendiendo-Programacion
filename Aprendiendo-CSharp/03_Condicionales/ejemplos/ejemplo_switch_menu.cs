// Ejecuta una sola opción del menú, incluido el caso inválido.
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

Console.WriteLine("1. Ver notas");
Console.WriteLine("2. Ver horario");
Console.WriteLine("3. Salir");
Console.Write("Elija una opcion: ");
int opcion = int.Parse(LeerPalabra());

switch (opcion)
{
    case 1:
        Console.WriteLine("Mostrando notas...");
        break;
    case 2:
        Console.WriteLine("Mostrando horario...");
        break;
    case 3:
        Console.WriteLine("Hasta luego");
        break;
    default:
        Console.WriteLine("Opcion invalida");
        break;
}
