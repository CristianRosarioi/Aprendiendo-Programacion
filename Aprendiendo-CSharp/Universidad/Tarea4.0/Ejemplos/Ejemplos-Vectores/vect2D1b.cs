// Sigue los datos desde el mensaje «Entre los elementos de las filas» hasta «Cantidad de columnas en la fila».
using System;
using System.Collections.Generic;

IEnumerable<string> Palabras()
{
    string? linea;

    while ((linea = Console.ReadLine()) != null)
        foreach (string p in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            yield return p;
}

using var entrada = Palabras().GetEnumerator();
var matriz = new List<List<int>>();
string respuesta;

do
{
    Console.WriteLine("\nEntre los elementos de las filas");

    var fila = new List<int>();

    respuesta = "n";

    while (entrada.MoveNext())
    {
        if (!int.TryParse(entrada.Current, out int numero))
        {
            respuesta = entrada.Current;

            break;
        }

        fila.Add(numero);
    }

    matriz.Add(fila);
    Console.Write("\nOTRA FILA ? s/n: ");
} while (respuesta.Equals("s", StringComparison.OrdinalIgnoreCase));

Console.WriteLine($"\n\nCantidad de filas = {matriz.Count}");

for (int f = 0; f < matriz.Count; f++)
{
    Console.WriteLine($"\nCantidad de columnas en la fila {f} es {matriz[f].Count}\nEstos elementos son: ");

    foreach (int numero in matriz[f])
        Console.Write($"{numero} ");

    Console.WriteLine();
}
