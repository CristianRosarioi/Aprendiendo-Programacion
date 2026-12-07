// Práctica u6ej17: sigue los argumentos, los valores iniciales y el resultado del código.
using System;

class Programa
{
    class Hotel
    {
        public string nombre = "";
        public int estrellas = 0;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string[] puntero = Array.Empty<string>();
        Hotel hotel = new Hotel { nombre = "Royalton", estrellas = 5 };
        string[] pelicula = new string[] { "Interstellar" };
        long valor = 1991;

        puntero = pelicula;

        // puntero = &valor;
        // puntero = &hotel;
        string[] textoPtr = puntero;

        Console.WriteLine($"{textoPtr[0]}");

        return 0;
    }

}
