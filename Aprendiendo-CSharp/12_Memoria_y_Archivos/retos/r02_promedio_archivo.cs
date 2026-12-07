// Si no existe el archivo, crea el ejemplo del enunciado; respeta las notas ya guardadas.
using System;
using System.Globalization;
using System.IO;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const string ruta = "notas.txt";

try
{
    if (!File.Exists(ruta))
        File.WriteAllLines(ruta, new[] { "Cristian 8.5", "Ana 9.0", "Luis 7.5" });

    string[] datos = File.ReadAllText(ruta).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

    double suma = 0;
    int cantidad = 0;

    for (int i = 1; i < datos.Length; i += 2)
    {
        suma += double.Parse(datos[i]);
        cantidad++;
    }

    if (cantidad > 0)
        Console.WriteLine($"Promedio: {suma / cantidad:g6}");
    else
        Console.WriteLine("Sin notas");
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or FormatException)
{
    Console.WriteLine("No se pudieron leer las notas");

    return 1;
}

return 0;
