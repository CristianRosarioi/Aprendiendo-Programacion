// Los valores de la enumeración corresponden a las cuatro opciones del menú.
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

Opcion opcion;

do
{
    Console.WriteLine("1. Listar  2. Agregar  3. Eliminar  4. Salir");
    Console.Write("Opcion: ");
    int numero = int.Parse(LeerPalabra());

    opcion = (Opcion)numero;

    switch (opcion)
    {
        case Opcion.Listar:
            Console.WriteLine("Mostrando lista...");
            break;
        case Opcion.Agregar:
            Console.WriteLine("Agregando...");
            break;
        case Opcion.Eliminar:
            Console.WriteLine("Eliminando...");
            break;
        case Opcion.Salir:
            Console.WriteLine("Hasta luego");
            break;
        default:
            Console.WriteLine("Opcion invalida");
            break;
    }
} while (opcion != Opcion.Salir);

enum Opcion
{
    Listar = 1, Agregar, Eliminar, Salir
}
