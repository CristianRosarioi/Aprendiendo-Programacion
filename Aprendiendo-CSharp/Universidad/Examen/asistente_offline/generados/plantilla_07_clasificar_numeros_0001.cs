// Enunciado: Leer N enteros y contar positivos, negativos y ceros. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int cantidad = 0;

        // Numero de lecturas que se realizaran.
        int positivos = 0;
        int negativos = 0;
        int ceros = 0;

        // Contadores en cero.
        int suma = 0;

        // Acumulador en cero: elemento neutro de la suma.
        Console.Write("Cantidad positiva: ");
        cantidad = int.Parse(LeerPalabra());

        while (cantidad <= 0)
        {
            Console.Write("Debe ser positiva. Otra cantidad: ");
            cantidad = int.Parse(LeerPalabra());
        }

        for (int i = 0; i < cantidad; i++)
        {
            // N lecturas, desde 0 hasta N-1.
            int numero = 0;

            // Valor actual; se lee antes de usarlo.
            Console.Write("Numero: ");
            numero = int.Parse(LeerPalabra());

            suma += numero;

            // Acumula el valor, no solamente uno.
            if (numero > 0)
            {
                positivos++;
            }
            else if (numero < 0)
            {
                negativos++;
            }
            else
            {
                ceros++;
            }

            // Cada dato pertenece a una sola categoria.
        }

        Console.WriteLine($"Positivos: {positivos}, negativos: {negativos}, ceros: {ceros}, suma: {suma}");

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
