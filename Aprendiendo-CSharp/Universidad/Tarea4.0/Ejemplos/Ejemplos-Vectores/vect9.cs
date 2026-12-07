// Necesario para limpiar cin de forma robusta
using System;
using System.Collections.Generic;

class Programa
{
    static void limpiarEntrada()
    {
        // Restablece el estado de cin (quita el estado de error/EOF)
        DescartarLinea();

        // Descarta todo el búfer restante hasta el salto de línea
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        // Reemplazo multiplataforma para limpiar la pantalla (Secuencia ANSI)
        Console.Write("\u001b[2J\u001b[1;1H");

        List<float> vec1 = new();
        List<float> vec2 = new();
        List<float> vec3 = new();
        int iter1 = 0;
        int iter2 = 0;
        float real = 0;

        // --- Llenado de vec1 ---
        Console.WriteLine("ENTRE VALORES REALES PARA VEC1. PARA TERMINAR (Ctrl+Z en Win o Ctrl+D en Linux + Enter):\n");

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

            vec1.Add(real);
        }

        limpiarEntrada();

        // Limpieza indispensable para poder volver a usar cin
        // --- Llenado de vec2 ---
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

            vec2.Add(real);
        }

        limpiarEntrada();

        // --- Llenado de vec3 ---
        Console.WriteLine("\nENTRE VALORES REALES PARA VEC3. PARA TERMINAR (Ctrl+Z o Ctrl+D + Enter):\n");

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

            vec3.Add(real);
        }

        // Limpiar pantalla antes de mostrar resultados
        Console.Write("\u001b[2J\u001b[1;1H");

        // Imprimir vec1 (Usando iterador manual con while)
        Console.WriteLine("Data en el vector vec1 es: ");

        iter1 = 0;

        while (iter1 != vec1.Count)
        {
            Console.Write($"{vec1[iter1]:g6}  ");

            iter1++;
        }

        // Imprimir vec2 (Usando iterador manual con while)
        Console.WriteLine("\n\nData en el vector vec2 es: ");

        iter1 = 0;

        while (iter1 != vec2.Count)
        {
            Console.Write($"{vec2[iter1]:g6}  ");

            iter1++;
        }

        // Imprimir vec3 (Usando iterador en ciclo for)
        Console.WriteLine("\n\nData en el vector vec3: ");

        iter2 = 0;

        while (iter2 != vec3.Count)
        {
            Console.Write($"{vec3[iter2]:g6} ");

            iter2++;
        }

        Console.Write("\n\n");

        // --- OPERACIONES DE COMPARACIÓN ---
        Console.WriteLine("OPERACIONES DE COMPARACION ENTRE VECTORES\n");

        if (Comparar(vec1, vec2) != 0)
        {
            Console.WriteLine("vec1 no es igual a vec2 ");
        }
        else
        {
            Console.WriteLine("vec1 es igual a vec2 ");
        }

        if (Comparar(vec1, vec3) == 0)
        {
            Console.WriteLine("vec1 es igual a vec3");
        }
        else
        {
            Console.WriteLine("vec1 no es igual a vec3 ");
        }

        if (Comparar(vec1, vec2) < 0)
        {
            Console.WriteLine("vec1 es menor que vec2 ");
        }
        else
        {
            Console.WriteLine("vec1 no es menor que vec2");
        }

        if (Comparar(vec2, vec1) > 0)
        {
            Console.WriteLine("vec2 es mayor que vec1");
        }
        else
        {
            Console.WriteLine("vec2 no es mayor que vec1 ");
        }

        if (Comparar(vec2, vec1) >= 0)
        {
            Console.WriteLine("vec2 es mayor o igual que vec1");
        }
        else
        {
            Console.WriteLine("vec2 no es mayor o igual que vec1 ");
        }

        if (Comparar(vec1, vec2) <= 0)
        {
            Console.WriteLine("vec1 es menor o igual que vec2 ");
        }
        else
        {
            Console.WriteLine("vec1 no es menor o igual que vec2");
        }

        if (Comparar(vec1, vec2) > 0)
        {
            Console.WriteLine("vec1 es mayor que vec2 ");
        }
        else
        {
            Console.WriteLine("vec1 es menor o igual que vec2");
        }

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
    static int Comparar(List<float> a, List<float> b)
    {
        for (int i = 0; i < Math.Min(a.Count, b.Count); i++)
        {
            int orden = a[i].CompareTo(b[i]);

            if (orden != 0)
                return orden;
        }

        return a.Count.CompareTo(b.Count);
    }
}
