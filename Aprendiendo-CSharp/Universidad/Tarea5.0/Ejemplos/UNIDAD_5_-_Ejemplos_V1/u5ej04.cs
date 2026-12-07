// Sigue validaOperador, opera en el programa y observa la salida «Operador incorrecto!».
using System;

class Programa
{
    const int SUMA = 1;
    const int RESTA = 2;
    const int MULTIPLICA = 3;
    const int DIVIDE = 4;
    const int ERROR = 99;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int CANT_ARGUMENTOS = 4;
        double numA = 0;
        double numB = 0;
        string operadorStr = "";
        int operador = 0;

        if (Environment.GetCommandLineArgs().Length == CANT_ARGUMENTOS)
        {
            operadorStr = Environment.GetCommandLineArgs()[2];
            operador = validaOperador(operadorStr);

            if (operador != ERROR)
            {
                numA = double.Parse(Environment.GetCommandLineArgs()[1]);

                // convierte a numero de punto flotante, atoi a entero
                numB = double.Parse(Environment.GetCommandLineArgs()[3]);

                // convierte a numero de punto flotante, atoi a entero
                Console.WriteLine($"{opera(numA, numB, operador):g6}");
            }
            else
            {
                Console.WriteLine("Operador incorrecto!\n\nUso: u5ej02 <numero> + <numero>");
            }
        }
        else
        {
            Console.WriteLine("Numero incorrecto de argumentos!\n\nUso: u5ej02 <numero> + <numero>");
        }

        return 0;
    }

    static int validaOperador(string operador)
    {
        char op = operador[0];
        int resultado = 99;

        if (op == '+')
        {
            resultado = SUMA;
        }
        else if (op == '-')
        {
            resultado = RESTA;
        }
        else if (op == 'x' || op == 'X')
        {
            resultado = MULTIPLICA;
        }
        else if (op == '/')
        {
            resultado = DIVIDE;
        }
        else
        {
            resultado = ERROR;
        }

        return resultado;
    }

    static double opera(double a, double b, int operador)
    {
        double resultado = 0;

        if (operador == SUMA)
        {
            resultado = a + b;
        }
        else if (operador == RESTA)
        {
            resultado = a - b;
        }
        else if (operador == MULTIPLICA)
        {
            resultado = a * b;
        }
        else if (operador == DIVIDE)
        {
            resultado = a / b;
        }

        return resultado;
    }

}
