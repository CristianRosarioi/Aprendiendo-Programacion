// Sigue leeNumero, duplicaValor en el programa y observa la salida «Ese valor duplicado es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numero = new int[] { 0 };

        // Llama a leeNumero y pasa la direccion de memoria de numero
        leeNumero(numero);

        // Llama a duplicaValor y pasa la direccion de memoria de numero
        duplicaValor(numero);

        // Despliega el valor en numero
        Console.WriteLine($"Ese valor duplicado es {numero[0]}");

        return 0;
    }

    static void leeNumero(int[] pedir)
    {
        Console.Write("Entre un numero entero: ");
        pedir[0] = int.Parse(LeerPalabra());
    }

    static void duplicaValor(int[] val)
    {
        val[0] *= 2;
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
