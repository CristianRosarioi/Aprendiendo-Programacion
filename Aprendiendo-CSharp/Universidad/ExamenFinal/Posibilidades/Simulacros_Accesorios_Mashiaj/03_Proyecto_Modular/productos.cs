// Carga el catálogo y consulta el nombre y el precio de cada producto.
using System;
using System.IO;
using System.Linq;

partial class Programa
{
    static bool cargarMenu()
    {
        StreamReader? archivo = Abrir_r("menu.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al abrir el archivo menu.txt");

            return false;
        }

        // Cada perfume ocupa dos lineas: nombre y precio
        while (true)
        {
            bool condicion2 = totalProductos < MAX_PRODUCTOS;

            if (condicion2)
            {
                string? lineaLeida1 = archivo?.ReadLine();

                if (lineaLeida1 != null)
                {
                    nombresPerfumes[totalProductos] = lineaLeida1;
                }

                condicion2 = lineaLeida1 != null;
            }

            if (!(condicion2))
            {
                break;
            }

            // Ignorar las lineas vacias del archivo
            if (nombresPerfumes[totalProductos] == "")
            {
                continue;
            }

            // Validar el precio del perfume
            bool datoValido3 = true;

            try
            {
                preciosPerfumes[totalProductos] = double.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido3 = false;
            }

            if ((!(datoValido3)) || (preciosPerfumes[totalProductos] <= 0))
            {
                Console.WriteLine("Error en los datos del archivo menu.txt");
                archivo?.Dispose();

                return false;
            }

            archivo?.ReadLine();

            totalProductos++;
        }

        if (totalProductos == MAX_PRODUCTOS)
        {
            string extra = "";

            // Revisar si existen mas productos, ignorando lineas vacias
            while (true)
            {
                string? lineaLeida4 = archivo?.ReadLine();

                if (lineaLeida4 != null)
                {
                    extra = lineaLeida4;
                }

                if (lineaLeida4 == null)
                {
                    break;
                }

                if (extra != "")
                {
                    Console.WriteLine($"Error: menu.txt permite un maximo de {MAX_PRODUCTOS} productos.");
                    archivo?.Dispose();

                    return false;
                }
            }
        }

        archivo?.Dispose();

        if (totalProductos == 0)
        {
            Console.WriteLine("El archivo menu.txt no contiene productos.");

            return false;
        }

        return true;
    }

    static void mostrarNegocio()
    {
        Console.WriteLine("===============================================================");
        Console.WriteLine("                       ACCESORIOS MASHIAJ");
        Console.WriteLine("                     Tu perfumeria preferida");
        Console.WriteLine("===============================================================");
    }

    static void mostrarMenu()
    {
        Console.WriteLine("\n                      MENU DE PERFUMES\n");
        Console.WriteLine("+--------+------------------------------------------+------------+");
        Console.WriteLine($"| {"Opcion",-6} | {"Perfume",-40} | {"Precio RD$",10} |");
        Console.WriteLine("+--------+------------------------------------------+------------+");

        for (int i = 1; i <= totalProductos; i++)
        {
            Console.WriteLine($"| {i,-6} | {obtenerPerfume(i),-40} | {obtenerPrecio(i),10:F2} |");
        }

        Console.WriteLine("+--------+------------------------------------------+------------+");
        Console.WriteLine("0. Finalizar compra");
    }

    static string obtenerPerfume(int opcion)
    {
        if ((opcion >= 1) && (opcion <= totalProductos))
        {
            return nombresPerfumes[opcion - 1];
        }

        return "Perfume no encontrado";
    }

    static double obtenerPrecio(int opcion)
    {
        if ((opcion >= 1) && (opcion <= totalProductos))
        {
            return preciosPerfumes[opcion - 1];
        }

        return 0;
    }
}
