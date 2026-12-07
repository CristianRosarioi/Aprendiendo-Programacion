// Sigue los datos desde el mensaje «Entre un caracter a buscar».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string msj = "Vive como si fueras a morir manana, ";

        msj += "aprende como si fueras a vivir para siempre.";

        char letra = '\0';
        int posicion = 0;
        int cnt = 0;

        Console.Write("Entre un caracter a buscar: ");
        letra = LeerLetra();

        posicion = msj.IndexOf(letra);

        while ((posicion != -1) && (posicion + 1 < msj.Length))
        {
            cnt++;
            posicion = msj.IndexOf(letra, posicion + 1);
        }

        Console.Write($"Hay {cnt} {letra} en la cadena.\n");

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

    static char LeerLetra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        return (char)Console.Read();
    }
}
