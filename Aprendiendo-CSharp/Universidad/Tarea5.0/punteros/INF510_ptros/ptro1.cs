// Sigue los datos desde el mensaje «La direccion almacenada en el puntero es py» hasta «z(*py + w) Esta inicializada co».
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

float[] x = { 34.56f };
float[] py = x;
float[][] ppy = { py };  // Primer índice: referencia; segundo índice: valor.

Console.WriteLine("\nLa direccion almacenada en el puntero es py = x[0]");
Console.WriteLine($"\nEl valor almacenado en la direccion en el py es *py = {py[0]:g6}");
Console.WriteLine("\nEl puntero tiene su propia direccion, que es &py = py[0]");
Console.WriteLine("\nEl ppy contiene la direccion &py = py[0]");
Console.WriteLine("\n*ppy accesa a la direccion almacenada por py, *ppy = x[0]");
Console.WriteLine($" **ppy accesa al contenido almacenado en la direccion por py, **ppy= {ppy[0][0]:g6}");

float w = 123.45f;
float z = py[0] + w;

Console.WriteLine($"\n z(*py + w) Esta inicializada con: {z:g6}");
