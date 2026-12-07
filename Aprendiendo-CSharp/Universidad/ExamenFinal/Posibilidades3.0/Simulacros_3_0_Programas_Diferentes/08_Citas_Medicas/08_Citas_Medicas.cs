// SIMULACRO 08 - AGENDA DE CITAS MEDICAS Agendar, buscar por paciente, listar y cancelar citas. Practica: struct, arrays, switch, funciones, getline y fstream. Ejercicio de almacenamiento; no incluye informacion clinica sensible.
using System;
using System.IO;
using System.Linq;

class Programa
{
    class Cita
    {
        public int numero = 0;
        public string paciente = "";
        public string medico = "";
        public string fecha = "";
        public string hora = "";
    }

    const int MAX = 60;
    static Cita[] citas = Enumerable.Range(0, MAX).Select(_ => new Cita()).ToArray();
    static int cantidad = 0;

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("citas.txt");

        if (archivo == null)
        {
            return;
        }

        while (true)
        {
            bool condicion2 = cantidad < MAX;

            if (condicion2)
            {
                bool datoValido1 = true;

                try
                {
                    citas[cantidad].numero = int.Parse(PalabraArchivo(archivo));
                }
                catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
                {
                    datoValido1 = false;
                }

                condicion2 = datoValido1;
            }

            if (!(condicion2))
            {
                break;
            }

            archivo?.ReadLine();
            string? lineaLeida3 = archivo?.ReadLine();

            if (lineaLeida3 != null)
            {
                citas[cantidad].paciente = lineaLeida3;
            }

            if (lineaLeida3 == null)
            {
                break;
            }

            string? lineaLeida4 = archivo?.ReadLine();

            if (lineaLeida4 != null)
            {
                citas[cantidad].medico = lineaLeida4;
            }

            if (lineaLeida4 == null)
            {
                break;
            }

            string? lineaLeida5 = archivo?.ReadLine();

            if (lineaLeida5 != null)
            {
                citas[cantidad].fecha = lineaLeida5;
            }

            if (lineaLeida5 == null)
            {
                break;
            }

            string? lineaLeida6 = archivo?.ReadLine();

            if (lineaLeida6 != null)
            {
                citas[cantidad].hora = lineaLeida6;
            }

            if (lineaLeida6 == null)
            {
                break;
            }

            cantidad++;
        }

        archivo?.Dispose();
    }

    static void guardar()
    {
        StreamWriter? archivo = Abrir_w("citas.txt");

        if (archivo == null)
        {
            Console.Write("Error al guardar.\n");

            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            archivo!.Write($"{citas[i].numero}\n{citas[i].paciente}\n{citas[i].medico}\n{citas[i].fecha}\n{citas[i].hora}\n");
        }

        archivo?.Dispose();
    }

    static void listar()
    {
        if (cantidad == 0)
        {
            Console.Write("No hay citas.\n");
        }

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"#{citas[i].numero} | {citas[i].paciente} | Dr(a). {citas[i].medico} | {citas[i].fecha} {citas[i].hora}");
        }
    }

    static void agendar()
    {
        if (cantidad == MAX)
        {
            Console.Write("Agenda llena.\n");

            return;
        }

        Cita c = new();
        int mayor = 0;

        for (int i = 0; i < cantidad; i++)
        {
            if (citas[i].numero > mayor)
            {
                mayor = citas[i].numero;
            }
        }

        c.numero = mayor + 1;

        DescartarLinea();
        Console.Write("Paciente: ");
        c.paciente = (Console.ReadLine() ?? "");
        Console.Write("Medico: ");
        c.medico = (Console.ReadLine() ?? "");
        Console.Write("Fecha (dd/mm/aaaa): ");
        c.fecha = (Console.ReadLine() ?? "");
        Console.Write("Hora (hh:mm): ");
        c.hora = (Console.ReadLine() ?? "");

        if ((((c.paciente == "") || (c.medico == "")) || (c.fecha == "")) || (c.hora == ""))
        {
            Console.Write("Datos incompletos.\n");

            return;
        }

        // Evita dos citas para el mismo medico en fecha y hora identicas.
        for (int i = 0; i < cantidad; i++)
        {
            if (((citas[i].medico == c.medico) && (citas[i].fecha == c.fecha)) && (citas[i].hora == c.hora))
            {
                Console.Write("Ese horario esta ocupado.\n");

                return;
            }
        }

        citas[cantidad] = c;
        cantidad++;

        guardar();
        Console.Write($"Cita #{c.numero} agendada.\n");
    }

    static void buscar()
    {
        string nombre = "";

        DescartarLinea();
        Console.Write("Nombre o parte: ");
        nombre = (Console.ReadLine() ?? "");

        bool encontrada = false;

        for (int i = 0; i < cantidad; i++)
        {
            if (citas[i].paciente.IndexOf(nombre) != -1)
            {
                Console.WriteLine($"Cita #{citas[i].numero} - {citas[i].paciente} - {citas[i].fecha} {citas[i].hora}");

                encontrada = true;
            }
        }

        if (!(encontrada))
        {
            Console.Write("Sin coincidencias.\n");
        }
    }

    static void cancelar()
    {
        int numero = 0;

        Console.Write("Numero de cita: ");
        numero = int.Parse(LeerPalabra());

        for (int i = 0; i < cantidad; i++)
        {
            if (citas[i].numero == numero)
            {
                for (int j = i; j < cantidad - 1; j++)
                {
                    citas[j] = citas[j + 1];
                }

                cantidad--;

                guardar();
                Console.Write("Cita cancelada.\n");

                return;
            }
        }

        Console.Write("Cita inexistente.\n");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        cargar();

        int opcion = 0;

        do
        {
            Console.Write("\n=== CITAS ===\n1. Agendar\n2. Listar\n3. Buscar paciente\n4. Cancelar\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                agendar();
            }
            else if (opcion == 2)
            {
                listar();
            }
            else if (opcion == 3)
            {
                buscar();
            }
            else if (opcion == 4)
            {
                cancelar();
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
