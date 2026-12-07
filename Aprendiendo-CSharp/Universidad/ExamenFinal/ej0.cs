// Sigue validarDueno, quitarEspacios, cargarVentas, mostrarMenu, mostrarCuadre en el programa y observa la salida «Seleccione una opcio».
using System;
using System.IO;
using System.Linq;

class Programa
{
    class Venta
    {
        public int recibo = 0;
        public string usuario = "";
        public string cliente = "";
        public string fecha = "";
        public double total = 0;
    }

    const int MAX_VENTAS = 1000;
    static Venta[] ventas = Enumerable.Range(0, MAX_VENTAS).Select(_ => new Venta()).ToArray();
    static int totalVentas = 0;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int opcion = 0;
        string fecha = "";

        // Verificar que sea el dueno
        if (!(validarDueno()))
        {
            return 0;
        }

        // Leer las ventas guardadas
        if (!(cargarVentas()))
        {
            return 0;
        }

        do
        {
            mostrarMenu();
            Console.Write("\nSeleccione una opcion: ");
            opcion = int.Parse(LeerPalabra());

            while ((opcion < 0) || (opcion > 2))
            {
                Console.Write("Opcion invalida. Seleccione del 0 al 2: ");
                opcion = int.Parse(LeerPalabra());
            }

            if (opcion == 1)
            {
                // Mostrar todas las ventas
                mostrarCuadre("");
            }
            else if (opcion == 2)
            {
                // Consultar ventas de una fecha
                DescartarLinea();
                Console.Write("\nIntroduzca la fecha (dd/mm/aaaa): ");
                fecha = (Console.ReadLine() ?? "");
                mostrarCuadre(fecha);
            }
        }
        while (opcion != 0);

        Console.WriteLine("\nPrograma finalizado.");

        return 0;
    }

    static bool validarDueno()
    {
        string usuario = "";
        string clave = "";
        string usuarioGuardado = "";
        string claveGuardada = "";
        string perfilGuardado = "";

        Console.WriteLine("\n======= ACCESO DEL DUENO =======");
        Console.Write("Usuario: ");
        usuario = (Console.ReadLine() ?? "");
        Console.Write("Clave: ");
        clave = (Console.ReadLine() ?? "");

        StreamReader? archivo = Abrir_r("usuarios.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al abrir usuarios.txt");

            return false;
        }

        // Recorrer los usuarios registrados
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

                // Leer el perfil del usuario
                string? lineaLeida3 = archivo?.ReadLine();

                if (lineaLeida3 != null)
                {
                    perfilGuardado = lineaLeida3;
                }

                if (lineaLeida3 == null)
                {
                    perfilGuardado = "";
                }

                // Usuarios antiguos sin perfil
                if (perfilGuardado == "")
                {
                    perfilGuardado = "Vendedor";
                }

                // Comprobar usuario y contrasena
                if ((usuario == usuarioGuardado) && (clave == claveGuardada))
                {
                    archivo?.Dispose();

                    // Comprobar que sea el dueno
                    if (perfilGuardado == "Dueno")
                    {
                        Console.WriteLine("\nAcceso autorizado.");

                        return true;
                    }
                    else
                    {
                        Console.WriteLine("\nAcceso denegado.");
                        Console.WriteLine("Solo el dueno puede consultar el cuadre.");

                        return false;
                    }
                }
            }
        }

        archivo?.Dispose();
        Console.WriteLine("\nUsuario o clave incorrectos.");
        Console.WriteLine("Acceso denegado.");

        return false;
    }

    static string quitarEspacios(string texto)
    {
        while ((texto.Length > 0) && (texto[0] == ' '))
        {
            texto = texto.Remove(0, 1);
        }

        while ((texto.Length > 0) && (texto[texto.Length - 1] == ' '))
        {
            texto = texto.Remove(texto.Length - 1, 1);
        }

        return texto;
    }

    static bool cargarVentas()
    {
        StreamReader? archivo = Abrir_r("ventas.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al abrir ventas.txt");

            return false;
        }

        string linea = "";

        // Saltar el encabezado y la linea separadora
        linea = (archivo?.ReadLine() ?? "");
        linea = (archivo?.ReadLine() ?? "");

        // Leer cada venta del archivo
        while (true)
        {
            string? lineaLeida4 = archivo?.ReadLine();

            if (lineaLeida4 != null)
            {
                linea = lineaLeida4;
            }

            if (lineaLeida4 == null)
            {
                break;
            }

            if (linea == "")
            {
                continue;
            }

            if (totalVentas >= MAX_VENTAS)
            {
                Console.WriteLine("Se alcanzo el limite de ventas.");
                break;
            }

            // Las columnas siguen el formato de la etapa 6
            if (linea.Length < 84)
            {
                continue;
            }

            int numero = int.Parse(linea.Substring(0, 12));

            if (numero <= 0)
            {
                continue;
            }

            ventas[totalVentas].recibo = numero;
            ventas[totalVentas].usuario = quitarEspacios(linea.Substring(12, 27));
            ventas[totalVentas].cliente = quitarEspacios(linea.Substring(39, 30));
            ventas[totalVentas].fecha = quitarEspacios(linea.Substring(69, 14));
            ventas[totalVentas].total = double.Parse(linea.Substring(83));
            totalVentas++;
        }

        archivo?.Dispose();

        return true;
    }

    static void mostrarMenu()
    {
        Console.WriteLine("\n====================================");
        Console.WriteLine("       ACCESORIOS MASHIAJ");
        Console.WriteLine("         CUADRE DE VENTAS");
        Console.WriteLine("====================================");
        Console.WriteLine("1. Cuadre general de ventas");
        Console.WriteLine("2. Cuadre de ventas por fecha");
        Console.WriteLine("0. Salir");
    }

    static void mostrarCuadre(string fechaFiltro)
    {
        double totalGeneral = 0;
        int cantidadGeneral = 0;

        Console.WriteLine("\n=====================================================");
        Console.WriteLine("             REPORTE DE VENTAS");
        Console.WriteLine("=====================================================");

        if (fechaFiltro == "")
        {
            Console.WriteLine("Periodo: Todas las fechas");
        }
        else
        {
            Console.WriteLine($"Fecha consultada: {fechaFiltro}");
        }

        // Recorrer todos los usuarios registrados en las ventas
        for (int i = 0; i < totalVentas; i++)
        {
            // Filtrar por fecha si se selecciono una
            if ((fechaFiltro != "") && (ventas[i].fecha != fechaFiltro))
            {
                continue;
            }

            // Evitar mostrar dos veces el mismo usuario
            bool repetido = false;

            for (int j = 0; j < i; j++)
            {
                if ((ventas[j].usuario == ventas[i].usuario) && ((fechaFiltro == "") || (ventas[j].fecha == fechaFiltro)))
                {
                    repetido = true;

                    break;
                }
            }

            if (repetido)
            {
                continue;
            }

            double totalUsuario = 0;
            int cantidadUsuario = 0;

            Console.WriteLine("\n-----------------------------------------------------");
            Console.WriteLine($"VENDEDOR: {ventas[i].usuario}");
            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine($"{"Recibo",-10}{"Cliente",-25}{"Fecha",-14}{"Total",12}");
            Console.WriteLine("-----------------------------------------------------");

            // Buscar todas las ventas de este usuario
            for (int j = 0; j < totalVentas; j++)
            {
                if ((ventas[j].usuario == ventas[i].usuario) && ((fechaFiltro == "") || (ventas[j].fecha == fechaFiltro)))
                {
                    Console.WriteLine($"{ventas[j].recibo,-10}{ventas[j].cliente,-25}{ventas[j].fecha,-14}{ventas[j].total,12:F2}");

                    totalUsuario += ventas[j].total;
                    cantidadUsuario++;
                }
            }

            Console.WriteLine("-----------------------------------------------------");
            Console.WriteLine($"Cantidad de ventas: {cantidadUsuario}");
            Console.WriteLine($"TOTAL DEL VENDEDOR: RD$ {totalUsuario:F2}");

            // Acumular resultados generales
            totalGeneral += totalUsuario;
            cantidadGeneral += cantidadUsuario;
        }

        // Mostrar resultado final
        Console.WriteLine("\n=====================================================");
        Console.WriteLine("            CUADRE GENERAL");
        Console.WriteLine("=====================================================");
        Console.WriteLine($"Total de ventas realizadas: {cantidadGeneral}");
        Console.WriteLine($"TOTAL GENERAL RECAUDADO: RD$ {totalGeneral:F2}");
        Console.WriteLine("=====================================================");

        if (cantidadGeneral == 0)
        {
            Console.WriteLine("No se encontraron ventas para esta consulta.");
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

    static void DescartarLinea() => Console.ReadLine();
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
}
