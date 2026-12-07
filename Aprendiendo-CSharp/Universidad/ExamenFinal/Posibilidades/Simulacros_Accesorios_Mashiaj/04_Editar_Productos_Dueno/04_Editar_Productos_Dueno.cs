// POSIBILIDAD 04: Administrar catalogo: agregar, cambiar precio, eliminar Basado en Accesorios Mashiaj - Etapa 6. DIFERENCIA: Solo el Dueno puede cambiar menu.txt. No controla unidades de stock, solo nombres y precios.. Para estudiar: busca los comentarios NUEVO o CAMBIO. Este es un programa COMPLETO, no un fragmento suelto.
using System;
using System.IO;
using System.Linq;

class Programa
{
    const int MAX_PRODUCTOS = 20;
    static string[] nombresPerfumes = Enumerable.Repeat("", MAX_PRODUCTOS).ToArray();
    static double[] preciosPerfumes = new double[MAX_PRODUCTOS];
    static int totalProductos = 0;
    static string usuarioActivo = "";
    static string perfilActivo = "";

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

        // Mostrar quien esta atendiendo la venta
        Console.WriteLine($"Usuario: {usuarioActivo}");
        Console.WriteLine($"Perfil: {perfilActivo}");

        // NUEVO: dueno puede administrar el catalogo, vendedor solo comprar
        int accionInicio = 0;

        do
        {
            Console.WriteLine("\n1. Realizar una venta");
            Console.WriteLine("2. Agregar, cambiar o eliminar productos (solo Dueno)");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opcion: ");
            accionInicio = int.Parse(LeerPalabra());

            if (accionInicio == 0)
            {
                return 0;
            }

            if (accionInicio == 2)
            {
                if (perfilActivo == "Dueno")
                {
                    administrarProductos();
                }
                else
                {
                    Console.WriteLine("Acceso denegado: solo el Dueno modifica productos.");
                }
            }
            else if (accionInicio != 1)
            {
                Console.WriteLine("Opcion invalida.");
            }
        }
        while (accionInicio != 1);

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

        // No generar una venta sin productos
        int totalUnidades = 0;

        for (int i = 0; i < totalProductos; i++)
        {
            totalUnidades += cantidades[i];
        }

        if (totalUnidades == 0)
        {
            Console.WriteLine("\nNo se realizo ninguna compra.");

            return 0;
        }

        // Solicitar los datos del cliente
        DescartarLinea();
        Console.Write("\nIntroduzca el nombre del cliente: ");
        nombreCliente = (Console.ReadLine() ?? "");
        Console.Write("Introduzca el numero de telefono: ");
        telefonoCliente = (Console.ReadLine() ?? "");

        // Obtener el numero consecutivo del recibo y la fecha actual
        int numeroRecibo = obtenerNumeroRecibo();
        string fecha = obtenerFecha();

        // Calcular el total de la venta incluyendo ITBIS
        double totalVenta = calcularTotalVenta(cantidades);

        // Registrar primero la venta para reservar su numero de recibo
        if (!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta)))
        {
            return 0;
        }

        // Mostrar factura al finalizar
        mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha);

        // Guardar los datos del cliente
        guardarCliente(nombreCliente, telefonoCliente);

        // Guardar la factura en el archivo recibo.txt
        guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha);

        return 0;
    }

    static bool validarUsuario()
    {
        string Usuario = "";
        string Clave = "";
        string usuarioGuardado = "";
        string claveGuardada = "";
        string perfilGuardado = "";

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

        // Leer los registros separados por una linea vacia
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

                // Tercera linea: perfil. Los usuarios antiguos no la tienen.
                string? lineaLeida3 = archivo?.ReadLine();

                if (lineaLeida3 != null)
                {
                    perfilGuardado = lineaLeida3;
                }

                if (lineaLeida3 == null)
                {
                    perfilGuardado = "";
                }

                if (perfilGuardado == "")
                {
                    perfilGuardado = "Vendedor";
                }

                // Comprobar que el usuario y su clave coincidan
                if ((Usuario == usuarioGuardado) && (Clave == claveGuardada))
                {
                    usuarioActivo = usuarioGuardado;
                    perfilActivo = perfilGuardado;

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
            bool condicion5 = totalProductos < MAX_PRODUCTOS;

            if (condicion5)
            {
                string? lineaLeida4 = archivo?.ReadLine();

                if (lineaLeida4 != null)
                {
                    nombresPerfumes[totalProductos] = lineaLeida4;
                }

                condicion5 = lineaLeida4 != null;
            }

            if (!(condicion5))
            {
                break;
            }

            // Ignorar las lineas vacias del archivo
            if (nombresPerfumes[totalProductos] == "")
            {
                continue;
            }

            // Validar el precio del perfume
            bool datoValido6 = true;

            try
            {
                preciosPerfumes[totalProductos] = double.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido6 = false;
            }

            if ((!(datoValido6)) || (preciosPerfumes[totalProductos] <= 0))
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
                string? lineaLeida7 = archivo?.ReadLine();

                if (lineaLeida7 != null)
                {
                    extra = lineaLeida7;
                }

                if (lineaLeida7 == null)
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

    static double calcularITBIS(double subtotal)
    {
        double itbis = 0;

        itbis = subtotal * 0.18;

        return itbis;
    }

    static double calcularTotalVenta(int[] cantidades)
    {
        double subtotal = 0;

        for (int i = 0; i < totalProductos; i++)
        {
            subtotal += cantidades[i] * obtenerPrecio(i + 1);
        }

        return subtotal + calcularITBIS(subtotal);
    }

    static string obtenerFecha()
    {
        return DateTime.Today.ToString("dd/MM/yyyy");
    }

    static int obtenerNumeroRecibo()
    {
        StreamReader? archivo = Abrir_r("ventas.txt");
        int ultimoRecibo = 0;
        int numero = 0;
        string linea = "";

        if (archivo != null)
        {
            // Saltar la primera linea de titulos y la linea separadora
            linea = (archivo?.ReadLine() ?? "");
            linea = (archivo?.ReadLine() ?? "");

            // Leer el primer numero de cada fila
            while (true)
            {
                bool datoValido8 = true;

                try
                {
                    numero = int.Parse(PalabraArchivo(archivo));
                }
                catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
                {
                    datoValido8 = false;
                }

                if (!(datoValido8))
                {
                    break;
                }

                linea = (archivo?.ReadLine() ?? "");

                if (numero > ultimoRecibo)
                {
                    ultimoRecibo = numero;
                }
            }

            archivo?.Dispose();
        }

        return ultimoRecibo + 1;
    }

    static bool guardarVenta(int numeroRecibo, string nombreCliente, string fecha, double totalVenta)
    {
        bool archivoVacio = true;
        string primeraLinea = "";

        // Verificar si ya existen registros para no repetir los titulos
        StreamReader? lectura = Abrir_r("ventas.txt");

        if (lectura != null)
        {
            string? lineaLeida9 = lectura?.ReadLine();

            if (lineaLeida9 != null)
            {
                primeraLinea = lineaLeida9;
            }

            if (lineaLeida9 != null)
            {
                archivoVacio = false;
            }

            lectura?.Dispose();
        }

        // Abrir en modo agregar para conservar las ventas anteriores
        StreamWriter? archivo = Abrir_a("ventas.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al abrir el archivo ventas.txt");

            return false;
        }

        // Escribir titulos solamente cuando el archivo esta vacio
        if (archivoVacio)
        {
            archivo!.Write($"{"Recibo",-12}{"Usuario (perfil)",-27}{"Nombre del cliente",-30}{"Fecha",-14}Total con ITBIS\n");
            archivo!.Write("------------------------------------------------------------------------------------------\n");
        }

        // Usuario y perfil ocupan una misma columna
        string usuarioPerfil = usuarioActivo + " (" + perfilActivo + ")";

        archivo!.Write($"{numeroRecibo,-12}{usuarioPerfil,-27}{nombreCliente,-30}{fecha,-14}{totalVenta:F2}\n");

        bool guardado = archivo != null;

        archivo?.Dispose();

        if (!(guardado))
        {
            Console.WriteLine("Error al guardar la venta en ventas.txt");

            return false;
        }

        Console.WriteLine($"\nVenta No. {numeroRecibo} registrada en ventas.txt");

        return true;
    }

    static void mostrarFactura(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)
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

        // Mostrar el numero de recibo, fecha, usuario y perfil
        Console.WriteLine($"Numero de recibo: {numeroRecibo}");
        Console.WriteLine($"Fecha: {fecha}");
        Console.WriteLine($"Usuario: {usuarioActivo}");
        Console.WriteLine($"Perfil: {perfilActivo}");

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

    static void guardarRecibo(int[] cantidades, string nombreCliente, string telefonoCliente, int numeroRecibo, string fecha)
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

        // Escribir el numero de recibo, fecha, usuario y perfil
        archivo!.Write($"Numero de recibo: {numeroRecibo}\n");
        archivo!.Write($"Fecha: {fecha}\n");
        archivo!.Write($"Usuario: {usuarioActivo}\n");
        archivo!.Write($"Perfil: {perfilActivo}\n");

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

    static bool guardarMenuArchivo()
    {
        StreamWriter? archivo = Abrir_w("menu.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al abrir menu.txt");

            return false;
        }

        for (int i = 0; i < totalProductos; i++)
        {
            archivo!.Write($"{nombresPerfumes[i]}\n");
            archivo!.Write($"{preciosPerfumes[i]:g6}\n");
        }

        bool guardado = archivo != null;

        archivo?.Dispose();

        if (!(guardado))
        {
            Console.WriteLine("Error al guardar los productos.");

            return false;
        }

        Console.WriteLine("Productos guardados en menu.txt");

        return true;
    }

    static void administrarProductos()
    {
        int accion = 0;
        int opcion = 0;
        double precio = 0;
        string nombre = "";

        do
        {
            Console.WriteLine("\n===== ADMINISTRAR PRODUCTOS =====");
            Console.WriteLine("1. Agregar producto");
            Console.WriteLine("2. Cambiar precio");
            Console.WriteLine("3. Eliminar producto");
            Console.WriteLine("4. Ver productos");
            Console.WriteLine("0. Volver");
            Console.Write("Seleccione una opcion: ");
            accion = int.Parse(LeerPalabra());

            if (accion == 1)
            {
                if (totalProductos == MAX_PRODUCTOS)
                {
                    Console.WriteLine("Ya hay 20 productos. No se pueden agregar mas.");
                }
                else
                {
                    DescartarLinea();
                    Console.Write("Nombre del nuevo perfume: ");
                    nombre = (Console.ReadLine() ?? "");
                    Console.Write("Precio: ");
                    precio = double.Parse(LeerPalabra());

                    if ((nombre == "") || (precio <= 0))
                    {
                        Console.WriteLine("Nombre o precio invalido.");
                    }
                    else
                    {
                        nombresPerfumes[totalProductos] = nombre;
                        preciosPerfumes[totalProductos] = precio;
                        totalProductos++;

                        guardarMenuArchivo();
                    }
                }
            }
            else if (accion == 2)
            {
                mostrarMenu();
                Console.Write("Numero del perfume para cambiar precio: ");
                opcion = int.Parse(LeerPalabra());

                if ((opcion < 1) || (opcion > totalProductos))
                {
                    Console.WriteLine("Producto invalido.");
                }
                else
                {
                    Console.Write("Nuevo precio: ");
                    precio = double.Parse(LeerPalabra());

                    if (precio <= 0)
                    {
                        Console.WriteLine("El precio debe ser mayor que cero.");
                    }
                    else
                    {
                        preciosPerfumes[opcion - 1] = precio;

                        guardarMenuArchivo();
                    }
                }
            }
            else if (accion == 3)
            {
                mostrarMenu();

                if (totalProductos <= 1)
                {
                    Console.WriteLine("Debe quedar al menos un producto.");
                }
                else
                {
                    Console.Write("Numero del perfume para eliminar: ");
                    opcion = int.Parse(LeerPalabra());

                    if ((opcion < 1) || (opcion > totalProductos))
                    {
                        Console.WriteLine("Producto invalido.");
                    }
                    else
                    {
                        // Desplazar hacia la izquierda los productos siguientes
                        for (int i = opcion - 1; i < totalProductos - 1; i++)
                        {
                            nombresPerfumes[i] = nombresPerfumes[i + 1];
                            preciosPerfumes[i] = preciosPerfumes[i + 1];
                        }

                        totalProductos--;

                        guardarMenuArchivo();
                    }
                }
            }
            else if (accion == 4)
            {
                mostrarMenu();
            }
            else if (accion != 0)
            {
                Console.WriteLine("Opcion invalida.");
            }
        }
        while (accion != 0);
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
