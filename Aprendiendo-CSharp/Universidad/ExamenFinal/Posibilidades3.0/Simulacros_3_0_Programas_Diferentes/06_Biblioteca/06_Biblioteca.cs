// SIMULACRO 06 - PRESTAMOS DE BIBLIOTECA Registrar libros, prestar ejemplares, devolverlos y buscar titulos. Practica: struct, arrays, funciones, switch, getline, fstream.
using System;
using System.IO;
using System.Linq;

class Programa
{
    class Libro
    {
        public string codigo = "";
        public string titulo = "";
        public string autor = "";
        public int disponibles = 0;
        public int prestados = 0;
    }

    const int MAX = 40;
    static Libro[] libros = Enumerable.Range(0, MAX).Select(_ => new Libro()).ToArray();
    static int cantidad = 0;

    static int buscarCodigo(string codigo)
    {
        for (int i = 0; i < cantidad; i++)
        {
            if (libros[i].codigo == codigo)
            {
                return i;
            }
        }

        return -1;
    }

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("biblioteca.txt");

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
                    libros[cantidad].codigo = lineaLeida1;
                }

                condicion2 = lineaLeida1 != null;
            }

            if (!(condicion2))
            {
                break;
            }

            if (libros[cantidad].codigo == "")
            {
                continue;
            }

            string? lineaLeida3 = archivo?.ReadLine();

            if (lineaLeida3 != null)
            {
                libros[cantidad].titulo = lineaLeida3;
            }

            if (lineaLeida3 == null)
            {
                break;
            }

            string? lineaLeida4 = archivo?.ReadLine();

            if (lineaLeida4 != null)
            {
                libros[cantidad].autor = lineaLeida4;
            }

            if (lineaLeida4 == null)
            {
                break;
            }

            bool datoValido5 = true;

            try
            {
                libros[cantidad].disponibles = int.Parse(PalabraArchivo(archivo));
                libros[cantidad].prestados = int.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido5 = false;
            }

            if (!(datoValido5))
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
        StreamWriter? archivo = Abrir_w("biblioteca.txt");

        if (archivo == null)
        {
            Console.Write("Error al guardar.\n");

            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            archivo!.Write($"{libros[i].codigo}\n{libros[i].titulo}\n{libros[i].autor}\n{libros[i].disponibles} {libros[i].prestados}\n");
        }

        archivo?.Dispose();
    }

    static void listar()
    {
        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"{libros[i].codigo} | {libros[i].titulo} | {libros[i].autor} | Libres: {libros[i].disponibles} | Prestados: {libros[i].prestados}");
        }

        if (cantidad == 0)
        {
            Console.Write("No hay libros.\n");
        }
    }

    static void registrar()
    {
        if (cantidad == MAX)
        {
            Console.Write("Catalogo lleno.\n");

            return;
        }

        Libro libro = new();

        DescartarLinea();
        Console.Write("Codigo: ");
        libro.codigo = (Console.ReadLine() ?? "");

        if ((libro.codigo == "") || (buscarCodigo(libro.codigo) != -1))
        {
            Console.Write("Codigo invalido o repetido.\n");

            return;
        }

        Console.Write("Titulo: ");
        libro.titulo = (Console.ReadLine() ?? "");
        Console.Write("Autor: ");
        libro.autor = (Console.ReadLine() ?? "");
        Console.Write("Ejemplares: ");
        libro.disponibles = int.Parse(LeerPalabra());

        if ((libro.titulo == "") || (libro.disponibles < 0))
        {
            Console.Write("Datos invalidos.\n");

            return;
        }

        libro.prestados = 0;
        libros[cantidad] = libro;
        cantidad++;

        guardar();
        Console.Write("Libro registrado.\n");
    }

    static void movimiento(bool prestar)
    {
        string codigo = "";

        DescartarLinea();
        Console.Write("Codigo: ");
        codigo = (Console.ReadLine() ?? "");

        int i = buscarCodigo(codigo);

        if (i == -1)
        {
            Console.Write("Libro no encontrado.\n");

            return;
        }

        if (prestar)
        {
            if (libros[i].disponibles == 0)
            {
                Console.Write("Sin ejemplares disponibles.\n");

                return;
            }

            libros[i].disponibles--;
            libros[i].prestados++;

            Console.Write("Prestamo registrado.\n");
        }
        else
        {
            if (libros[i].prestados == 0)
            {
                Console.Write("No hay prestamos pendientes.\n");

                return;
            }

            libros[i].prestados--;
            libros[i].disponibles++;

            Console.Write("Devolucion registrada.\n");
        }

        guardar();
    }

    static void buscarTitulo()
    {
        string texto = "";

        DescartarLinea();
        Console.Write("Parte del titulo: ");
        texto = (Console.ReadLine() ?? "");

        bool hay = false;

        for (int i = 0; i < cantidad; i++)
        {
            if (libros[i].titulo.IndexOf(texto) != -1)
            {
                Console.Write($"{libros[i].codigo} - {libros[i].titulo} ({libros[i].disponibles} libres)\n");

                hay = true;
            }
        }

        if (!(hay))
        {
            Console.Write("Sin resultados.\n");
        }
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        cargar();

        int opcion = 0;

        do
        {
            Console.Write("\n=== BIBLIOTECA ===\n1. Registrar libro\n2. Listar\n3. Prestar\n4. Devolver\n5. Buscar titulo\n0. Salir\nOpcion: ");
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
                movimiento(true);
            }
            else if (opcion == 4)
            {
                movimiento(false);
            }
            else if (opcion == 5)
            {
                buscarTitulo();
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
