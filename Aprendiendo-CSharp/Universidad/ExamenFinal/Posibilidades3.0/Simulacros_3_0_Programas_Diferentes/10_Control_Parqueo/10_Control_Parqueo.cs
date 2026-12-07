// SIMULACRO 10 - CONTROL DE PARQUEO Registrar entradas por placa, salidas con cobro y espacios disponibles. Practica: struct, arreglos, funciones, while, switch y fstream. Las horas se introducen manualmente para practicar calculos.
using System;
using System.IO;
using System.Linq;

class Programa
{
    class Vehiculo
    {
        public string placa = "";
        public int horaEntrada = 0;
        public bool ocupado = false;
    }

    const int ESPACIOS = 12;
    const double TARIFA_HORA = 80;
    static Vehiculo[] espacios = Enumerable.Range(0, ESPACIOS).Select(_ => new Vehiculo()).ToArray();
    static double totalCobrado = 0;

    static void inicializar()
    {
        for (int i = 0; i < ESPACIOS; i++)
        {
            espacios[i].placa = "";
            espacios[i].horaEntrada = 0;
            espacios[i].ocupado = false;
        }
    }

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("parqueo.txt");

        if (archivo == null)
        {
            return;
        }

        bool datoValido1 = true;

        try
        {
            totalCobrado = double.Parse(PalabraArchivo(archivo));
        }
        catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
        {
            datoValido1 = false;
        }

        if (!(datoValido1))
        {
            archivo?.Dispose();

            return;
        }

        for (int i = 0; i < ESPACIOS; i++)
        {
            int ocupado = 0;
            bool datoValido2 = true;

            try
            {
                ocupado = int.Parse(PalabraArchivo(archivo));
                espacios[i].horaEntrada = int.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido2 = false;
            }

            if (!(datoValido2))
            {
                break;
            }

            archivo?.ReadLine();
            string? lineaLeida3 = archivo?.ReadLine();

            if (lineaLeida3 != null)
            {
                espacios[i].placa = lineaLeida3;
            }

            if (lineaLeida3 == null)
            {
                break;
            }

            espacios[i].ocupado = ocupado == 1;
        }

        archivo?.Dispose();
    }

    static void guardar()
    {
        StreamWriter? archivo = Abrir_w("parqueo.txt");

        if (archivo == null)
        {
            Console.Write("Error al guardar.\n");

            return;
        }

        archivo!.Write($"{totalCobrado:g6}\n");

        for (int i = 0; i < ESPACIOS; i++)
        {
            archivo!.Write($"{(((espacios[i].ocupado) ? 1 : 0))} {espacios[i].horaEntrada}\n{espacios[i].placa}\n");
        }

        archivo?.Dispose();
    }

    static int buscarPlaca(string placa)
    {
        for (int i = 0; i < ESPACIOS; i++)
        {
            if ((espacios[i].ocupado) && (espacios[i].placa == placa))
            {
                return i;
            }
        }

        return -1;
    }

    static void mostrar()
    {
        int libres = 0;

        for (int i = 0; i < ESPACIOS; i++)
        {
            Console.Write($"Espacio {i + 1}: ");

            if (espacios[i].ocupado)
            {
                Console.Write($"{espacios[i].placa} (hora {espacios[i].horaEntrada})\n");
            }
            else
            {
                Console.Write("Libre\n");

                libres++;
            }
        }

        Console.WriteLine($"Espacios disponibles: {libres}");
    }

    static void entrada()
    {
        string placa = "";
        int hora = 0;

        DescartarLinea();
        Console.Write("Placa: ");
        placa = (Console.ReadLine() ?? "");

        if ((placa == "") || (buscarPlaca(placa) != -1))
        {
            Console.Write("Placa invalida o ya estacionada.\n");

            return;
        }

        Console.Write("Hora de entrada (0-23): ");
        hora = int.Parse(LeerPalabra());

        if ((hora < 0) || (hora > 23))
        {
            Console.Write("Hora invalida.\n");

            return;
        }

        for (int i = 0; i < ESPACIOS; i++)
        {
            if (!(espacios[i].ocupado))
            {
                espacios[i].placa = placa;
                espacios[i].horaEntrada = hora;
                espacios[i].ocupado = true;

                guardar();
                Console.WriteLine($"Entrada registrada en espacio {i + 1}");

                return;
            }
        }

        Console.Write("Parqueo lleno.\n");
    }

    static void salida()
    {
        string placa = "";
        int horaSalida = 0;

        DescartarLinea();
        Console.Write("Placa: ");
        placa = (Console.ReadLine() ?? "");

        int i = buscarPlaca(placa);

        if (i == -1)
        {
            Console.Write("Vehiculo no encontrado.\n");

            return;
        }

        Console.Write("Hora de salida (0-23): ");
        horaSalida = int.Parse(LeerPalabra());

        if ((horaSalida < 0) || (horaSalida > 23))
        {
            Console.Write("Hora invalida.\n");

            return;
        }

        int horas = horaSalida - espacios[i].horaEntrada;

        if (horas < 0)
        {
            horas += 24;
        }

        // Si la salida ocurre al dia siguiente
        if (horas == 0)
        {
            horas = 1;
        }

        // Cobro minimo de una hora
        double cobro = horas * TARIFA_HORA;

        Console.WriteLine($"Horas: {horas} | Total RD$ {cobro:F2}");

        totalCobrado += cobro;
        espacios[i].placa = "";
        espacios[i].horaEntrada = 0;
        espacios[i].ocupado = false;

        guardar();
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        inicializar();
        cargar();

        int opcion = 0;

        do
        {
            Console.Write("\n=== PARQUEO ===\n1. Ver espacios\n2. Registrar entrada\n3. Registrar salida\n4. Total cobrado\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                mostrar();
            }
            else if (opcion == 2)
            {
                entrada();
            }
            else if (opcion == 3)
            {
                salida();
            }
            else if (opcion == 4)
            {
                Console.WriteLine($"RD$ {totalCobrado:F2}");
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
