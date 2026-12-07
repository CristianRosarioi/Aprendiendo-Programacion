// Enunciado: Leer dos enteros hasta que el primero sea menor que el segundo. Conceptos: while, comparación >= y validación antes de continuar. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int inicio = 0;

        // Primer extremo que debe resultar estrictamente menor.
        int final = 0;

        // Segundo extremo del intervalo.
        Console.Write("Inicio y final: ");
        inicio = int.Parse(LeerPalabra());
        final = int.Parse(LeerPalabra());

        // >= incluye los extremos iguales, que tampoco forman intervalo válido.
        while (inicio >= final)
        {
            Console.Write("Intervalo invalido; escriba inicio < final: ");
            inicio = int.Parse(LeerPalabra());
            final = int.Parse(LeerPalabra());

            // Cambiar ambos permite corregir cualquiera.
        }

        // Al salir del while sabemos que inicio < final.
        Console.WriteLine($"Intervalo valido: [{inicio}, {final}]");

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
