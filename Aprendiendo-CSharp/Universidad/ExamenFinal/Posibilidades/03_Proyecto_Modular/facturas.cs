// Presenta los importes de la venta y escribe el recibo detallado.
using System;
using System.IO;
using System.Linq;

partial class Programa
{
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
}
