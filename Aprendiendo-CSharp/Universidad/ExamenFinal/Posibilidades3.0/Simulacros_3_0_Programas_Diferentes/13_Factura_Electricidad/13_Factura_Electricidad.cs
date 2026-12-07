// SIMULACRO 13 - FACTURACION DE ENERGIA ELECTRICA Calcular factura segun consumo kWh, guardar y consultar historial. Practica: funciones con return, if/else, switch, fstream, setw. Tarifas ficticias para el ejercicio: NO son tarifas oficiales.
using System;
using System.IO;

class Programa
{
    static double calcularConsumo(double kwh)
    {
        // Tramos simulados: primeros 100 a 6, siguientes 100 a 8, resto a 10.
        if (kwh <= 100)
        {
            return kwh * 6;
        }

        if (kwh <= 200)
        {
            return 100 * 6 + (kwh - 100) * 8;
        }

        return 100 * 6 + 100 * 8 + (kwh - 200) * 10;
    }

    static double calcularTotal(double kwh)
    {
        return calcularConsumo(kwh) + 150;
    }

    static void generarFactura()
    {
        string cliente = "";
        string contrato = "";
        double anterior = 0;
        double actual = 0;

        DescartarLinea();
        Console.Write("Numero de contrato: ");
        contrato = (Console.ReadLine() ?? "");
        Console.Write("Nombre del cliente: ");
        cliente = (Console.ReadLine() ?? "");
        Console.Write("Lectura anterior: ");
        anterior = double.Parse(LeerPalabra());
        Console.Write("Lectura actual: ");
        actual = double.Parse(LeerPalabra());

        if ((((contrato == "") || (cliente == "")) || (anterior < 0)) || (actual < anterior))
        {
            Console.Write("Lecturas o datos invalidos.\n");

            return;
        }

        double kwh = actual - anterior;
        double baseNumero = calcularConsumo(kwh);
        double total = calcularTotal(kwh);

        Console.WriteLine("\n========== FACTURA ELECTRICA ==========");
        Console.WriteLine($"Contrato: {contrato}\nCliente: {cliente}");
        Console.WriteLine($"Consumo: {kwh:F2} kWh");
        Console.WriteLine($"Energia: RD$ {baseNumero:F2}");
        Console.WriteLine("Cargo fijo: RD$ 150.00");
        Console.WriteLine($"TOTAL: RD$ {total:F2}");

        StreamWriter? archivo = Abrir_a("facturas_electricas.txt");

        if (archivo == null)
        {
            Console.Write("Error al guardar la factura.\n");

            return;
        }

        archivo!.Write($"{contrato}\n{cliente}\n{kwh:F2} {baseNumero:F2} {total:F2}\n");
        archivo?.Dispose();
        Console.Write("Factura agregada al historial.\n");
    }

    static void consultarHistorial()
    {
        StreamReader? archivo = Abrir_r("facturas_electricas.txt");

        if (archivo == null)
        {
            Console.Write("No hay facturas guardadas.\n");

            return;
        }

        string contrato = "";
        string cliente = "";
        double kwh = 0;
        double baseNumero = 0;
        double total = 0;

        Console.Write($"{"Contrato",-15}{"Cliente",-24}{"kWh",-12}Total\n");

        while (true)
        {
            string? lineaLeida1 = archivo?.ReadLine();

            if (lineaLeida1 != null)
            {
                contrato = lineaLeida1;
            }

            if (lineaLeida1 == null)
            {
                break;
            }

            if (contrato == "")
            {
                continue;
            }

            string? lineaLeida2 = archivo?.ReadLine();

            if (lineaLeida2 != null)
            {
                cliente = lineaLeida2;
            }

            if (lineaLeida2 == null)
            {
                break;
            }

            bool datoValido3 = true;

            try
            {
                kwh = double.Parse(PalabraArchivo(archivo));
                baseNumero = double.Parse(PalabraArchivo(archivo));
                total = double.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido3 = false;
            }

            if (!(datoValido3))
            {
                break;
            }

            archivo?.ReadLine();
            Console.WriteLine($"{contrato,-15}{cliente,-24}{kwh,-12:F2}{total:F2}");
        }

        archivo?.Dispose();
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int opcion = 0;

        do
        {
            Console.Write("\n=== ENERGIA ELECTRICA ===\n1. Calcular y guardar factura\n2. Ver facturas anteriores\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                generarFactura();
            }
            else if (opcion == 2)
            {
                consultarHistorial();
            }
            else if (opcion == 0)
            {
            }
            else
            {
                Console.Write("Opcion invalida.\n");
            }
        }
        while (opcion != 0);

        return 0;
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
