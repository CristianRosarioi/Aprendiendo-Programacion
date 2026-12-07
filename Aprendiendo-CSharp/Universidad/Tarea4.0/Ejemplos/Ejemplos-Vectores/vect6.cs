// Sigue los datos desde el mensaje «ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter)».
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        // Reemplazo estándar multiplataforma para limpiar la pantalla
        Console.Write("\u001b[2J\u001b[1;1H");
        Console.WriteLine("\n");

        List<float> v1 = new();

        // Crea el objeto vector v1 de flotantes, vacío
        int iter1 = 0;
        int iter2 = 0;

        // Crea objetos iterator
        float real = 0;

        Console.WriteLine("ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter):\n");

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

        // Accediendo al vector usando el iterador
        Console.WriteLine("\n\nEl contenido actual del vector es: ");

        iter1 = 0;

        while (iter1 != v1.Count)
        {
            Console.Write($"{v1[iter1]:g6}  ");

            iter1++;
        }

        // --- BORRADO SEGURO POR RANGO ---
        // Verificamos que el vector tenga al menos 3 elementos para poder iniciar el borrado en el 3er elemento (índice 2)
        if (v1.Count >= 3)
        {
            iter2 = 0 + 2;

            // Apunta al tercer elemento con seguridad
            // Calculamos de forma dinámica el límite superior para no sobrepasar v1.end()
            int iter_limite = 0;

            if (v1.Count >= 5)
            {
                iter_limite = iter2 + 3;

                // Si hay suficientes elementos, borra exactamente 3 elementos
            }
            else
            {
                iter_limite = v1.Count;

                // Si hay menos de 5, borra de forma segura desde el 3ro hasta el final
            }

            // Borra los elementos en el rango [iter2, iter_limite) - El límite superior es exclusivo
            v1.RemoveRange(iter2, (iter_limite) - (iter2));
            Console.Write("\n\n--- Elementos borrados con exito ---");
        }
        else
        {
            Console.Write("\n\n[Aviso]: El vector es demasiado corto (menos de 3 elementos). No se realizo el borrado.");
        }

        // Imprimir el contenido final del vector
        Console.WriteLine("\n\nEl contenido actual del vector es: ");

        iter1 = 0;

        // Se reinicializa obligatoriamente porque .erase() invalida los iteradores previos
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
