// SIMULACRO 04 - AGENDA DE CONTACTOS Permite registrar, buscar, eliminar y listar contactos desde contactos.txt. Practica: struct, arreglos, getline, for, switch y fstream.
using System;
using System.IO;
using System.Linq;

class Programa
{
    class Contacto
    {
        public string nombre = "";
        public string telefono = "";
        public string correo = "";
    }

    const int MAX = 100;
    static Contacto[] contactos = Enumerable.Range(0, MAX).Select(_ => new Contacto()).ToArray();
    static int cantidad = 0;

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("contactos.txt");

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
                    contactos[cantidad].nombre = lineaLeida1;
                }

                condicion2 = lineaLeida1 != null;
            }

            if (!(condicion2))
            {
                break;
            }

            if (contactos[cantidad].nombre == "")
            {
                continue;
            }

            string? lineaLeida3 = archivo?.ReadLine();

            if (lineaLeida3 != null)
            {
                contactos[cantidad].telefono = lineaLeida3;
            }

            if (lineaLeida3 == null)
            {
                break;
            }

            string? lineaLeida4 = archivo?.ReadLine();

            if (lineaLeida4 != null)
            {
                contactos[cantidad].correo = lineaLeida4;
            }

            if (lineaLeida4 == null)
            {
                break;
            }

            cantidad++;
        }

        archivo?.Dispose();
    }

    static void guardar()
    {
        StreamWriter? archivo = Abrir_w("contactos.txt");

        if (archivo == null)
        {
            Console.Write("Error de escritura.\n");

            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            archivo!.Write($"{contactos[i].nombre}\n{contactos[i].telefono}\n{contactos[i].correo}\n");
        }

        archivo?.Dispose();
    }

    static void registrar()
    {
        if (cantidad == MAX)
        {
            Console.Write("Agenda llena.\n");

            return;
        }

        Contacto c = new();

        DescartarLinea();
        Console.Write("Nombre: ");
        c.nombre = (Console.ReadLine() ?? "");
        Console.Write("Telefono: ");
        c.telefono = (Console.ReadLine() ?? "");
        Console.Write("Correo: ");
        c.correo = (Console.ReadLine() ?? "");

        if ((c.nombre == "") || (c.telefono == ""))
        {
            Console.Write("Faltan datos obligatorios.\n");

            return;
        }

        contactos[cantidad] = c;
        cantidad++;

        guardar();
        Console.Write("Contacto guardado.\n");
    }

    static void listar()
    {
        if (cantidad == 0)
        {
            Console.Write("Agenda vacia.\n");
        }

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"{i + 1}. {contactos[i].nombre} | {contactos[i].telefono} | {contactos[i].correo}");
        }
    }

    static void buscar()
    {
        string texto = "";

        DescartarLinea();
        Console.Write("Nombre o parte del nombre: ");
        texto = (Console.ReadLine() ?? "");

        bool encontrado = false;

        for (int i = 0; i < cantidad; i++)
        {
            if (contactos[i].nombre.IndexOf(texto) != -1)
            {
                Console.WriteLine($"{contactos[i].nombre} | {contactos[i].telefono} | {contactos[i].correo}");

                encontrado = true;
            }
        }

        if (!(encontrado))
        {
            Console.Write("No hay coincidencias.\n");
        }
    }

    static void eliminar()
    {
        int numero = 0;

        listar();
        Console.Write("Numero de contacto a eliminar: ");
        numero = int.Parse(LeerPalabra());

        if ((numero < 1) || (numero > cantidad))
        {
            Console.Write("Numero invalido.\n");

            return;
        }

        for (int i = numero - 1; i < cantidad - 1; i++)
        {
            contactos[i] = contactos[i + 1];
        }

        cantidad--;

        guardar();
        Console.Write("Contacto eliminado.\n");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        cargar();

        int opcion = 0;

        do
        {
            Console.Write("\n=== AGENDA ===\n1. Registrar\n2. Listar\n3. Buscar\n4. Eliminar\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                registrar();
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
                eliminar();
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
