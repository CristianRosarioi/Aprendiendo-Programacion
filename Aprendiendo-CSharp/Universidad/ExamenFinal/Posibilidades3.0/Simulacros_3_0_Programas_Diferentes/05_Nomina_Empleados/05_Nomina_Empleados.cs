// SIMULACRO 05 - CALCULO DE NOMINA Registrar empleados, horas trabajadas, horas extra y pago neto. Practica: struct, arreglos, funciones, switch, calculos y archivos. Las tasas son supuestos del ejercicio, no reglas laborales oficiales.
using System;
using System.IO;
using System.Linq;

class Programa
{
    class Empleado
    {
        public string codigo = "";
        public string nombre = "";
        public double tarifa = 0;
        public double horas = 0;
    }

    const int MAX = 50;
    static Empleado[] empleados = Enumerable.Range(0, MAX).Select(_ => new Empleado()).ToArray();
    static int cantidad = 0;

    static double sueldoBruto(Empleado e)
    {
        if (e.horas <= 40)
        {
            return e.horas * e.tarifa;
        }

        return 40 * e.tarifa + (e.horas - 40) * e.tarifa * 1.5;
    }

    static double descuento(Empleado e)
    {
        return sueldoBruto(e) * 0.05;
    }

    static double sueldoNeto(Empleado e)
    {
        return sueldoBruto(e) - descuento(e);
    }

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("nomina.txt");

        if (archivo == null)
        {
            return;
        }

        while (true)
        {
            bool condicion2 = cantidad < MAX;

            if (condicion2)
            {
                string? lineaLeida1 = archivo?.ReadLine();

                if (lineaLeida1 != null)
                {
                    empleados[cantidad].codigo = lineaLeida1;
                }

                condicion2 = lineaLeida1 != null;
            }

            if (!(condicion2))
            {
                break;
            }

            if (empleados[cantidad].codigo == "")
            {
                continue;
            }

            string? lineaLeida3 = archivo?.ReadLine();

            if (lineaLeida3 != null)
            {
                empleados[cantidad].nombre = lineaLeida3;
            }

            if (lineaLeida3 == null)
            {
                break;
            }

            bool datoValido4 = true;

            try
            {
                empleados[cantidad].tarifa = double.Parse(PalabraArchivo(archivo));
                empleados[cantidad].horas = double.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido4 = false;
            }

            if (!(datoValido4))
            {
                break;
            }

            archivo?.ReadLine();

            cantidad++;
        }

        archivo?.Dispose();
    }

    static void guardar()
    {
        StreamWriter? archivo = Abrir_w("nomina.txt");

        if (archivo == null)
        {
            Console.Write("Error al guardar.\n");

            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            archivo!.Write($"{empleados[i].codigo}\n{empleados[i].nombre}\n{empleados[i].tarifa:g6} {empleados[i].horas:g6}\n");
        }

        archivo?.Dispose();
    }

    static void registrar()
    {
        if (cantidad == MAX)
        {
            Console.Write("Limite alcanzado.\n");

            return;
        }

        Empleado e = new();

        DescartarLinea();
        Console.Write("Codigo: ");
        e.codigo = (Console.ReadLine() ?? "");
        Console.Write("Nombre: ");
        e.nombre = (Console.ReadLine() ?? "");
        Console.Write("Pago por hora: ");
        e.tarifa = double.Parse(LeerPalabra());
        Console.Write("Horas de la semana: ");
        e.horas = double.Parse(LeerPalabra());

        if ((((e.codigo == "") || (e.nombre == "")) || (e.tarifa <= 0)) || (e.horas < 0))
        {
            Console.Write("Datos invalidos.\n");

            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            if (empleados[i].codigo == e.codigo)
            {
                Console.Write("Codigo repetido.\n");

                return;
            }
        }

        empleados[cantidad] = e;
        cantidad++;

        guardar();
        Console.Write("Empleado agregado.\n");
    }

    static void reporte()
    {
        double total = 0;

        Console.WriteLine($"{"Empleado",-23}{"Bruto",12}{"Descuento",12}{"Neto",12}");

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"{empleados[i].nombre,-23}{sueldoBruto(empleados[i]),12:F2}{descuento(empleados[i]),12:F2}{sueldoNeto(empleados[i]),12:F2}");

            total += sueldoNeto(empleados[i]);
        }

        Console.WriteLine($"TOTAL A PAGAR: RD$ {total:F2}");
    }

    static void actualizarHoras()
    {
        string codigo = "";

        DescartarLinea();
        Console.Write("Codigo del empleado: ");
        codigo = (Console.ReadLine() ?? "");

        for (int i = 0; i < cantidad; i++)
        {
            if (empleados[i].codigo == codigo)
            {
                double horas = 0;

                Console.Write("Nuevas horas: ");
                horas = double.Parse(LeerPalabra());

                if (horas < 0)
                {
                    Console.Write("Horas invalidas.\n");

                    return;
                }

                empleados[i].horas = horas;

                guardar();
                Console.Write("Horas actualizadas.\n");

                return;
            }
        }

        Console.Write("No encontrado.\n");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        cargar();

        int opcion = 0;

        do
        {
            Console.Write("\n=== NOMINA SEMANAL ===\n1. Registrar empleado\n2. Cambiar horas\n3. Ver nomina\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                registrar();
            }
            else if (opcion == 2)
            {
                actualizarHoras();
            }
            else if (opcion == 3)
            {
                reporte();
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
