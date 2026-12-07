// SIMULACRO 07 - RECEPCION DE HOTEL Reservar habitaciones, calcular estadia y liberar habitaciones. Practica: arreglos, struct, switch, funciones, validacion, archivos. Modelo sencillo: no se gestionan fechas reales ni reservas futuras.
using System;
using System.IO;
using System.Linq;

class Programa
{
    class Habitacion
    {
        public string cliente = "";
        public int noches = 0;
        public bool ocupada = false;
        public double tarifa = 0;
    }

    const int HAB = 8;
    static Habitacion[] habitaciones = Enumerable.Range(0, HAB).Select(_ => new Habitacion()).ToArray();

    static void iniciarTarifas()
    {
        for (int i = 0; i < HAB; i++)
        {
            habitaciones[i].cliente = "";
            habitaciones[i].noches = 0;
            habitaciones[i].ocupada = false;
            habitaciones[i].tarifa = (i < 4 ? 1800.0 : 2700.0);
        }
    }

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("habitaciones.txt");

        if (archivo == null)
        {
            return;
        }

        int ocupada = 0;
        int noches = 0;
        string nombre = "";

        for (int i = 0; i < HAB; i++)
        {
            bool datoValido1 = true;

            try
            {
                ocupada = int.Parse(PalabraArchivo(archivo));
                noches = int.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido1 = false;
            }

            if (!(datoValido1))
            {
                break;
            }

            archivo?.ReadLine();
            string? lineaLeida2 = archivo?.ReadLine();

            if (lineaLeida2 != null)
            {
                nombre = lineaLeida2;
            }

            if (lineaLeida2 == null)
            {
                break;
            }

            habitaciones[i].ocupada = ocupada == 1;
            habitaciones[i].noches = noches;
            habitaciones[i].cliente = nombre;
        }

        archivo?.Dispose();
    }

    static void guardar()
    {
        StreamWriter? archivo = Abrir_w("habitaciones.txt");

        if (archivo == null)
        {
            Console.Write("No se guardaron los datos.\n");

            return;
        }

        for (int i = 0; i < HAB; i++)
        {
            archivo!.Write($"{(((habitaciones[i].ocupada) ? 1 : 0))} {habitaciones[i].noches}\n{habitaciones[i].cliente}\n");
        }

        archivo?.Dispose();
    }

    static void listar()
    {
        for (int i = 0; i < HAB; i++)
        {
            Console.Write($"Habitacion {i + 101} | RD$ {habitaciones[i].tarifa:F2} | ");

            if (habitaciones[i].ocupada)
            {
                Console.WriteLine($"Ocupada: {habitaciones[i].cliente}");
            }
            else
            {
                Console.Write("Disponible\n");
            }
        }
    }

    static void reservar()
    {
        int numero = 0;
        int noches = 0;

        Console.Write("Habitacion (101-108): ");
        numero = int.Parse(LeerPalabra());

        int i = numero - 101;

        if (((i < 0) || (i >= HAB)) || (habitaciones[i].ocupada))
        {
            Console.Write("Habitacion invalida u ocupada.\n");

            return;
        }

        string nombre = "";

        DescartarLinea();
        Console.Write("Nombre del huesped: ");
        nombre = (Console.ReadLine() ?? "");
        Console.Write("Noches: ");
        noches = int.Parse(LeerPalabra());

        if ((nombre == "") || (noches <= 0))
        {
            Console.Write("Datos invalidos.\n");

            return;
        }

        habitaciones[i].cliente = nombre;
        habitaciones[i].noches = noches;
        habitaciones[i].ocupada = true;

        guardar();
        Console.WriteLine($"Reserva registrada. Total RD$ {noches * habitaciones[i].tarifa:F2}");
    }

    static void salida()
    {
        int numero = 0;

        Console.Write("Habitacion para salida: ");
        numero = int.Parse(LeerPalabra());

        int i = numero - 101;

        if (((i < 0) || (i >= HAB)) || (!(habitaciones[i].ocupada)))
        {
            Console.Write("No hay huesped en esa habitacion.\n");

            return;
        }

        Console.WriteLine($"Salida de {habitaciones[i].cliente}. Total RD$ {habitaciones[i].noches * habitaciones[i].tarifa:F2}");

        habitaciones[i].cliente = "";
        habitaciones[i].noches = 0;
        habitaciones[i].ocupada = false;

        guardar();
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        iniciarTarifas();
        cargar();

        int opcion = 0;

        do
        {
            Console.Write("\n=== HOTEL ===\n1. Ver habitaciones\n2. Registrar entrada\n3. Registrar salida\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                listar();
            }
            else if (opcion == 2)
            {
                reservar();
            }
            else if (opcion == 3)
            {
                salida();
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
