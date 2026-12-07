using System;

Console.WriteLine("INTRODUZCA LOS SIGUIENTES DATOS\n");
Console.Write("Nombre  : ");

// El ejemplo original lee una sola palabra para cada dato.
string nombre = (Console.ReadLine() ?? "").Split()[0];
Console.Write("Apellido: ");
string apellido = (Console.ReadLine() ?? "").Split()[0];

Console.WriteLine("\n\nSu nombre completo es: " + nombre + " " + apellido);
