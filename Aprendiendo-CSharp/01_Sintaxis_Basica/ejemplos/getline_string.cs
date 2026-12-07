using System;

Console.Write("Introduzca su nombre completo: ");

// ReadLine conserva los espacios entre nombre y apellidos.
string nombre = Console.ReadLine() ?? "";

Console.WriteLine("\n\nSu nombre completo es: " + nombre);
