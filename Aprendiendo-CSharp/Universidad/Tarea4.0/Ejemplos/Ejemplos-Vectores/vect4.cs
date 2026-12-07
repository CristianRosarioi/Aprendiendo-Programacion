// Sigue los datos desde el mensaje «ENTRE VALORES REALES. PARA TERMINAR (Ctrl+Z en Windows o Ctrl+D en Linux/Mac + Enter)» hasta «Presione ENTER para terminar».
using System;
using System.Collections.Generic;
using System.Linq;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        // Reemplazo multiplataforma y estándar para limpiar la pantalla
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

        // begin() retorna un iterador al primer elemento
        while (iter1 != v1.Count)
        {
            // end() retorna un iterador a la posición (último_elemento + 1)
            Console.Write($"{v1[iter1]:g6}  ");

            // El iterador es desreferenciado con '*'
            iter1++;

            // El iterador es incrementado
        }

        // --- INSERCIÓN MÚLTIPLE SEGURA ---
        iter2 = 0;

        if (v1.Count >= 2)
        {
            iter2 = iter2 + 2;

            // Apunta con seguridad al tercer elemento (índice 2)
        }
        else
        {
            iter2 = v1.Count;

            // Si hay menos de 2 elementos, se insertarán al final
        }

        // Inserta 5 copias del valor 123.456 a partir de la posición apuntada por iter2
        v1.InsertRange(iter2, Enumerable.Repeat(123.456f, 5));

        // Imprimir el contenido final del vector
        Console.WriteLine("\n\nEl contenido actual del vector es (luego de insertar 5 copias de 123.456): ");

        iter1 = 0;

        // Se vuelve a inicializar debido a la invalidación de iteradores tras modificar el tamaño
        while (iter1 != v1.Count)
        {
            Console.Write($"{v1[iter1]:g6}  ");

            iter1++;
        }

        Console.WriteLine("\n");

        // Reemplazo de system("PAUSE") para que sea multiplataforma y estándar
        Console.Write("Presione ENTER para terminar . . .");

        // Limpia cualquier bandera de error del ciclo while anterior
        DescartarLinea();

        // Descarta caracteres residuales
        Console.Read();

        // Espera una pulsación de tecla Enter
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
