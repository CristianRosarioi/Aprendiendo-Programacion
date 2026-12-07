// Calculadora con argumentos de linea de comandos
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double numero1 = 0;
        double numero2 = 0;
        double resultado = 0;
        char operacion = '\0';

        // Verificar cantidad de argumentos
        if (Environment.GetCommandLineArgs().Length != 4)
        {
            Console.WriteLine("Uso: calculadora numero1 operacion numero2");

            return 1;
        }

        // Convertir los argumentos a numeros
        numero1 = double.Parse(Environment.GetCommandLineArgs()[1]);
        operacion = Environment.GetCommandLineArgs()[2][0];
        numero2 = double.Parse(Environment.GetCommandLineArgs()[3]);

        // Seleccionar la operacion
        if (operacion == '+')
        {
            resultado = sumar(numero1, numero2);
        }
        else if (operacion == '-')
        {
            resultado = restar(numero1, numero2);
        }
        else if (operacion == '*')
        {
            resultado = multiplicar(numero1, numero2);
        }
        else if (operacion == '/')
        {
            if (numero2 == 0)
            {
                Console.WriteLine("Error: division entre cero.");

                return 1;
            }

            resultado = dividir(numero1, numero2);
        }
        else
        {
            Console.WriteLine("Operacion no valida.");

            return 1;
        }

        Console.WriteLine($"Resultado: {resultado:g6}");

        return 0;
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

}
