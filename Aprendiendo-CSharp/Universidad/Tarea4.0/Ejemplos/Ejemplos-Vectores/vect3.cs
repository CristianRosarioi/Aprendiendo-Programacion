// Práctica vect3: sigue los argumentos, los valores iniciales y el resultado del código.
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        // Reemplazo estándar y multiplataforma para "limpiar" la pantalla mediante secuencias de escape ANSI
        Console.Write("\u001b[2J\u001b[1;1H");

        List<float> v1 = new();
        int iter1 = 0;
        int iter2 = 0;
        float real = 0;

        Console.WriteLine("\nENTRE VALORES REALES. PARA TERMINAR (Presione Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter):\n");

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

        // Mostrando el contenido inicial del vector
        Console.Write("\n\nEl contenido actual del vector es: ");

        iter1 = 0;

        while (iter1 != v1.Count)
        {
            Console.Write($"{v1[iter1]:g6}  ");

            iter1++;
        }

        // INSERCIÓN SEGURA: Verificamos que el vector tenga al menos 2 elementos para avanzar el iterador
        iter2 = 0;

        if (v1.Count >= 2)
        {
            iter2 = iter2 + 2;

            // Apunta a la tercera posición de v1
        }
        else
        {
            iter2 = v1.Count;

            // Si hay menos de 2, inserta al final
        }

        // Al insertar, el método retorna un NUEVO iterador válido apuntando al elemento insertado
        v1.Insert(iter2, 123.456f);

        iter2 = iter2;

        // Mostrando el contenido después de la inserción
        Console.Write("\n\nEl contenido actual del vector es (despues de insertar 123.456): ");

        iter1 = 0;

        // Se vuelve a inicializar de forma segura
        while (iter1 != v1.Count)
        {
            Console.Write($"{v1[iter1]:g6}  ");

            iter1++;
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

}
