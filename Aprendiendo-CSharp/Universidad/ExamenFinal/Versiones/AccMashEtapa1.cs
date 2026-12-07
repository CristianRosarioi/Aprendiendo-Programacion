// Sigue mostrarNegocio, mostrarMenu, entregarPedido en el programa y observa la salida «Seleccione una opcion (1-5)».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int opcion = 0;

        mostrarNegocio();
        mostrarMenu();
        Console.Write("\nSeleccione una opcion (1-5): ");
        opcion = int.Parse(LeerPalabra());
        entregarPedido(opcion);

        return 0;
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
        Console.WriteLine($"| {"1",-6} | {"One Million 3.4 oz",-40} | {5000.00,10:F2} |");
        Console.WriteLine($"| {"2",-6} | {"Armani Acqua di Gio 3.4 oz",-40} | {7500.00,10:F2} |");
        Console.WriteLine($"| {"3",-6} | {"Dolce Gabbana Light Blue 4.2 oz",-40} | {4200.00,10:F2} |");
        Console.WriteLine($"| {"4",-6} | {"Nautica Voyage 3.4 oz",-40} | {2500.00,10:F2} |");
        Console.WriteLine($"| {"5",-6} | {"Valentino Born in Roma 3.4 oz",-40} | {6500.00,10:F2} |");
        Console.WriteLine("+--------+------------------------------------------+------------+");
    }

    static void entregarPedido(int opcion)
    {
        if (opcion == 1)
        {
            Console.WriteLine("\nAqui esta su pedido: One Million 3.4 oz");
        }
        else if (opcion == 2)
        {
            Console.WriteLine("\nAqui esta su pedido: Armani Acqua di Gio 3.4 oz");
        }
        else if (opcion == 3)
        {
            Console.WriteLine("\nAqui esta su pedido: Dolce Gabbana Light Blue 4.2 oz");
        }
        else if (opcion == 4)
        {
            Console.WriteLine("\nAqui esta su pedido: Nautica Voyage 3.4 oz");
        }
        else if (opcion == 5)
        {
            Console.WriteLine("\nAqui esta su pedido: Valentino Born in Roma 3.4 oz");
        }
        else
        {
            Console.WriteLine("\nOpcion invalida. Seleccione del 1 al 5.");
        }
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
