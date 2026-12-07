// SIMULACRO 01 - SISTEMA DE ESTUDIANTES Y CALIFICACIONES Programa independiente: registrar, consultar, listar y calcular promedios. Practica: struct, arreglos, funciones, switch, ciclos y fstream.
using System;
using System.IO;
using System.Linq;

class Programa
{
    class Estudiante
    {
        public string matricula = "";
        public string nombre = "";
        public double nota1 = 0;
        public double nota2 = 0;
        public double nota3 = 0;
    }

    const int MAX = 50;
    static Estudiante[] estudiantes = Enumerable.Range(0, MAX).Select(_ => new Estudiante()).ToArray();
    static int cantidad = 0;

    static double promedio(Estudiante e)
    {
        return (e.nota1 + e.nota2 + e.nota3) / 3.0;
    }

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("estudiantes.txt");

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
                    estudiantes[cantidad].matricula = lineaLeida1;
                }

                condicion2 = lineaLeida1 != null;
            }

            if (!(condicion2))
            {
                break;
            }

            if (estudiantes[cantidad].matricula == "")
            {
                continue;
            }

            string? lineaLeida3 = archivo?.ReadLine();

            if (lineaLeida3 != null)
            {
                estudiantes[cantidad].nombre = lineaLeida3;
            }

            if (lineaLeida3 == null)
            {
                break;
            }

            bool datoValido4 = true;

            try
            {
                estudiantes[cantidad].nota1 = double.Parse(PalabraArchivo(archivo));
                estudiantes[cantidad].nota2 = double.Parse(PalabraArchivo(archivo));
                estudiantes[cantidad].nota3 = double.Parse(PalabraArchivo(archivo));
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
        StreamWriter? archivo = Abrir_w("estudiantes.txt");

        if (archivo == null)
        {
            Console.Write("Error al guardar.\n");

            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            archivo!.Write($"{estudiantes[i].matricula}\n{estudiantes[i].nombre}\n");
            archivo!.Write($"{estudiantes[i].nota1:g6} {estudiantes[i].nota2:g6} {estudiantes[i].nota3:g6}\n");
        }

        archivo?.Dispose();
    }

    static void registrar()
    {
        if (cantidad == MAX)
        {
            Console.Write("No hay espacio para mas estudiantes.\n");

            return;
        }

        Estudiante e = new();

        DescartarLinea();
        Console.Write("Matricula: ");
        e.matricula = (Console.ReadLine() ?? "");

        for (int i = 0; i < cantidad; i++)
        {
            if (estudiantes[i].matricula == e.matricula)
            {
                Console.Write("Matricula ya registrada.\n");

                return;
            }
        }

        Console.Write("Nombre completo: ");
        e.nombre = (Console.ReadLine() ?? "");
        Console.Write("Nota 1 (0-100): ");
        e.nota1 = double.Parse(LeerPalabra());
        Console.Write("Nota 2 (0-100): ");
        e.nota2 = double.Parse(LeerPalabra());
        Console.Write("Nota 3 (0-100): ");
        e.nota3 = double.Parse(LeerPalabra());

        if ((((((e.nota1 < 0) || (e.nota1 > 100)) || (e.nota2 < 0)) || (e.nota2 > 100)) || (e.nota3 < 0)) || (e.nota3 > 100))
        {
            Console.Write("Notas fuera de rango.\n");

            return;
        }

        estudiantes[cantidad] = e;
        cantidad++;

        guardar();
        Console.Write("Estudiante registrado.\n");
    }

    static void mostrarUno(Estudiante e)
    {
        Console.Write($"{e.matricula} | {e.nombre} | Promedio: {promedio(e):F2}");

        if (promedio(e) >= 70)
        {
            Console.Write(" | Aprobado\n");
        }
        else
        {
            Console.Write(" | Reprobado\n");
        }
    }

    static void listar()
    {
        if (cantidad == 0)
        {
            Console.Write("No hay estudiantes.\n");

            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            mostrarUno(estudiantes[i]);
        }
    }

    static void buscar()
    {
        string matricula = "";

        DescartarLinea();
        Console.Write("Matricula a consultar: ");
        matricula = (Console.ReadLine() ?? "");

        for (int i = 0; i < cantidad; i++)
        {
            if (estudiantes[i].matricula == matricula)
            {
                mostrarUno(estudiantes[i]);

                return;
            }
        }

        Console.Write("Estudiante no encontrado.\n");
    }

    static void promedioGrupo()
    {
        if (cantidad == 0)
        {
            Console.Write("No hay estudiantes.\n");

            return;
        }

        double suma = 0;

        for (int i = 0; i < cantidad; i++)
        {
            suma += promedio(estudiantes[i]);
        }

        Console.WriteLine($"Promedio del grupo: {suma / cantidad:F2}");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        cargar();

        int opcion = 0;

        do
        {
            Console.Write("\n=== CONTROL DE ESTUDIANTES ===\n1. Registrar\n2. Listar\n3. Buscar matricula\n4. Promedio del grupo\n0. Salir\nOpcion: ");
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
                promedioGrupo();
            }
            else if (opcion == 0)
            {
                Console.Write("Fin del programa.\n");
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
