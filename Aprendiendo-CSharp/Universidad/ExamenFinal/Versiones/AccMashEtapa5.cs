// Sigue validarUsuario, cargarMenu, mostrarNegocio, mostrarMenu, obtenerPerfume en el programa y observa la salida «Seleccione una opcion (0».
using System;
using System.IO;
using System.Linq;

class Programa
{
    const int MAX_PRODUCTOS = 20;
    static string[] nombresPerfumes = Enumerable.Repeat("", MAX_PRODUCTOS).ToArray();
    static double[] preciosPerfumes = new double[MAX_PRODUCTOS];
    static int totalProductos = 0;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int opcion = 0;
        int cantidad = 0;

        // Variables para los datos del cliente
        string nombreCliente = "";
        string telefonoCliente = "";

        // Arreglo para guardar las cantidades compradas
        int[] cantidades = new int[MAX_PRODUCTOS];

        // Validar usuario y clave antes de dar acceso
        if (!(validarUsuario()))
        {
            return 0;
        }

        // Leer los productos del archivo menu.txt
        if (!(cargarMenu()))
        {
            return 0;
        }

        mostrarNegocio();

        do
        {
            mostrarMenu();
            Console.Write($"\nSeleccione una opcion (0-{totalProductos}): ");
            opcion = int.Parse(LeerPalabra());

            // Validar la opcion
            while ((opcion < 0) || (opcion > totalProductos))
            {
                Console.Write($"Opcion invalida. Seleccione del 0 al {totalProductos}: ");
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
        mostrarFactura(cantidades, nombreCliente, telefonoCliente);

        // Guardar los datos del cliente
        guardarCliente(nombreCliente, telefonoCliente);

        // Guardar la factura en el archivo recibo.txt
        guardarRecibo(cantidades, nombreCliente, telefonoCliente);

        return 0;
    }

    static bool validarUsuario()
    {
        string Usuario = "";
        string Clave = "";
        string usuarioGuardado = "";
        string claveGuardada = "";

        Console.Write("\nIntroduzca su Usuario: ");
        Usuario = (Console.ReadLine() ?? "");
        Console.Write("Introduzca su Clave: ");
        Clave = (Console.ReadLine() ?? "");

        // Abrir el archivo para lectura
        StreamReader? archivo = Abrir_r("usuarios.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al abrir el archivo usuarios.txt");

            return false;
        }

        // Leer cada usuario y su clave del archivo
        while (true)
        {
            string? lineaLeida1 = archivo?.ReadLine();

            if (lineaLeida1 != null)
            {
                usuarioGuardado = lineaLeida1;
            }

            if (lineaLeida1 == null)
            {
                break;
            }

            // Ignorar las lineas vacias entre registros
            if (usuarioGuardado != "")
            {
                string? lineaLeida2 = archivo?.ReadLine();

                if (lineaLeida2 != null)
                {
                    claveGuardada = lineaLeida2;
                }

                if (lineaLeida2 == null)
                {
                    break;
                }

                // Comprobar que el usuario y su clave coincidan
                if ((Usuario == usuarioGuardado) && (Clave == claveGuardada))
                {
                    archivo?.Dispose();
                    Console.WriteLine("\nAcceso exitoso.");

                    return true;
                }
            }
        }

        archivo?.Dispose();
        Console.WriteLine("\nUsuario o clave incorrectos. Acceso denegado.");

        return false;
    }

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
            bool condicion4 = totalProductos < MAX_PRODUCTOS;

            if (condicion4)
            {
                string? lineaLeida3 = archivo?.ReadLine();

                if (lineaLeida3 != null)
                {
                    nombresPerfumes[totalProductos] = lineaLeida3;
                }

                condicion4 = lineaLeida3 != null;
            }

            if (!(condicion4))
            {
                break;
            }

            // Ignorar las lineas vacias del archivo
            if (nombresPerfumes[totalProductos] == "")
            {
                continue;
            }

            // Validar el precio del perfume
            bool datoValido5 = true;

            try
            {
                preciosPerfumes[totalProductos] = double.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido5 = false;
            }

            if ((!(datoValido5)) || (preciosPerfumes[totalProductos] <= 0))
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

            string? lineaLeida6 = archivo?.ReadLine();

            if (lineaLeida6 != null)
            {
                extra = lineaLeida6;
            }

            if (lineaLeida6 != null)
            {
                Console.WriteLine($"Error: menu.txt permite un maximo de {MAX_PRODUCTOS} productos.");
                archivo?.Dispose();

                return false;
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

    static double calcularITBIS(double subtotal)
    {
        double itbis = 0;

        itbis = subtotal * 0.18;

        return itbis;
    }

    static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente)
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

        // Mostrar los datos del cliente en la factura de pantalla
        Console.WriteLine($"Nombre del cliente: {nombreCliente}");
        Console.WriteLine($"Numero de telefono: {telefonoCliente}");
        Console.WriteLine();
        Console.WriteLine($"{"Perfume",-36}{"Cantidad",10}{"Precio",12}{"Importe",14}");
        Console.WriteLine("------------------------------------------------------------------------");

        // Recorrer los productos del menu
        for (int i = 0; i < totalProductos; i++)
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

        // Recorrer los productos del menu
        for (int i = 0; i < totalProductos; i++)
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
        // Abrir el archivo cliente.txt en modo agregar
        StreamWriter? archivo = Abrir_a("cliente.txt");

        // Validar que el archivo se haya abierto
        if (archivo == null)
        {
            Console.WriteLine("Error al abrir el archivo cliente.txt");

            return;
        }

        // Escribir los datos del cliente
        archivo!.Write("DATOS DEL CLIENTE\n");
        archivo!.Write($"Nombre: {nombreCliente}\n");
        archivo!.Write($"Telefono: {telefonoCliente}\n\n");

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
    static string PalabraArchivo(StreamReader? archivo)
    {
        if (archivo == null)
            throw new System.IO.EndOfStreamException();

        while (archivo.Peek() >= 0 && char.IsWhiteSpace((char)archivo.Peek()))
            archivo.Read();

        if (archivo.Peek() < 0)
            throw new System.IO.EndOfStreamException();

        string palabra = "";

        while (archivo.Peek() >= 0 && !char.IsWhiteSpace((char)archivo.Peek()))
            palabra += (char)archivo.Read();

        return palabra;
    }
    static StreamReader? Abrir_r(string nombre)
    {
        try
        {
            return new StreamReader(nombre);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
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
    static StreamWriter? Abrir_a(string nombre)
    {
        try
        {
            return new StreamWriter(nombre, true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
