// Calcula los importes, asigna un número al recibo y registra la venta.
using System;
using System.IO;
using System.Linq;

partial class Programa
{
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
}
