// Sigue mostrarNegocio, mostrarMenu, obtenerPerfume, obtenerPrecio, calcularITBIS en el programa y observa la salida «Seleccione una opcion (0-5)».
using System;
using System.IO;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int opcion = 0;
        int cantidad = 0;

        // Variables para los datos del cliente
        string nombreCliente = "";
        string telefonoCliente = "";

        // Arreglo para guardar las cantidades compradas
        int[] cantidades = { 0, 0, 0, 0, 0 };

        mostrarNegocio();

        do
        {
            mostrarMenu();
            Console.Write("\nSeleccione una opcion (0-5): ");
            opcion = int.Parse(LeerPalabra());

            // Validar la opcion
            while ((opcion < 0) || (opcion > 5))
            {
                Console.Write("Opcion invalida. Seleccione del 0 al 5: ");
                opcion = int.Parse(LeerPalabra());
            }

            if (opcion != 0)
            {
                Console.WriteLine($"\nPerfume seleccionado: {obtenerPerfume(opcion)}");
                Console.WriteLine($"Precio: RD$ {obtenerPrecio(opcion):F2}");
                Console.Write("Cantidad que desea comprar: ");
                cantidad = int.Parse(LeerPalabra());

                // Validar la cantidad
                while (cantidad <= 0)
                {
                    Console.Write("Cantidad invalida. Introduzca una cantidad mayor que 0: ");
                    cantidad = int.Parse(LeerPalabra());
                }

                // Acumular las cantidades de cada perfume
                cantidades[opcion - 1] += cantidad;

                Console.WriteLine("\nProducto agregado a su pedido.");
                Console.WriteLine("Puede seguir comprando o elegir 0 para finalizar.");
            }
        }
        while (opcion != 0);

        // Solicitar los datos del cliente
        DescartarLinea();
        Console.Write("\nIntroduzca el nombre del cliente: ");
        nombreCliente = (Console.ReadLine() ?? "");
        Console.Write("Introduzca el numero de telefono: ");
        telefonoCliente = (Console.ReadLine() ?? "");

        // Mostrar factura al finalizar
        mostrarFactura(cantidades);

        // Guardar los datos del cliente
        guardarCliente(nombreCliente, telefonoCliente);

        // Guardar la factura en el archivo recibo.txt
        guardarRecibo(cantidades, nombreCliente, telefonoCliente);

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

        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"| {i,-6} | {obtenerPerfume(i),-40} | {obtenerPrecio(i),10:F2} |");
        }

        Console.WriteLine("+--------+------------------------------------------+------------+");
        Console.WriteLine("0. Finalizar compra");
    }

    static string obtenerPerfume(int opcion)
    {
        if (opcion == 1)
        {
            return "One Million 3.4 oz";
        }
        else if (opcion == 2)
        {
            return "Armani Acqua di Gio 3.4 oz";
        }
        else if (opcion == 3)
        {
            return "Dolce Gabbana Light Blue 4.2 oz";
        }
        else if (opcion == 4)
        {
            return "Nautica Voyage 3.4 oz";
        }
        else if (opcion == 5)
        {
            return "Valentino Born in Roma 3.4 oz";
        }
        else
        {
            return "Perfume no encontrado";
        }
    }

    static double obtenerPrecio(int opcion)
    {
        if (opcion == 1)
        {
            return 5000.00;
        }
        else if (opcion == 2)
        {
            return 7500.00;
        }
        else if (opcion == 3)
        {
            return 4200.00;
        }
        else if (opcion == 4)
        {
            return 2500.00;
        }
        else if (opcion == 5)
        {
            return 6500.00;
        }
        else
        {
            return 0;
        }
    }

    static double calcularITBIS(double subtotal)
    {
        double itbis = 0;

        itbis = subtotal * 0.18;

        return itbis;
    }

    static void mostrarFactura(int[] cantidades)
    {
        double subtotal = 0;
        double itbis = 0;
        double totalGeneral = 0;
        double importe = 0;
        int totalUnidades = 0;

        Console.WriteLine("\n\n========================================================================");
        Console.WriteLine("                       ACCESORIOS MASHIAJ");
        Console.WriteLine("                         FACTURA DE COMPRA");
        Console.WriteLine("========================================================================");
        Console.WriteLine($"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}");
        Console.WriteLine("------------------------------------------------------------------------");

        // Recorrer los cinco perfumes
        for (int i = 0; i < 5; i++)
        {
            // Mostrar solamente los perfumes comprados
            if (cantidades[i] > 0)
            {
                importe = cantidades[i] * obtenerPrecio(i + 1);

                Console.WriteLine($"{obtenerPerfume(i + 1),-36}{cantidades[i],10}{obtenerPrecio(i + 1),12:F2}{importe,14:F2}");

                subtotal += importe;
                totalUnidades += cantidades[i];
            }
        }

        // Llamar la funcion que calcula el ITBIS
        itbis = calcularITBIS(subtotal);

        // Calcular el total general
        totalGeneral = subtotal + itbis;

        Console.WriteLine("------------------------------------------------------------------------");
        Console.WriteLine($"Total de unidades: {totalUnidades}");
        Console.WriteLine($"Subtotal: RD$ {subtotal:F2}");
        Console.WriteLine($"ITBIS (18%): RD$ {itbis:F2}");
        Console.WriteLine("------------------------------------------------------------------------");
        Console.WriteLine($"TOTAL GENERAL: RD$ {totalGeneral:F2}");
        Console.WriteLine("========================================================================");
        Console.WriteLine("Gracias por comprar en Accesorios Mashiaj.");
    }

    static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente)
    {
        // Abrir el archivo en modo salida
        StreamWriter? archivo = Abrir_w("recibo.txt");

        // Validar que el archivo se haya abierto
        if (archivo == null)
        {
            Console.WriteLine("Error al abrir el archivo recibo.txt");

            return;
        }

        double subtotal = 0;
        double itbis = 0;
        double totalGeneral = 0;
        double importe = 0;
        int totalUnidades = 0;

        // Escribir el encabezado del recibo
        archivo!.Write("\n\n===============================================================\n");
        archivo!.Write("                       ACCESORIOS MASHIAJ\n");
        archivo!.Write("                         FACTURA DE COMPRA\n");
        archivo!.Write("===============================================================\n");

        // Escribir los datos del cliente en el recibo
        archivo!.Write($"Nombre del cliente: {nombreCliente}\n");
        archivo!.Write($"Numero de telefono: {telefonoCliente}\n");
        archivo!.Write("\n");
        archivo!.Write($"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}\n");
        archivo!.Write("------------------------------------------------------------------------\n");

        // Recorrer los cinco perfumes
        for (int i = 0; i < 5; i++)
        {
            // Mostrar solamente los perfumes comprados
            if (cantidades[i] > 0)
            {
                importe = cantidades[i] * obtenerPrecio(i + 1);

                archivo!.Write($"{obtenerPerfume(i + 1),-36}{cantidades[i],10}{obtenerPrecio(i + 1),12:F2}{importe,14:F2}\n");

                subtotal += importe;
                totalUnidades += cantidades[i];
            }
        }

        // Llamar la funcion que calcula el ITBIS
        itbis = calcularITBIS(subtotal);

        // Calcular el total general
        totalGeneral = subtotal + itbis;

        archivo!.Write("------------------------------------------------------------------------\n");
        archivo!.Write($"Total de unidades: {totalUnidades}\n");
        archivo!.Write($"Subtotal: RD$ {subtotal:F2}\n");
        archivo!.Write($"ITBIS (18%): RD$ {itbis:F2}\n");
        archivo!.Write("------------------------------------------------------------------------\n");
        archivo!.Write($"TOTAL GENERAL: RD$ {totalGeneral:F2}\n");
        archivo!.Write("===============================================================\n");
        archivo!.Write("Gracias por comprar en Accesorios Mashiaj.\n");

        // Cerrar el archivo
        archivo?.Dispose();
        Console.WriteLine("\nFactura guardada en recibo.txt");
    }

    static void guardarCliente(string nombreCliente, string telefonoCliente)
    {
        // Abrir el archivo cliente.txt en modo salida
        StreamWriter? archivo = Abrir_w("cliente.txt");

        // Validar que el archivo se haya abierto
        if (archivo == null)
        {
            Console.WriteLine("Error al abrir el archivo cliente.txt");

            return;
        }

        // Escribir los datos del cliente
        archivo!.Write("DATOS DEL CLIENTE\n");
        archivo!.Write($"Nombre: {nombreCliente}\n");
        archivo!.Write($"Telefono: {telefonoCliente}\n");

        // Cerrar el archivo
        archivo?.Dispose();
        Console.WriteLine("\nDatos del cliente guardados en cliente.txt");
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
    static StreamWriter? Abrir_w(string nombre)
    {
        try
        {
            return new StreamWriter(nombre);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
