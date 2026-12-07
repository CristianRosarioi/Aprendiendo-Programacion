// Juego: Piedra, Papel o Tijera
using System;

class Programa
{
    const char PIEDRA = 'P';
    const char PAPEL = 'A';
    const char TIJERA = 'T';
    const char SALIR = 'S';

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        char opcionUsuario = '\0';
        char opcionComputadora = '\0';
        string resultado = "";

        // Inicializar los numeros aleatorios
        // El generador de números aleatorios ya se inicializa al arrancar.
        do
        {
            displayMenu();
            opcionUsuario = LeerLetra();

            // Convertir a mayuscula
            opcionUsuario = char.ToUpperInvariant(opcionUsuario);

            // Validar la opcion
            while (!(inputOK(opcionUsuario)))
            {
                Console.Write("Opcion no valida. Intente de nuevo: ");
                opcionUsuario = LeerLetra();

                opcionUsuario = char.ToUpperInvariant(opcionUsuario);
            }

            if (opcionUsuario != SALIR)
            {
                // Generar la opcion de la computadora
                opcionComputadora = getComputerOption();

                // Mostrar las selecciones
                Console.Write("Usted eligio: ");

                if (opcionUsuario == PIEDRA)
                {
                    Console.WriteLine("Piedra");
                }
                else if (opcionUsuario == PAPEL)
                {
                    Console.WriteLine("Papel");
                }
                else
                {
                    Console.WriteLine("Tijera");
                }

                Console.Write("La computadora eligio: ");

                if (opcionComputadora == PIEDRA)
                {
                    Console.WriteLine("Piedra");
                }
                else if (opcionComputadora == PAPEL)
                {
                    Console.WriteLine("Papel");
                }
                else
                {
                    Console.WriteLine("Tijera");
                }

                // Comparar las opciones
                resultado = checkOptions(opcionUsuario, opcionComputadora);

                Console.WriteLine($"Resultado: {resultado}");
                Console.WriteLine();
            }
        }
        while (opcionUsuario != SALIR);

        Console.WriteLine("Gracias por jugar.");

        return 0;
    }

    static void displayMenu()
    {
        Console.WriteLine("===== PIEDRA, PAPEL O TIJERA =====");
        Console.WriteLine("P - Piedra");
        Console.WriteLine("A - Papel");
        Console.WriteLine("T - Tijera");
        Console.WriteLine("S - Salir");
        Console.Write("Opcion: ");
    }

    static char getComputerOption()
    {
        int numero = Random.Shared.Next() % 3;

        if (numero == 0)
        {
            return PIEDRA;
        }
        else if (numero == 1)
        {
            return PAPEL;
        }
        else
        {
            return TIJERA;
        }
    }

    static string checkOptions(char usuario, char computadora)
    {
        if (usuario == computadora)
        {
            return "Empate :|";
        }

        if ((((usuario == PIEDRA) && (computadora == TIJERA)) || ((usuario == TIJERA) && (computadora == PAPEL))) || ((usuario == PAPEL) && (computadora == PIEDRA)))
        {
            return "Gano! :)";
        }

        return "Perdio :(";
    }

    static bool inputOK(char opcion)
    {
        if ((((opcion == PIEDRA) || (opcion == PAPEL)) || (opcion == TIJERA)) || (opcion == SALIR))
        {
            return true;
        }

        return false;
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
