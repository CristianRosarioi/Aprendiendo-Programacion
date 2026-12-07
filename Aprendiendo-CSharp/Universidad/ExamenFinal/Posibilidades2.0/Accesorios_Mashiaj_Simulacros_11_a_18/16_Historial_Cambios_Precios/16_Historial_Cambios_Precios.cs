// VERSION 10 - PANEL DE ADMINISTRACION COMPLETO. A diferencia de la etapa 6, el Dueno puede agregar, cambiar y eliminar productos, manejar existencias y precios, crear/editar usuarios, ver reportes, consultar ventas y clientes. El Vendedor solo vende y consulta el inventario. Ambos pueden cambiar su propia clave. Los datos siguen en archivos .txt.
using System;
using System.IO;
using System.Linq;

class Programa
{
    const int MAX_PRODUCTOS = 20;
    static string[] nombresPerfumes = Enumerable.Repeat("", MAX_PRODUCTOS).ToArray();
    static double[] preciosPerfumes = new double[MAX_PRODUCTOS];
    static int[] existencias = new int[MAX_PRODUCTOS];
    static int totalProductos = 0;
    const int MAX_USUARIOS = 30;
    static string[] nombresUsuarios = Enumerable.Repeat("", MAX_USUARIOS).ToArray();
    static string[] clavesUsuarios = Enumerable.Repeat("", MAX_USUARIOS).ToArray();
    static string[] perfilesUsuarios = Enumerable.Repeat("", MAX_USUARIOS).ToArray();
    static int totalUsuarios = 0;
    static string usuarioActivo = "";
    static string perfilActivo = "";

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        // Cargar y validar usuarios antes de permitir acceso
        if (!(cargarUsuarios()))
        {
            return 0;
        }

        if (!(validarUsuario()))
        {
            return 0;
        }

        // La limpieza de pantalla no afecta a los datos.
        // Cargar productos de menu.txt y existencias de inventario.txt
        if (!(cargarMenu()))
        {
            return 0;
        }

        if (!(cargarInventario()))
        {
            return 0;
        }

        mostrarNegocio();
        menuPrincipal();

        return 0;
    }

    static int leerEntero(string mensaje, int minimo, int maximo)
    {
        bool lecturaCorrecta = true;
        int numero = 0;

        while (true)
        {
            Console.Write($"{mensaje}");

            lecturaCorrecta = true;

            try
            {
                numero = int.Parse(LeerPalabra());
            }
            catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)
            {
                lecturaCorrecta = false;
            }

            if (!lecturaCorrecta)
            {
                DescartarLinea();
                Console.WriteLine("Debe introducir un numero.");
            }
            else
            {
                DescartarLinea();

                if ((numero >= minimo) && (numero <= maximo))
                {
                    return numero;
                }

                Console.WriteLine("Numero fuera del rango permitido.");
            }
        }
    }

    static double leerPrecio(string mensaje)
    {
        bool lecturaCorrecta = true;
        double precio = 0;

        while (true)
        {
            Console.Write($"{mensaje}");

            lecturaCorrecta = true;

            try
            {
                precio = double.Parse(LeerPalabra());
            }
            catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)
            {
                lecturaCorrecta = false;
            }

            if (!lecturaCorrecta)
            {
                DescartarLinea();
                Console.WriteLine("Debe introducir un numero.");
            }
            else
            {
                DescartarLinea();

                if ((precio > 0) && (precio <= 100000000))
                {
                    return precio;
                }

                Console.WriteLine("Introduzca un precio mayor que cero.");
            }
        }
    }

    static string leerTexto(string mensaje, int maximo)
    {
        string texto = "";

        do
        {
            Console.Write($"{mensaje}");
            texto = (Console.ReadLine() ?? "");

            if ((texto == "") || ((int)(texto.Length) > maximo))
            {
                Console.WriteLine($"El texto debe tener de 1 a {maximo} caracteres.");
            }
        }
        while ((texto == "") || ((int)(texto.Length) > maximo));

        return texto;
    }

    static bool cargarUsuarios()
    {
        StreamReader? archivo = Abrir_r("usuarios.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error: no existe usuarios.txt. Cree primero un Dueno.");

            return false;
        }

        totalUsuarios = 0;

        string nombre = "";
        string clave = "";
        string perfil = "";

        while (true)
        {
            string? lineaLeida1 = archivo?.ReadLine();

            if (lineaLeida1 != null)
            {
                nombre = lineaLeida1;
            }

            if (lineaLeida1 == null)
            {
                break;
            }

            if (nombre == "")
            {
                continue;
            }

            bool condicion3 = totalUsuarios >= MAX_USUARIOS;

            if (!condicion3)
            {
                string? lineaLeida2 = archivo?.ReadLine();

                if (lineaLeida2 != null)
                {
                    clave = lineaLeida2;
                }

                condicion3 = !(lineaLeida2 != null);
            }

            if (condicion3)
            {
                Console.WriteLine("Error de formato o exceso de usuarios en usuarios.txt");
                archivo?.Dispose();

                return false;
            }

            // En la version antigua la tercera linea era vacia
            string? lineaLeida4 = archivo?.ReadLine();

            if (lineaLeida4 != null)
            {
                perfil = lineaLeida4;
            }

            if ((!(lineaLeida4 != null)) || (perfil == ""))
            {
                perfil = "Vendedor";
            }

            if ((perfil != "Dueno") && (perfil != "Vendedor"))
            {
                perfil = "Vendedor";

                // Sin privilegios para perfiles desconocidos
            }

            nombresUsuarios[totalUsuarios] = nombre;
            clavesUsuarios[totalUsuarios] = clave;
            perfilesUsuarios[totalUsuarios] = perfil;
            totalUsuarios++;
        }

        archivo?.Dispose();

        if (totalUsuarios == 0)
        {
            Console.WriteLine("No hay usuarios registrados.");

            return false;
        }

        return true;
    }

    static bool guardarUsuarios()
    {
        StreamWriter? archivo = Abrir_w("usuarios.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al guardar usuarios.txt");

            return false;
        }

        for (int i = 0; i < totalUsuarios; i++)
        {
            archivo!.Write($"{nombresUsuarios[i]}\n");
            archivo!.Write($"{clavesUsuarios[i]}\n");
            archivo!.Write($"{perfilesUsuarios[i]}\n\n");
        }

        bool correcto = archivo != null;

        archivo?.Dispose();

        return correcto;
    }

    static int buscarUsuario(string nombre)
    {
        for (int i = 0; i < totalUsuarios; i++)
        {
            if (nombresUsuarios[i] == nombre)
            {
                return i;
            }
        }

        return -1;
    }

    static int contarDuenos()
    {
        int cantidad = 0;

        for (int i = 0; i < totalUsuarios; i++)
        {
            if (perfilesUsuarios[i] == "Dueno")
            {
                cantidad++;
            }
        }

        return cantidad;
    }

    static bool validarUsuario()
    {
        for (int intento = 1; intento <= 3; intento++)
        {
            string usuario = "";
            string clave = "";

            Console.WriteLine($"\nIntento {intento} de 3");
            Console.Write("Introduzca su Usuario: ");
            usuario = (Console.ReadLine() ?? "");
            Console.Write("Introduzca su Clave: ");
            clave = (Console.ReadLine() ?? "");

            int posicion = buscarUsuario(usuario);

            if ((posicion != -1) && (clavesUsuarios[posicion] == clave))
            {
                usuarioActivo = nombresUsuarios[posicion];
                perfilActivo = perfilesUsuarios[posicion];

                Console.WriteLine($"Acceso exitoso. Perfil: {perfilActivo}");

                return true;
            }

            Console.WriteLine("Usuario o clave incorrectos.");
        }

        Console.WriteLine("Ha agotado los 3 intentos. Acceso denegado.");

        return false;
    }

    static bool cargarMenu()
    {
        StreamReader? archivo = Abrir_r("menu.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al abrir menu.txt");

            return false;
        }

        totalProductos = 0;

        while (true)
        {
            bool condicion6 = totalProductos < MAX_PRODUCTOS;

            if (condicion6)
            {
                string? lineaLeida5 = archivo?.ReadLine();

                if (lineaLeida5 != null)
                {
                    nombresPerfumes[totalProductos] = lineaLeida5;
                }

                condicion6 = lineaLeida5 != null;
            }

            if (!(condicion6))
            {
                break;
            }

            // Lineas en blanco: ignorar, igual que en la etapa 5 corregida
            if (nombresPerfumes[totalProductos] == "")
            {
                continue;
            }

            bool datoValido7 = true;

            try
            {
                preciosPerfumes[totalProductos] = double.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido7 = false;
            }

            if ((!(datoValido7)) || (preciosPerfumes[totalProductos] <= 0))
            {
                Console.WriteLine("Error en los datos de menu.txt");
                archivo?.Dispose();

                return false;
            }

            archivo?.ReadLine();

            totalProductos++;
        }

        // No se permite superar MAX_PRODUCTOS
        if (totalProductos == MAX_PRODUCTOS)
        {
            string texto = "";

            while (true)
            {
                string? lineaLeida8 = archivo?.ReadLine();

                if (lineaLeida8 != null)
                {
                    texto = lineaLeida8;
                }

                if (lineaLeida8 == null)
                {
                    break;
                }

                if (texto != "")
                {
                    Console.WriteLine("Demasiados productos en menu.txt");
                    archivo?.Dispose();

                    return false;
                }
            }
        }

        archivo?.Dispose();

        if (totalProductos == 0)
        {
            Console.WriteLine("No hay productos en menu.txt");

            return false;
        }

        return true;
    }

    static bool cargarInventario()
    {
        for (int i = 0; i < totalProductos; i++)
        {
            existencias[i] = 0;
        }

        StreamReader? archivo = Abrir_r("inventario.txt");

        if (archivo == null)
        {
            Console.WriteLine("No existe inventario.txt: se creara con stock cero.");

            return guardarInventario();
        }

        string nombre = "";
        int unidades = 0;

        while (true)
        {
            string? lineaLeida9 = archivo?.ReadLine();

            if (lineaLeida9 != null)
            {
                nombre = lineaLeida9;
            }

            if (lineaLeida9 == null)
            {
                break;
            }

            if (nombre == "")
            {
                continue;
            }

            bool datoValido10 = true;

            try
            {
                unidades = int.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido10 = false;
            }

            if ((!(datoValido10)) || (unidades < 0))
            {
                Console.WriteLine("Error en los datos de inventario.txt");
                archivo?.Dispose();

                return false;
            }

            archivo?.ReadLine();

            for (int i = 0; i < totalProductos; i++)
            {
                if (nombresPerfumes[i] == nombre)
                {
                    existencias[i] = unidades;

                    break;
                }
            }
        }

        archivo?.Dispose();

        return true;
    }

    static bool guardarInventario()
    {
        StreamWriter? archivo = Abrir_w("inventario.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al abrir inventario.txt");

            return false;
        }

        for (int i = 0; i < totalProductos; i++)
        {
            archivo!.Write($"{nombresPerfumes[i]}\n");
            archivo!.Write($"{existencias[i]}\n\n");
        }

        bool correcto = archivo != null;

        archivo?.Dispose();

        return correcto;
    }

    static bool guardarMenuArchivo()
    {
        StreamWriter? archivo = Abrir_w("menu.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al abrir menu.txt para guardar");

            return false;
        }

        for (int i = 0; i < totalProductos; i++)
        {
            archivo!.Write($"{nombresPerfumes[i]}\n");
            archivo!.Write($"{preciosPerfumes[i]:F2}\n");
        }

        bool correcto = archivo != null;

        archivo?.Dispose();

        return correcto;
    }

    static void registrarAccion(string accion)
    {
        StreamWriter? archivo = Abrir_a("auditoria.txt");

        if (archivo != null)
        {
            archivo!.Write($"{obtenerFecha()} | {usuarioActivo} | {accion}\n");
            archivo?.Dispose();
        }
    }

    static void menuPrincipal()
    {
        int opcion = 0;

        do
        {
            Console.WriteLine("\n============= MENU PRINCIPAL =============");
            Console.WriteLine($"Usuario: {usuarioActivo} | Perfil: {perfilActivo}");
            Console.WriteLine("1. Realizar una venta");
            Console.WriteLine("2. Ver productos y existencias");

            if (perfilActivo == "Dueno")
            {
                Console.WriteLine("3. Administrar productos e inventario");
                Console.WriteLine("4. Administrar usuarios");
                Console.WriteLine("5. Consultar historial de ventas");
                Console.WriteLine("6. Reporte de ventas");
                Console.WriteLine("7. Buscar venta por recibo");
                Console.WriteLine("8. Consultar clientes");
            }

            Console.WriteLine("9. Cambiar mi propia clave");
            Console.WriteLine("0. Cerrar sesion");

            opcion = leerEntero("Seleccione una opcion: ", 0, 9);

            if (((opcion >= 3) && (opcion <= 8)) && (perfilActivo != "Dueno"))
            {
                Console.WriteLine("Acceso denegado. Solo el Dueno puede administrar.");
                continue;
            }

            if (opcion == 1)
            {
                realizarVenta();
            }
            else if (opcion == 2)
            {
                mostrarInventario();
            }
            else if (opcion == 3)
            {
                administrarProductos();
            }
            else if (opcion == 4)
            {
                administrarUsuarios();
            }
            else if (opcion == 5)
            {
                consultarVentas();
            }
            else if (opcion == 6)
            {
                reporteVentas();
            }
            else if (opcion == 7)
            {
                buscarVenta();
            }
            else if (opcion == 8)
            {
                consultarClientes();
            }
            else if (opcion == 9)
            {
                cambiarMiClave();
            }
            else if (opcion == 0)
            {
                Console.WriteLine("Sesion finalizada.");
            }
        }
        while (opcion != 0);
    }

    static void realizarVenta()
    {
        if (totalProductos == 0)
        {
            Console.WriteLine("No hay productos disponibles.");

            return;
        }

        int[] cantidades = new int[MAX_PRODUCTOS];
        int opcion = 0;
        int cantidad = 0;

        do
        {
            mostrarMenu();

            opcion = leerEntero("\nSeleccione una opcion: ", 0, totalProductos);

            if (opcion != 0)
            {
                int disponible = existencias[opcion - 1] - cantidades[opcion - 1];

                Console.WriteLine($"\nPerfume seleccionado: {obtenerPerfume(opcion)}");
                Console.WriteLine($"Precio: RD$ {obtenerPrecio(opcion):F2}");
                Console.WriteLine($"Unidades disponibles: {disponible}");

                if (disponible == 0)
                {
                    Console.WriteLine("No hay suficientes unidades de este producto.");
                    continue;
                }

                cantidad = leerEntero("Cantidad que desea comprar: ", 1, disponible);
                cantidades[opcion - 1] += cantidad;

                Console.WriteLine("\nProducto agregado a su pedido.");
                Console.WriteLine("Puede seguir comprando o elegir 0 para finalizar.");
            }
        }
        while (opcion != 0);

        int totalUnidades = 0;

        for (int i = 0; i < totalProductos; i++)
        {
            totalUnidades += cantidades[i];
        }

        if (totalUnidades == 0)
        {
            Console.WriteLine("No se realizo ninguna compra.");

            return;
        }

        string nombreCliente = leerTexto("\nIntroduzca el nombre del cliente: ", 29);
        string telefonoCliente = leerTexto("Introduzca el numero de telefono: ", 30);
        int numeroRecibo = obtenerNumeroRecibo();
        string fecha = obtenerFecha();
        double totalVenta = calcularTotalVenta(cantidades);

        // Comprobar y actualizar existencias ANTES de registrar la venta
        for (int i = 0; i < totalProductos; i++)
        {
            existencias[i] -= cantidades[i];
        }

        if (!(guardarInventario()))
        {
            Console.WriteLine("No se pudo actualizar el inventario. Venta cancelada.");

            for (int i = 0; i < totalProductos; i++)
            {
                existencias[i] += cantidades[i];
            }

            return;
        }

        // Guardar el nuevo recibo con el numero consecutivo
        if (!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta)))
        {
            // Intentar restaurar existencias si falla registrar la venta
            for (int i = 0; i < totalProductos; i++)
            {
                existencias[i] += cantidades[i];
            }

            guardarInventario();
            Console.WriteLine("La venta no fue registrada.");

            return;
        }

        mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha);
        guardarCliente(nombreCliente, telefonoCliente);
        guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha);
        registrarAccion("Realizo una venta");
    }

    static void mostrarInventario()
    {
        Console.WriteLine("\n==================== INVENTARIO ====================");
        Console.WriteLine($"{"Opcion",-7}{"Producto",-40}{"Precio",12}{"Unidades",10}");
        Console.WriteLine("---------------------------------------------------------------------");

        for (int i = 0; i < totalProductos; i++)
        {
            Console.WriteLine($"{i + 1,-7}{nombresPerfumes[i],-40}{preciosPerfumes[i],12:F2}{existencias[i],10}");
        }
    }

    static void mostrarExistenciasBajas()
    {
        Console.WriteLine("\n===== PRODUCTOS CON POCAS EXISTENCIAS (0 A 3) =====");

        bool hay = false;

        for (int i = 0; i < totalProductos; i++)
        {
            if (existencias[i] <= 3)
            {
                Console.WriteLine($"{nombresPerfumes[i]}: {existencias[i]} unidades");

                hay = true;
            }
        }

        if (!(hay))
        {
            Console.WriteLine("No hay productos con existencias bajas.");
        }
    }

    static void mostrarValorInventario()
    {
        double valor = 0;
        int unidades = 0;

        for (int i = 0; i < totalProductos; i++)
        {
            valor += preciosPerfumes[i] * existencias[i];
            unidades += existencias[i];
        }

        Console.WriteLine($"\nUnidades en inventario: {unidades}");
        Console.WriteLine($"Valor a precios de venta: RD$ {valor:F2}");
    }

    static void administrarProductos()
    {
        if (perfilActivo != "Dueno")
        {
            Console.WriteLine("Acceso denegado.");

            return;
        }

        int opcion = 0;

        do
        {
            Console.WriteLine("\n========= ADMINISTRAR PRODUCTOS =========");
            Console.WriteLine("1. Ver inventario");
            Console.WriteLine("2. Agregar producto");
            Console.WriteLine("3. Cambiar precio");
            Console.WriteLine("4. Recibir mercancia (sumar existencias)");
            Console.WriteLine("5. Ajustar existencias");
            Console.WriteLine("6. Cambiar nombre de producto");
            Console.WriteLine("7. Eliminar producto sin existencias");
            Console.WriteLine("8. Consultar existencias bajas");
            Console.WriteLine("9. Valor del inventario");
            Console.WriteLine("10. Ver historial de precios");
            Console.WriteLine("0. Volver");

            opcion = leerEntero("Opcion: ", 0, 10);

            if (opcion == 0)
            {
                break;
            }

            if (opcion == 1)
            {
                mostrarInventario();
                continue;
            }

            if (opcion == 8)
            {
                mostrarExistenciasBajas();
                continue;
            }

            if (opcion == 9)
            {
                mostrarValorInventario();
                continue;
            }

            if (opcion == 10)
            {
                mostrarHistorialPrecios();
                continue;
            }

            if (opcion == 2)
            {
                if (totalProductos >= MAX_PRODUCTOS)
                {
                    Console.WriteLine("Limite de productos alcanzado.");
                    continue;
                }

                string nombre = leerTexto("Nombre del perfume: ", 40);
                bool repetido = false;

                for (int i = 0; i < totalProductos; i++)
                {
                    if (nombresPerfumes[i] == nombre)
                    {
                        repetido = true;
                    }
                }

                if (repetido)
                {
                    Console.WriteLine("Ese perfume ya existe.");
                    continue;
                }

                double precio = leerPrecio("Precio: RD$ ");
                int stock = leerEntero("Existencias iniciales: ", 0, 1000000);

                nombresPerfumes[totalProductos] = nombre;
                preciosPerfumes[totalProductos] = precio;
                existencias[totalProductos] = stock;
                totalProductos++;

                if ((guardarMenuArchivo()) && (guardarInventario()))
                {
                    Console.WriteLine("Producto agregado y guardado.");
                    registrarAccion("Creo producto " + nombre);
                }
                else
                {
                    Console.WriteLine("Revise menu.txt e inventario.txt.");
                }

                continue;
            }

            mostrarInventario();

            int indice = leerEntero("Numero del producto (0 para cancelar): ", 0, totalProductos);

            if (indice == 0)
            {
                continue;
            }

            indice--;

            if (opcion == 3)
            {
                // NUEVO: recordar precio anterior ANTES de cambiar el arreglo.
                double precioAnterior = preciosPerfumes[indice];
                double precioNuevo = leerPrecio("Nuevo precio: RD$ ");

                if (precioNuevo == precioAnterior)
                {
                    Console.WriteLine("El precio no cambio.");
                    continue;
                }

                preciosPerfumes[indice] = precioNuevo;

                if (guardarMenuArchivo())
                {
                    // NUEVO: guardar una fila por cada cambio, sin borrar los anteriores.
                    guardarCambioPrecio(nombresPerfumes[indice], precioAnterior, precioNuevo);
                    Console.WriteLine("Precio actualizado.");
                    registrarAccion("Cambio precio " + nombresPerfumes[indice]);
                }
                else
                {
                    // Recuperar el precio anterior si falla el archivo principal.
                    preciosPerfumes[indice] = precioAnterior;
                }
            }

            if (opcion == 4)
            {
                int unidades = leerEntero("Unidades que entraron: ", 1, 1000000);

                if (existencias[indice] > 1000000 - unidades)
                {
                    Console.WriteLine("Se excede el limite de existencias.");
                    continue;
                }

                existencias[indice] += unidades;

                if (guardarInventario())
                {
                    Console.WriteLine("Existencias actualizadas.");
                    registrarAccion("Recibio inventario " + nombresPerfumes[indice]);
                }
            }

            if (opcion == 5)
            {
                int nuevo = leerEntero("Nueva cantidad disponible: ", 0, 1000000);

                existencias[indice] = nuevo;

                if (guardarInventario())
                {
                    Console.WriteLine("Existencias ajustadas.");
                    registrarAccion("Ajusto inventario " + nombresPerfumes[indice]);
                }
            }

            if (opcion == 6)
            {
                string nuevo = leerTexto("Nuevo nombre: ", 40);
                bool repetido = false;

                for (int i = 0; i < totalProductos; i++)
                {
                    if ((i != indice) && (nombresPerfumes[i] == nuevo))
                    {
                        repetido = true;
                    }
                }

                if (repetido)
                {
                    Console.WriteLine("Ya existe un producto con ese nombre.");
                    continue;
                }

                string anterior = nombresPerfumes[indice];

                nombresPerfumes[indice] = nuevo;

                if ((guardarMenuArchivo()) && (guardarInventario()))
                {
                    Console.WriteLine("Nombre actualizado.");
                    registrarAccion("Renombro " + anterior + " a " + nuevo);
                }
            }

            if (opcion == 7)
            {
                if (existencias[indice] > 0)
                {
                    Console.WriteLine("No se puede eliminar: tiene existencias.");
                    continue;
                }

                if (totalProductos == 1)
                {
                    Console.WriteLine("Debe existir al menos un producto.");
                    continue;
                }

                string nombre = nombresPerfumes[indice];

                for (int i = indice; i < totalProductos - 1; i++)
                {
                    nombresPerfumes[i] = nombresPerfumes[i + 1];
                    preciosPerfumes[i] = preciosPerfumes[i + 1];
                    existencias[i] = existencias[i + 1];
                }

                totalProductos--;

                if ((guardarMenuArchivo()) && (guardarInventario()))
                {
                    Console.WriteLine("Producto eliminado.");
                    registrarAccion("Elimino producto " + nombre);
                }
            }
        }
        while (opcion != 0);
    }

    static void listarUsuarios()
    {
        Console.WriteLine("\n===== USUARIOS REGISTRADOS =====");

        for (int i = 0; i < totalUsuarios; i++)
        {
            Console.WriteLine($"{i + 1}. {nombresUsuarios[i]} - {perfilesUsuarios[i]}");
        }
    }

    static void administrarUsuarios()
    {
        if (perfilActivo != "Dueno")
        {
            Console.WriteLine("Acceso denegado.");

            return;
        }

        int opcion = 0;

        do
        {
            Console.WriteLine("\n========= ADMINISTRAR USUARIOS =========");
            Console.WriteLine("1. Listar usuarios");
            Console.WriteLine("2. Crear usuario");
            Console.WriteLine("3. Cambiar clave de usuario");
            Console.WriteLine("4. Cambiar perfil (Dueno / Vendedor)");
            Console.WriteLine("5. Eliminar usuario");
            Console.WriteLine("0. Volver");

            opcion = leerEntero("Opcion: ", 0, 5);

            if (opcion == 0)
            {
                break;
            }

            if (opcion == 1)
            {
                listarUsuarios();
                continue;
            }

            if (opcion == 2)
            {
                if (totalUsuarios >= MAX_USUARIOS)
                {
                    Console.WriteLine("Limite de usuarios alcanzado.");
                    continue;
                }

                string nombre = leerTexto("Nuevo usuario: ", 15);

                if (buscarUsuario(nombre) != -1)
                {
                    Console.WriteLine("Ese nombre de usuario ya existe.");
                    continue;
                }

                string clave = leerTexto("Clave del nuevo usuario: ", 50);
                int tipo = leerEntero("Perfil (1 Dueno, 2 Vendedor): ", 1, 2);

                nombresUsuarios[totalUsuarios] = nombre;
                clavesUsuarios[totalUsuarios] = clave;
                perfilesUsuarios[totalUsuarios] = ((tipo == 1 ? "Dueno" : "Vendedor"));
                totalUsuarios++;

                if (guardarUsuarios())
                {
                    Console.WriteLine("Usuario creado.");
                    registrarAccion("Creo usuario " + nombre);
                }

                continue;
            }

            listarUsuarios();

            int indice = leerEntero("Numero de usuario (0 para cancelar): ", 0, totalUsuarios);

            if (indice == 0)
            {
                continue;
            }

            indice--;

            if (opcion == 3)
            {
                string clave = leerTexto("Nueva clave: ", 50);

                clavesUsuarios[indice] = clave;

                if (guardarUsuarios())
                {
                    Console.WriteLine("Clave actualizada.");
                    registrarAccion("Restablecio clave de " + nombresUsuarios[indice]);
                }
            }

            if (opcion == 4)
            {
                if (nombresUsuarios[indice] == usuarioActivo)
                {
                    Console.WriteLine("No puede cambiar su propio perfil mientras esta conectado.");
                    continue;
                }

                int tipo = leerEntero("Nuevo perfil (1 Dueno, 2 Vendedor): ", 1, 2);

                if (((tipo == 2) && (perfilesUsuarios[indice] == "Dueno")) && (contarDuenos() == 1))
                {
                    Console.WriteLine("Debe permanecer al menos un Dueno.");
                    continue;
                }

                perfilesUsuarios[indice] = ((tipo == 1 ? "Dueno" : "Vendedor"));

                if (guardarUsuarios())
                {
                    Console.WriteLine("Perfil actualizado.");
                    registrarAccion("Cambio perfil de " + nombresUsuarios[indice]);
                }
            }

            if (opcion == 5)
            {
                if (nombresUsuarios[indice] == usuarioActivo)
                {
                    Console.WriteLine("No puede eliminar la cuenta conectada.");
                    continue;
                }

                if ((perfilesUsuarios[indice] == "Dueno") && (contarDuenos() == 1))
                {
                    Console.WriteLine("No puede borrar el ultimo Dueno.");
                    continue;
                }

                string nombre = nombresUsuarios[indice];

                for (int i = indice; i < totalUsuarios - 1; i++)
                {
                    nombresUsuarios[i] = nombresUsuarios[i + 1];
                    clavesUsuarios[i] = clavesUsuarios[i + 1];
                    perfilesUsuarios[i] = perfilesUsuarios[i + 1];
                }

                totalUsuarios--;

                if (guardarUsuarios())
                {
                    Console.WriteLine("Usuario eliminado.");
                    registrarAccion("Elimino usuario " + nombre);
                }
            }
        }
        while (opcion != 0);
    }

    static void cambiarMiClave()
    {
        int indice = buscarUsuario(usuarioActivo);

        if (indice == -1)
        {
            return;
        }

        string anterior = leerTexto("Clave actual: ", 50);

        if (anterior != clavesUsuarios[indice])
        {
            Console.WriteLine("Clave actual incorrecta.");

            return;
        }

        string nueva = leerTexto("Clave nueva: ", 50);
        string confirmacion = leerTexto("Repetir clave nueva: ", 50);

        if (nueva != confirmacion)
        {
            Console.WriteLine("Las claves nuevas no coinciden.");

            return;
        }

        clavesUsuarios[indice] = nueva;

        if (guardarUsuarios())
        {
            Console.WriteLine("Clave cambiada correctamente.");
            registrarAccion("Cambio su propia clave");
        }
    }

    static void consultarVentas()
    {
        if (perfilActivo != "Dueno")
        {
            Console.WriteLine("Acceso denegado.");

            return;
        }

        StreamReader? archivo = Abrir_r("ventas.txt");

        if (archivo == null)
        {
            Console.WriteLine("Todavia no hay ventas.");

            return;
        }

        string linea = "";

        Console.WriteLine("\n================ HISTORIAL DE VENTAS ================");

        while (true)
        {
            string? lineaLeida11 = archivo?.ReadLine();

            if (lineaLeida11 != null)
            {
                linea = lineaLeida11;
            }

            if (lineaLeida11 == null)
            {
                break;
            }

            Console.WriteLine($"{linea}");
        }

        archivo?.Dispose();
    }

    static void buscarVenta()
    {
        if (perfilActivo != "Dueno")
        {
            Console.WriteLine("Acceso denegado.");

            return;
        }

        int buscado = leerEntero("Numero de recibo a buscar: ", 1, 100000000);
        StreamReader? archivo = Abrir_r("ventas.txt");

        if (archivo == null)
        {
            Console.WriteLine("Todavia no hay ventas.");

            return;
        }

        string linea = "";

        linea = (archivo?.ReadLine() ?? "");
        linea = (archivo?.ReadLine() ?? "");

        int numero = 0;
        bool encontrado = false;

        while (true)
        {
            bool datoValido12 = true;

            try
            {
                numero = int.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido12 = false;
            }

            if (!(datoValido12))
            {
                break;
            }

            linea = (archivo?.ReadLine() ?? "");

            if (numero == buscado)
            {
                Console.WriteLine($"Recibo: {numero} {linea}");

                encontrado = true;

                break;
            }
        }

        if (!(encontrado))
        {
            Console.WriteLine("No existe ese numero de recibo.");
        }

        archivo?.Dispose();
    }

    static void reporteVentas()
    {
        if (perfilActivo != "Dueno")
        {
            Console.WriteLine("Acceso denegado.");

            return;
        }

        StreamReader? archivo = Abrir_r("ventas.txt");

        if (archivo == null)
        {
            Console.WriteLine("Todavia no hay ventas.");

            return;
        }

        string linea = "";

        linea = (archivo?.ReadLine() ?? "");
        linea = (archivo?.ReadLine() ?? "");

        int numero = 0;
        int cantidad = 0;
        double suma = 0;

        while (true)
        {
            bool datoValido13 = true;

            try
            {
                numero = int.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido13 = false;
            }

            if (!(datoValido13))
            {
                break;
            }

            linea = (archivo?.ReadLine() ?? "");

            // El total monetario se encuentra al final de cada fila
            int posicion = linea.LastIndexOf(' ');
            string ultimoDato = linea.Substring(posicion + 1);

            suma += double.Parse(ultimoDato);
            cantidad++;
        }

        archivo?.Dispose();
        Console.WriteLine("\n===== REPORTE DE VENTAS =====");
        Console.WriteLine($"Numero de ventas: {cantidad}");
        Console.WriteLine($"Total recaudado con ITBIS: RD$ {suma:F2}");
    }

    static void consultarClientes()
    {
        if (perfilActivo != "Dueno")
        {
            Console.WriteLine("Acceso denegado.");

            return;
        }

        StreamReader? archivo = Abrir_r("cliente.txt");

        if (archivo == null)
        {
            Console.WriteLine("Todavia no hay clientes.");

            return;
        }

        string linea = "";

        Console.WriteLine("\n===== CLIENTES REGISTRADOS =====");

        while (true)
        {
            string? lineaLeida14 = archivo?.ReadLine();

            if (lineaLeida14 != null)
            {
                linea = lineaLeida14;
            }

            if (lineaLeida14 == null)
            {
                break;
            }

            Console.WriteLine($"{linea}");
        }

        archivo?.Dispose();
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
                bool datoValido15 = true;

                try
                {
                    numero = int.Parse(PalabraArchivo(archivo));
                }
                catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
                {
                    datoValido15 = false;
                }

                if (!(datoValido15))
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
            string? lineaLeida16 = lectura?.ReadLine();

            if (lineaLeida16 != null)
            {
                primeraLinea = lineaLeida16;
            }

            if (lineaLeida16 != null)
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

    static void guardarCambioPrecio(string producto, double anterior, double nuevo)
    {
        StreamWriter? archivo = Abrir_a("precios_historial.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error: precio cambiado pero no se registro el historial.");

            return;
        }

        archivo!.Write($"{obtenerFecha()} | {usuarioActivo} | {producto} | Antes: {anterior:F2} | Ahora: {nuevo:F2}\n");
        archivo?.Dispose();
    }

    static void mostrarHistorialPrecios()
    {
        if (perfilActivo != "Dueno")
        {
            Console.WriteLine("Acceso denegado.");

            return;
        }

        StreamReader? archivo = Abrir_r("precios_historial.txt");

        if (archivo == null)
        {
            Console.WriteLine("Aun no se ha modificado ningun precio.");

            return;
        }

        Console.WriteLine("\n===== HISTORIAL DE PRECIOS =====");

        string linea = "";

        while (true)
        {
            string? lineaLeida17 = archivo?.ReadLine();

            if (lineaLeida17 != null)
            {
                linea = lineaLeida17;
            }

            if (lineaLeida17 == null)
            {
                break;
            }

            Console.WriteLine($"{linea}");
        }

        archivo?.Dispose();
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
