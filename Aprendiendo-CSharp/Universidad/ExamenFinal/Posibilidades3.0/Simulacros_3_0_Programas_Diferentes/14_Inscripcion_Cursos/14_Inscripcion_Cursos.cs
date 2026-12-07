// SIMULACRO 14 - SISTEMA DE INSCRIPCION A CURSOS Cursos con cupos limitados, inscribir estudiantes y consultar inscritos. Practica: arreglos de struct, funciones, switch, ciclos y archivos.
using System;
using System.IO;
using System.Linq;

class Programa
{
    class Curso
    {
        public string nombre = "";
        public int cupo = 0;
        public int inscritos = 0;
    }

    class Inscripcion
    {
        public string matricula = "";
        public string estudiante = "";
        public int curso = 0;
    }

    const int CURSOS = 4;
    const int MAX_INSCRITOS = 60;
    static Curso[] cursos = Enumerable.Range(0, CURSOS).Select(_ => new Curso()).ToArray();
    static Inscripcion[] registro = Enumerable.Range(0, MAX_INSCRITOS).Select(_ => new Inscripcion()).ToArray();
    static int cantidad = 0;

    static void iniciar()
    {
        cursos[0].nombre = "Programacion I";
        cursos[0].cupo = 3;
        cursos[0].inscritos = 0;
        cursos[1].nombre = "Matematica I";
        cursos[1].cupo = 4;
        cursos[1].inscritos = 0;
        cursos[2].nombre = "Fisica I";
        cursos[2].cupo = 3;
        cursos[2].inscritos = 0;
        cursos[3].nombre = "Ingles I";
        cursos[3].cupo = 4;
        cursos[3].inscritos = 0;
    }

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("inscripciones.txt");

        if (archivo == null)
        {
            return;
        }

        Inscripcion r = new();

        while (true)
        {
            bool condicion2 = cantidad < MAX_INSCRITOS;

            if (condicion2)
            {
                string? lineaLeida1 = archivo?.ReadLine();

                if (lineaLeida1 != null)
                {
                    r.matricula = lineaLeida1;
                }

                condicion2 = lineaLeida1 != null;
            }

            if (!(condicion2))
            {
                break;
            }

            if (r.matricula == "")
            {
                continue;
            }

            string? lineaLeida3 = archivo?.ReadLine();

            if (lineaLeida3 != null)
            {
                r.estudiante = lineaLeida3;
            }

            if (lineaLeida3 == null)
            {
                break;
            }

            bool datoValido4 = true;

            try
            {
                r.curso = int.Parse(PalabraArchivo(archivo));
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

            if (((r.curso < 0) || (r.curso >= CURSOS)) || (cursos[r.curso].inscritos >= cursos[r.curso].cupo))
            {
                continue;
            }

            registro[cantidad] = r;
            cantidad++;
            cursos[r.curso].inscritos++;
        }

        archivo?.Dispose();
    }

    static void guardar()
    {
        StreamWriter? archivo = Abrir_w("inscripciones.txt");

        if (archivo == null)
        {
            Console.Write("Error al guardar.\n");

            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            archivo!.Write($"{registro[i].matricula}\n{registro[i].estudiante}\n{registro[i].curso}\n");
        }

        archivo?.Dispose();
    }

    static void mostrarCursos()
    {
        for (int i = 0; i < CURSOS; i++)
        {
            Console.WriteLine($"{i + 1}. {cursos[i].nombre} | Disponibles: {cursos[i].cupo - cursos[i].inscritos}");
        }
    }

    static void inscribir()
    {
        if (cantidad >= MAX_INSCRITOS)
        {
            Console.Write("Limite general alcanzado.\n");

            return;
        }

        Inscripcion r = new();

        DescartarLinea();
        Console.Write("Matricula: ");
        r.matricula = (Console.ReadLine() ?? "");
        Console.Write("Nombre: ");
        r.estudiante = (Console.ReadLine() ?? "");
        mostrarCursos();
        Console.Write("Numero de curso: ");
        r.curso = int.Parse(LeerPalabra());

        r.curso--;

        if ((((r.matricula == "") || (r.estudiante == "")) || (r.curso < 0)) || (r.curso >= CURSOS))
        {
            Console.Write("Datos invalidos.\n");

            return;
        }

        if (cursos[r.curso].inscritos >= cursos[r.curso].cupo)
        {
            Console.Write("Curso lleno.\n");

            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            if ((registro[i].matricula == r.matricula) && (registro[i].curso == r.curso))
            {
                Console.Write("Ya inscrito en este curso.\n");

                return;
            }
        }

        registro[cantidad] = r;
        cantidad++;
        cursos[r.curso].inscritos++;

        guardar();
        Console.Write("Inscripcion completada.\n");
    }

    static void consultar()
    {
        string matricula = "";

        DescartarLinea();
        Console.Write("Matricula a consultar: ");
        matricula = (Console.ReadLine() ?? "");

        bool existe = false;

        for (int i = 0; i < cantidad; i++)
        {
            if (registro[i].matricula == matricula)
            {
                Console.WriteLine($"{registro[i].estudiante} | {cursos[registro[i].curso].nombre}");

                existe = true;
            }
        }

        if (!(existe))
        {
            Console.Write("Sin inscripciones.\n");
        }
    }

    static void retirar()
    {
        string matricula = "";
        int curso = 0;

        DescartarLinea();
        Console.Write("Matricula: ");
        matricula = (Console.ReadLine() ?? "");
        mostrarCursos();
        Console.Write("Numero de curso a retirar: ");
        curso = int.Parse(LeerPalabra());

        curso--;

        for (int i = 0; i < cantidad; i++)
        {
            if ((registro[i].matricula == matricula) && (registro[i].curso == curso))
            {
                cursos[curso].inscritos--;

                for (int j = i; j < cantidad - 1; j++)
                {
                    registro[j] = registro[j + 1];
                }

                cantidad--;

                guardar();
                Console.Write("Curso retirado.\n");

                return;
            }
        }

        Console.Write("Inscripcion no encontrada.\n");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        iniciar();
        cargar();

        int opcion = 0;

        do
        {
            Console.Write("\n=== INSCRIPCIONES ===\n1. Ver cursos\n2. Inscribir\n3. Consultar estudiante\n4. Retirar curso\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                mostrarCursos();
            }
            else if (opcion == 2)
            {
                inscribir();
            }
            else if (opcion == 3)
            {
                consultar();
            }
            else if (opcion == 4)
            {
                retirar();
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
