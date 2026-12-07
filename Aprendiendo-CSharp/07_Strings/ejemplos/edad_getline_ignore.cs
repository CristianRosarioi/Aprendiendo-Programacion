// Observa qué queda en la entrada después de extraer un entero.
using System;

Console.WriteLine("INICIO DE CAPTURA DE DATOS\n");
Console.Write("Edad  : ");

// Leer solo los dígitos deja el separador disponible en Console.In.
while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek())) Console.Read();

string numero = "";

if (Console.In.Peek() == '-' || Console.In.Peek() == '+') numero += (char)Console.Read();

while (Console.In.Peek() >= 0 && char.IsAsciiDigit((char)Console.In.Peek()))
    numero += (char)Console.Read();

int edad = int.Parse(numero);

Console.Read();  // Equivale a ignore(): descarta exactamente un separador.
Console.Write("Nombre: ");
string nombre = Console.ReadLine() ?? "";

if (nombre.Length > 19) nombre = nombre[..19];

Console.WriteLine($"\n\nSu nombre : {nombre}\n\nSu edad es: {edad}");
