// Enunciado: Leer edad y nombre completo, mostrar longitud y primer carácter. Conceptos: string, getline, cin.ignore, size, at e índices desde cero. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int edad = 0;

        // Lectura previa para estudiar cómo se combina cin con getline.
        string nombre = "";

        // Almacena la línea completa, incluidos los espacios.
        Console.Write("Edad: ");
        edad = int.Parse(LeerPalabra());

        // cin >> deja el ENTER en la entrada; ignore() consume un carácter.
        // Se supone que después de la edad viene directamente ENTER.
        Console.Read();
        Console.Write("Nombre completo: ");
        nombre = (Console.ReadLine() ?? "");

        // cin >> nombre solo leería hasta el primer espacio.
        Console.WriteLine($"Edad: {edad}, longitud: {nombre.Length}");

        // at(0) obtiene el primer carácter; una cadena vacía no tiene índice 0.
        if (!(nombre.Length == 0))
        {
            Console.WriteLine($"Primer caracter: {nombre[0]}");
        }
        else
        {
            Console.WriteLine("El nombre esta vacio; no tiene primer caracter.");
        }

        // size() mide unidades de almacenamiento (bytes en UTF-8), no letras Unicode.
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
