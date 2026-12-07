// Escribir un programa que le solicite al usuario introducir su nombre (utilice una variable tipo char -arreglo de char [30]- para almacenar el valor) y la edad (puede almacenarla en una variable tipo int) e imprima “Hola nombre, usted tiene XX años”, donde nombre representa el dato leído por teclado y XX la edad. Considere que la persona puede tener dos nombres (ver cin.getline() y cin.ignore()).
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string nombre = "";
        int edad = 0;

        Console.Write("Ingrese su nombre: ");
        nombre = (Console.ReadLine() ?? "");

        if (nombre.Length >= 30)
            nombre = nombre[..(30 - 1)];

        // Leer el nombre completo, incluyendo espacios
        Console.Write("Ingrese su edad: ");
        edad = int.Parse(LeerPalabra());
        Console.WriteLine($"Hola {nombre}, usted tiene {edad} años.");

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
