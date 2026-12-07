// Sigue mostrarMenu, calcularVenta en el programa y observa la salida «PRODUCTO».
using System;
using System.Linq;

class Programa
{
    class Producto
    {
        public string nombre = "";
        public double precio = 0;
        public int cantidad = 0;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Producto[] productos = Enumerable.Range(0, 3).Select(_ => new Producto()).ToArray();
        int opcion = 0;
        double totalGeneral = 0;

        // Registrar los productos
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\nPRODUCTO {i + 1}");
            Console.Write("Nombre: ");
            productos[i].nombre = LeerPalabra();
            Console.Write("Precio: ");
            productos[i].precio = double.Parse(LeerPalabra());

            while (productos[i].precio <= 0)
            {
                Console.Write("Precio invalido. Intente otra vez: ");
                productos[i].precio = double.Parse(LeerPalabra());
            }

            Console.Write("Cantidad vendida: ");
            productos[i].cantidad = int.Parse(LeerPalabra());

            while (productos[i].cantidad < 0)
            {
                Console.Write("Cantidad invalida. Intente otra vez: ");
                productos[i].cantidad = int.Parse(LeerPalabra());
            }
        }

        do
        {
            mostrarMenu();
            Console.Write("Seleccione una opcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                Console.WriteLine("\nLISTA DE PRODUCTOS");

                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine($"\nProducto: {productos[i].nombre}");
                    Console.WriteLine($"Precio: {productos[i].precio:F2}");
                    Console.WriteLine($"Cantidad: {productos[i].cantidad}");
                    Console.WriteLine($"Total: {calcularVenta(productos[i].precio, productos[i].cantidad):F2}");
                }
            }
            else if (opcion == 2)
            {
                totalGeneral = 0;

                for (int i = 0; i < 3; i++)
                {
                    totalGeneral += calcularVenta(productos[i].precio, productos[i].cantidad);
                }

                Console.WriteLine($"\nTotal general de ventas: {totalGeneral:F2}");
            }
            else if (opcion == 0)
            {
                Console.WriteLine("Programa finalizado.");
            }
            else
            {
                Console.WriteLine("Opcion invalida.");
            }
        }
        while (opcion != 0);

        return 0;
    }

    static void mostrarMenu()
    {
        Console.WriteLine("\n===== SISTEMA DE VENTAS =====");
        Console.WriteLine("1. Mostrar productos");
        Console.WriteLine("2. Calcular total de ventas");
        Console.WriteLine("0. Salir");
    }

    static double calcularVenta(double precio, int cantidad)
    {
        double total = 0;

        total = precio * cantidad;

        return total;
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
