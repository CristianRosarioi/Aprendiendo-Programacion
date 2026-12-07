// Sigue los datos desde el mensaje «> Entre numeros reales, CTRL+Z termina» hasta «La suma de los reales suplidos es».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double[] a = new double[10000];

        // Declara un array de size fijo de 10000 doubles
        int indice = 0;

        Console.WriteLine("\n\n => Entre numeros reales, CTRL+Z termina\n");

        while (true)
        {
            bool datoValido1 = true;

            try
            {
                a[indice] = double.Parse(LeerPalabra());
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido1 = false;
            }

            if (!(datoValido1))
            {
                break;
            }

            indice++;
        }

        double suma = 0;

        for (int i = 0; i < indice; i++)
        {
            suma = suma + a[i];

            // Acumula los valores a[i]
        }

        Console.WriteLine($"La suma de los reales suplidos es: {suma:g6}");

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
