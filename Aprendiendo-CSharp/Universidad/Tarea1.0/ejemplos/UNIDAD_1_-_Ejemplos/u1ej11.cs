// Sigue los datos desde el mensaje «INICIO DE CAPTURA DE DATOS» hasta «Su nombre».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int TAMANO = 20;
        string nombre = "";
        int edad = 0;

        Console.WriteLine("INICIO DE CAPTURA DE DATOS\n");
        Console.Write("Edad  : ");
        edad = int.Parse(LeerPalabra());
        Console.Read();

        // ver aqui uso de cin.ignore
        Console.Write("Nombre: ");
        nombre = (Console.ReadLine() ?? "");

        if (nombre.Length >= TAMANO)
            nombre = nombre[..(TAMANO - 1)];

        Console.WriteLine($"\n\nSu nombre : {nombre}\n\nSu edad es: {edad}");

        return 0;
    }

    static string LeerPalabra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        if (Console.In.Peek() < 0)
            throw new System.IO.EndOfStreamException();

        string palabra = "";

        while (Console.In.Peek() >= 0 && !char.IsWhiteSpace((char)Console.In.Peek()))
            palabra += (char)Console.Read();

        return palabra;
    }

}
