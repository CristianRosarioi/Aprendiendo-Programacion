// Sigue los datos desde el mensaje «CUADRE DE VENTAS» hasta «No se encontraron ventas de este usuario».
using System;
using System.IO;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string usuario = "";
        string fecha = "";
        string linea = "";
        string cliente = "";
        int recibo = 0;
        int cantidadVentas = 0;
        double monto = 0;
        double totalVendido = 0;

        // Solicitar el vendedor y la fecha
        Console.WriteLine("======= CUADRE DE VENTAS =======");
        Console.Write("\nIntroduzca el usuario: ");
        usuario = (Console.ReadLine() ?? "");
        Console.Write("Introduzca la fecha (dd/mm/aaaa): ");
        fecha = (Console.ReadLine() ?? "");

        // Abrir el archivo para lectura
        StreamReader? archivo = Abrir_r("ventas.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al abrir ventas.txt");

            return 0;
        }

        // Saltar las dos lineas del encabezado
        linea = (archivo?.ReadLine() ?? "");
        linea = (archivo?.ReadLine() ?? "");
        Console.WriteLine($"\nVentas de: {usuario}");
        Console.WriteLine($"Fecha: {fecha}");
        Console.WriteLine("\n--------------------------------------------");

        // Recorrer las ventas guardadas
        while (true)
        {
            string? lineaLeida1 = archivo?.ReadLine();

            if (lineaLeida1 != null)
            {
                linea = lineaLeida1;
            }

            if (lineaLeida1 == null)
            {
                break;
            }

            // Validar que la fila contenga los datos
            if (linea.Length >= 84)
            {
                // Comparar el usuario y la fecha
                if ((linea.IndexOf(usuario + " (") == 12) && (linea.Substring(69, 10) == fecha))
                {
                    // Obtener los datos de la venta
                    recibo = int.Parse(linea.Substring(0, 12));
                    cliente = linea.Substring(39, 30);
                    monto = double.Parse(linea.Substring(83));

                    Console.WriteLine($"Recibo: {recibo}");
                    Console.WriteLine($"Cliente: {cliente}");
                    Console.WriteLine($"Total: RD$ {monto:F2}");
                    Console.WriteLine("--------------------------------------------");

                    // Acumular las ventas
                    totalVendido += monto;
                    cantidadVentas++;
                }
            }
        }

        // Mostrar los resultados
        if (cantidadVentas > 0)
        {
            Console.WriteLine($"\nCantidad de ventas: {cantidadVentas}");
            Console.WriteLine($"TOTAL VENDIDO: RD$ {totalVendido:F2}");
        }
        else
        {
            Console.WriteLine("\nNo se encontraron ventas de este usuario en esa fecha.");
        }

        // Cerrar el archivo
        archivo?.Dispose();

        return 0;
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
}
