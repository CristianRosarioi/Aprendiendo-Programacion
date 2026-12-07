// Sigue mostrarMenu, sumar, restar, multiplicar, dividir en el programa y observa la salida «Seleccione una opcio».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int opcion = 0;
        double numero1 = 0;
        double numero2 = 0;
        double resultado = 0;

        do
        {
            mostrarMenu();
            Console.Write("Seleccione una opcion: ");
            opcion = int.Parse(LeerPalabra());

            while ((opcion < 0) || (opcion > 4))
            {
                Console.Write("Opcion invalida: ");
                opcion = int.Parse(LeerPalabra());
            }

            if (opcion != 0)
            {
                Console.Write("Introduzca el primer numero: ");
                numero1 = double.Parse(LeerPalabra());
                Console.Write("Introduzca el segundo numero: ");
                numero2 = double.Parse(LeerPalabra());

                if (opcion == 1)
                {
                    resultado = sumar(numero1, numero2);
                }
                else if (opcion == 2)
                {
                    resultado = restar(numero1, numero2);
                }
                else if (opcion == 3)
                {
                    resultado = multiplicar(numero1, numero2);
                }
                else if (opcion == 4)
                {
                    while (numero2 == 0)
                    {
                        Console.WriteLine("No se puede dividir entre cero.");
                        Console.Write("Introduzca otro divisor: ");
                        numero2 = double.Parse(LeerPalabra());
                    }

                    resultado = dividir(numero1, numero2);
                }

                Console.WriteLine($"Resultado: {resultado:g6}");
            }
        }
        while (opcion != 0);

        Console.WriteLine("Programa finalizado.");

        return 0;
    }

    static void mostrarMenu()
    {
        Console.WriteLine("\nCALCULADORA");
        Console.WriteLine("1. Sumar");
        Console.WriteLine("2. Restar");
        Console.WriteLine("3. Multiplicar");
        Console.WriteLine("4. Dividir");
        Console.WriteLine("0. Salir");
    }

    static double sumar(double a, double b)
    {
        return a + b;
    }

    static double restar(double a, double b)
    {
        return a - b;
    }

    static double multiplicar(double a, double b)
    {
        return a * b;
    }

    static double dividir(double a, double b)
    {
        return a / b;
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
