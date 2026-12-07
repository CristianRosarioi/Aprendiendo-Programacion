// Copia un archivo byte por byte de contenido, incluidos los bytes nulos. No escribe la marca de fin de archivo.
using System;
using System.IO;

if (args.Length != 2)
{
    Console.Error.WriteLine("Uso: dotnet run --file copiar.cs -- origen destino");

    return 1;
}

try
{
    File.Copy(args[0], args[1], overwrite: true);

    return 0;
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine(error.Message);

    return 1;
}
