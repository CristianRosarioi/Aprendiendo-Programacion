// Necesario para limpiar cin con seguridad
using System;
using System.Collections.Generic;

class Programa
{
    static void limpiarEntrada()
    {
        DescartarLinea();
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        // Reemplazo multiplataforma y estándar para limpiar la pantalla
        Console.Write("\u001b[2J\u001b[1;1H");

        List<float> v1 = new();
        List<float> v2 = new();
        List<float> v3 = new();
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

        limpiarEntrada();
        Console.WriteLine("\nData en el vector v1 es: ");

        iter1 = 0;

        while (iter1 != v1.Count)
        {
            Console.Write($"{v1[iter1]:g6}  ");

            iter1++;
        }

        Console.WriteLine();

        // --- Llenado de v2 ---
        Console.WriteLine("\nENTRE VALORES REALES PARA VEC2. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n");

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

        limpiarEntrada();
        Console.WriteLine("\nData en el vector v2 es: ");

        iter1 = 0;

        while (iter1 != v2.Count)
        {
            Console.Write($"{v2[iter1]:g6}  ");

            iter1++;
        }

        Console.WriteLine();

        // --- DEMOSTRACIÓN DE: capacity(), clear(), empty, pop_back(), size() ---
        Console.WriteLine($"\nLa capacity del vector v1 es: {v1.Capacity}");
        Console.WriteLine($"    El size del vector v1 es: {v1.Count}");
        v1.Clear();

        // Elimina todos los elementos de v1
        Console.WriteLine("\n--- vector v1 despues de clear() ---");
        Console.WriteLine($"La capacity del vector v1 es: {v1.Capacity}");
        Console.WriteLine($"    El size del vector v1 es: {v1.Count}");

        if (v1.Count == 0)
        {
            // Equivalente a v1.empty() == true
            Console.WriteLine("Es que esta vacio de verdad, zoqueta !!");
        }

        // CONTROL DE SEGURIDAD: Evita un crash si v2 se encuentra vacío
        Console.WriteLine("\n--- Manipulando el final de v2 ---");

        if (!(v2.Count == 0))
        {
            Console.WriteLine($"El ultimo elemento en v2 es : {v2[^1]:g6}");
            v2.RemoveAt(v2.Count - 1);

            // Elimina el último elemento
            if (!(v2.Count == 0))
            {
                Console.WriteLine($"Despues de pop_back(), El nuevo ultimo elemento en v2 es : {v2[^1]:g6}");
            }
            else
            {
                Console.WriteLine("Despues de pop_back(), el vector v2 ha quedado completamente vacio.");
            }
        }
        else
        {
            Console.WriteLine("[Aviso]: v2 esta vacio. No se puede usar back() ni pop_back().");
        }

        // --- Llenado de v3 ---
        Console.WriteLine("\nENTRE VALORES REALES PARA V3. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter): \n");

        while (true)
        {
            bool datoValido3 = true;

            try
            {
                real = float.Parse(LeerPalabra());
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido3 = false;
            }

            if (!(datoValido3))
            {
                break;
            }

            v3.Add(real);
        }

        limpiarEntrada();
        Console.WriteLine("\nData en el vector v3: ");

        iter2 = 0;

        while (iter2 != v3.Count)
        {
            Console.Write($"{v3[iter2]:g6} ");

            iter2++;
        }

        Console.Write("\n\n");

        // --- DEMOSTRACIÓN DE: swap() ---
        (v2, v3) = (v3, v2);

        // Intercambia de forma eficiente los contenidos de v2 y v3
        Console.Write("DATOS EN LOS VECTORES DESPUES DEL swap:\n");
        Console.WriteLine("Data en el vector v2: ");

        iter3 = 0;

        while (iter3 != v2.Count)
        {
            Console.Write($"{v2[iter3]:g6} ");

            iter3++;
        }

        Console.WriteLine("\nData en el vector v3: ");

        iter2 = 0;

        while (iter2 != v3.Count)
        {
            Console.Write($"{v3[iter2]:g6} ");

            iter2++;
        }

        Console.Write("\n\n");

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
