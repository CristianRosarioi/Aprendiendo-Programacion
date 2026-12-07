// Guarda el teléfono como texto para conservar ceros iniciales.
using System;
using System.IO;

try
{
    using (var salida = new StreamWriter("contactos.txt"))
    {
        for (int i = 0; i < 3; i++)
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? "";
            Console.Write("Telefono: ");
            string telefono = Console.ReadLine() ?? "";
            salida.WriteLine($"{nombre} {telefono}");
        }
    }

    foreach (string linea in File.ReadLines("contactos.txt"))
        Console.WriteLine(linea);
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException)
{
    Console.WriteLine("No se pudo acceder al archivo");

    return 1;
}

return 0;
