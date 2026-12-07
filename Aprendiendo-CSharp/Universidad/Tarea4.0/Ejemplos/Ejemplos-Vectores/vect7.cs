// Necesario para limpiar cin con seguridad
using System;
using System.Collections.Generic;
using System.Linq;

class Programa
{
    static void limpiarEntrada()
    {
        DescartarLinea();
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        // Reemplazo estándar multiplataforma para limpiar la pantalla
        Console.Write("\u001b[2J\u001b[1;1H");

        List<float> v1 = new();
        List<float> v2 = new();
        int iter1 = 0;
        int iter2 = 0;
        int iter3 = 0;
        float real = 0;

        // --- Llenado de v1 ---
        Console.WriteLine("ENTRE VALORES REALES PARA V1. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux + Enter):\n");

        while (true)
        {
            bool datoValido1 = true;

            try
            {
                real = float.Parse(LeerPalabra());
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido1 = false;
            }

            if (!(datoValido1))
            {
                break;
            }

            v1.Add(real);
        }

        Console.WriteLine("\nData en el vector v1 es: ");

        iter1 = 0;

        while (iter1 != v1.Count)
        {
            Console.Write($"{v1[iter1]:g6}  ");

            iter1++;
        }

        Console.WriteLine();

        // --- Llenado de v2 ---
        limpiarEntrada();

        // Limpieza del flujo heredado del primer ciclo
        Console.WriteLine("\nENTRE VALORES REALES PARA V2. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n");

        while (true)
        {
            bool datoValido2 = true;

            try
            {
                real = float.Parse(LeerPalabra());
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido2 = false;
            }

            if (!(datoValido2))
            {
                break;
            }

            v2.Add(real);
        }

        Console.WriteLine("\nData en el vector v2 es: ");

        iter1 = 0;

        while (iter1 != v2.Count)
        {
            Console.Write($"{v2[iter1]:g6}  ");

            iter1++;
        }

        Console.WriteLine();

        // --- USO DE assign() ---
        // CONTROL DE SEGURIDAD: Evita un volcado de memoria si v1 tiene menos de 4 elementos
        Console.WriteLine("\n--- Aplicando v1.assign() ---");

        if (v1.Count >= 4)
        {
            // Reemplaza el contenido de v1 por el rango desde el índice 1 hasta el 3 (el límite superior es exclusivo)
            v1 = v1.GetRange(0 + 1, (0 + 4) - (0 + 1));

            Console.WriteLine("Data en el vector v1 (sub-rango copiado): ");

            iter2 = 0;

            while (iter2 != v1.Count)
            {
                Console.Write($"{v1[iter2]:g6} ");

                iter2++;
            }
        }
        else
        {
            Console.WriteLine("[Aviso]: v1 tiene menos de 4 elementos. No se pudo extraer el rango de forma segura.");
        }

        Console.Write("\n\n");

        // Asigna al vector v2 exactamente 5 elementos, todos inicializados con el valor 7
        v2 = Enumerable.Repeat((float)(7), 5).ToList();

        Console.WriteLine("Data en el vector v2 (asignacion explicita de 5 sietes): ");

        iter3 = 0;

        while (iter3 != v2.Count)
        {
            Console.Write($"{v2[iter3]:g6} ");

            iter3++;
        }

        Console.WriteLine();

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

    static void DescartarLinea() => Console.ReadLine();
}
