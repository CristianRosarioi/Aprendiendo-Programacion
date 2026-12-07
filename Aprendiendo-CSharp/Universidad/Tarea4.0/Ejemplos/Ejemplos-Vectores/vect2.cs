// Práctica vect2: sigue los argumentos, los valores iniciales y el resultado del código.
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<float> v1 = new();
        int iter1 = 0;
        int iter2 = 0;

        // Eliminado iter3 que no se usaba
        float real = 0;

        // LIMPIAR PANTALLA DE FORMA ESTÁNDAR:
        // Envía una secuencia de escape ANSI para limpiar la terminal. Funciona en Windows, Linux y macOS.
        Console.Write("\u001b[2J\u001b[1;1H");
        Console.WriteLine("\nENTRE VALORES REALES. PARA TERMINAR, CTRL+Z DOS VECES (o CTRL+D en Linux/Mac):\n");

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

        // Accediendo al vector usando el iterator
        iter1 = 0;
        iter2 = v1.Count;

        int desplazamiento = iter2 - iter1;

        Console.Write($"\n\ndesplazamiento = iter2 - iter1: {desplazamiento}");
        Console.WriteLine("\nEl contenido actual del vector es: \n");

        iter1 = 0;

        // begin() retorna un puntero al primer elemento
        while (iter1 != v1.Count)
        {
            // end() retorna puntero a la posición (ultimo_elemento + 1)
            Console.Write($"{v1[iter1]:g6}  ");

            // el iterator puede ser "desreferenciado"
            iter1++;

            // el iterator puede ser incrementado
        }

        Console.WriteLine();

        // Salto de línea final para limpiar la salida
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
