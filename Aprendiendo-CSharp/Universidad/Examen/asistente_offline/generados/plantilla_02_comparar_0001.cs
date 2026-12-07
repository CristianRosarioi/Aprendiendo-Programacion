// Enunciado: Comparar dos numeros enteros. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int primero = 0;
        int segundo = 0;

        // Valores que vamos a comparar.
        Console.Write("Dos enteros: ");
        primero = int.Parse(LeerPalabra());
        segundo = int.Parse(LeerPalabra());

        if (primero > segundo)
        {
            Console.WriteLine("Primero mayor");
        }
        else if (primero < segundo)
        {
            Console.WriteLine("Primero menor");
        }
        else
        {
            Console.WriteLine("Iguales");
        }

        // No es mayor ni menor.
        // == seria comparar igualdad; = cambiaria un valor.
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
