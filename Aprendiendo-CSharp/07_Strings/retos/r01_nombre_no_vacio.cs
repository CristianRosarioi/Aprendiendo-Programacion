// Comprueba que haya texto antes de acceder a la posición cero.
using System;

Console.Write("Nombre completo: ");
string nombre = Console.ReadLine() ?? "";

if (nombre.Length == 0)
{
    Console.WriteLine("Error: nombre vacio");

    return 1;
}

Console.WriteLine($"Longitud: {nombre.Length}");
Console.WriteLine($"Primera letra: {nombre[0]}");

return 0;
