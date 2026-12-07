// Enunciado: Mostrar la tabla del número leído desde 1 hasta 10. Conceptos: for, variable de control, multiplicación. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int numero = 0;

        // Es el número cuya tabla queremos estudiar.
        Console.Write("Numero para la tabla: ");
        numero = int.Parse(LeerPalabra());

        // 1 inicia la tabla; <= 10 incluye el último factor; ++ suma 1.
        for (int factor = 1; factor <= 10; factor++)
        {
            Console.WriteLine($"{numero} x {factor} = {numero * factor}");
        }

        // Cuando factor llega a 11, termina el recorrido.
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
