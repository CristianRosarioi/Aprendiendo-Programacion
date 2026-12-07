// Cierra la escritura antes de abrir el mismo archivo para leerlo.
using System;
using System.IO;

try
{
    File.WriteAllLines("notas.txt", new[] { "Cristian 8.5", "Ana 9.0" });
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException)
{
    Console.WriteLine("No se pudo crear el archivo");

    return 1;
}

try
{
    using var entrada = new System.IO.StreamReader("notas.txt");

    Console.WriteLine("Contenido de notas.txt:");

    string? linea;

    while ((linea = entrada.ReadLine()) != null)
        Console.WriteLine(linea);
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException)
{
    Console.WriteLine("No se pudo abrir el archivo");

    return 1;
}

return 0;
