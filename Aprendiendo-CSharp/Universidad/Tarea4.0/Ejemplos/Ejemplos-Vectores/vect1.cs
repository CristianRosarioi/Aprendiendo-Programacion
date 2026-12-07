// Sigue los datos desde el mensaje «La cantidad maxima de elementos que este vector puede almacenar es» hasta «EL VECTOR ESTA VACIO !!».
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        // Reemplazo multiplataforma y estándar para limpiar la pantalla
        Console.Write("\u001b[2J\u001b[1;1H");
        Console.WriteLine("\n");

        List<float> v1 = new();
        float real = 0;

        // max_size()
        Console.WriteLine($"La cantidad maxima de elementos que este vector puede almacenar es:\n {Array.MaxLength.ToString()} Elementos de tipo float, !! Ei diablo !!\n\nCARGA DE ELEMENTOS EN EL ARREGLO\nENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter):\n");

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

        // size()
        Console.WriteLine($"\nLa cantidad actual de elementos en el vector es: {v1.Count}\nLos cuales son: \n");

        // --- ACCESO SEGURO ---
        // Usamos size_t para evitar advertencias de comparación entre enteros con y sin signo
        int j = 0;

        while (j < v1.Count)
        {
            Console.Write($"{v1[j]:g6},  ");

            j++;
        }

        // Control de seguridad: front() y back() provocan comportamiento indefinido si el vector está vacío
        if (!(v1.Count == 0))
        {
            Console.WriteLine($"\n\nEl elemento (i= 0, n = 1) es at(0) = {v1[0]:g6}\n\nEl primer elemento en el vector es: {v1[0]:g6}\n\nEl ultimo elemento en el vector es: {v1[^1]:g6}\n");
        }
        else
        {
            Console.WriteLine("\n\nEL VECTOR ESTA VACIO !!");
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

}
