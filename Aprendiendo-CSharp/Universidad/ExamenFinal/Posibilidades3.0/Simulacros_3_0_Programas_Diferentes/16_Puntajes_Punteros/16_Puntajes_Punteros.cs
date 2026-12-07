// SIMULACRO 16 - ANALISIS DE PUNTAJES CON MEMORIA DINAMICA Pedir N notas, mostrarlas, calcular promedio, mayor, menor y ordenar. Practica: int*, new[], delete[], aritmetica de punteros, funciones, switch.
using System;
using System.IO;

class Programa
{
    static void leerPuntajes(int[] p, int cantidad)
    {
        for (int i = 0; i < cantidad; i++)
        {
            int valor = 0;

            Console.Write($"Puntaje {i + 1} (0-100): ");
            valor = int.Parse(LeerPalabra());

            while ((valor < 0) || (valor > 100))
            {
                Console.Write("Introduzca un valor entre 0 y 100: ");
                valor = int.Parse(LeerPalabra());
            }

            p[i] = valor;

            // Equivale a p[i]; usa indireccion del puntero
        }
    }

    static void mostrar(int[] p, int cantidad)
    {
        for (int i = 0; i < cantidad; i++)
        {
            Console.Write($"{p[i]} ");
        }

        Console.WriteLine();
    }

    static double promedio(int[] p, int cantidad)
    {
        int suma = 0;

        for (int i = 0; i < cantidad; i++)
        {
            suma += p[i];
        }

        return (double)(suma) / cantidad;
    }

    static void extremos(int[] p, int cantidad)
    {
        int mayor = p[0];
        int menor = p[0];

        for (int i = 1; i < cantidad; i++)
        {
            if (p[i] > mayor)
            {
                mayor = p[i];
            }

            if (p[i] < menor)
            {
                menor = p[i];
            }
        }

        Console.WriteLine($"Mayor: {mayor} | Menor: {menor}");
    }

    static void ordenar(int[] p, int cantidad)
    {
        // Ordenamiento burbuja en el mismo arreglo dinamico
        for (int i = 0; i < cantidad - 1; i++)
        {
            for (int j = 0; j < cantidad - 1 - i; j++)
            {
                if (p[j] > p[j + 1])
                {
                    int temporal = p[j];

                    p[j] = p[j + 1];
                    p[j + 1] = temporal;
                }
            }
        }

        Console.Write("Arreglo ordenado.\n");
    }

    static void guardar(int[] p, int cantidad)
    {
        StreamWriter? archivo = Abrir_w("puntajes.txt");

        if (archivo == null)
        {
            Console.Write("Error al guardar.\n");

            return;
        }

        archivo!.Write($"Cantidad: {cantidad}\n");

        for (int i = 0; i < cantidad; i++)
        {
            archivo!.Write($"{p[i]}\n");
        }

        archivo!.Write($"Promedio: {promedio(p, cantidad):F2}\n");
        archivo?.Dispose();
        Console.Write("Resultados guardados.\n");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int cantidad = 0;

        Console.Write("¿Cuantos puntajes (1-100)? ");
        cantidad = int.Parse(LeerPalabra());

        while ((cantidad < 1) || (cantidad > 100))
        {
            Console.Write("Introduzca una cantidad entre 1 y 100: ");
            cantidad = int.Parse(LeerPalabra());
        }

        int[] puntajes = new int[cantidad];

        // Memoria reservada durante la ejecucion
        leerPuntajes(puntajes, cantidad);

        int opcion = 0;

        do
        {
            Console.Write("\n=== PUNTAJES ===\n1. Mostrar\n2. Promedio\n3. Mayor y menor\n4. Ordenar\n5. Guardar en archivo\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                mostrar(puntajes, cantidad);
            }
            else if (opcion == 2)
            {
                Console.WriteLine($"Promedio: {promedio(puntajes, cantidad):F2}");
            }
            else if (opcion == 3)
            {
                extremos(puntajes, cantidad);
            }
            else if (opcion == 4)
            {
                ordenar(puntajes, cantidad);
            }
            else if (opcion == 5)
            {
                guardar(puntajes, cantidad);
            }
            else if (opcion == 0)
            {
            }
            else
            {
                Console.Write("Opcion invalida.\n");
            }
        }
        while (opcion != 0);

        // La memoria se libera cuando el arreglo deja de tener referencias.
        // Liberar la memoria dinamica
        puntajes = Array.Empty<int>();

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

    static StreamWriter? Abrir_w(string nombre)
    {
        try
        {
            return new StreamWriter(nombre);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
