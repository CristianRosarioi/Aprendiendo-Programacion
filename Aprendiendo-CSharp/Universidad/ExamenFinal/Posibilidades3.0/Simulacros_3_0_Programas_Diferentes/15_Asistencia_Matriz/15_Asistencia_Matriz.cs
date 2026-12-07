// SIMULACRO 15 - CONTROL SEMANAL DE ASISTENCIA Cinco alumnos, cinco dias, asistencia en matriz [5][5]. Practica: matrices, for anidados, funciones, switch y archivos.
using System;
using System.IO;
using System.Linq;

class Programa
{
    const int ALUMNOS = 5;
    const int DIAS = 5;
    static string[] alumnos = { "Ana", "Luis", "Rosa", "Pedro", "Maria" };
    static int[][] asistencia = Enumerable.Range(0, ALUMNOS).Select(_ => new int[DIAS]).ToArray();

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("asistencia.txt");

        if (archivo == null)
        {
            return;
        }

        for (int i = 0; i < ALUMNOS; i++)
        {
            for (int j = 0; j < DIAS; j++)
            {
                bool datoValido1 = true;

                try
                {
                    asistencia[i][j] = int.Parse(PalabraArchivo(archivo));
                }
                catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
                {
                    datoValido1 = false;
                }

                if (!(datoValido1))
                {
                    asistencia[i][j] = 0;
                }
            }
        }

        archivo?.Dispose();
    }

    static void guardar()
    {
        StreamWriter? archivo = Abrir_w("asistencia.txt");

        if (archivo == null)
        {
            Console.Write("Error al guardar.\n");

            return;
        }

        for (int i = 0; i < ALUMNOS; i++)
        {
            for (int j = 0; j < DIAS; j++)
            {
                archivo!.Write($"{asistencia[i][j]} ");
            }

            archivo!.Write("\n");
        }

        archivo?.Dispose();
    }

    static void mostrar()
    {
        Console.Write($"{"Alumno",-13}L M X J V | Total\n");

        for (int i = 0; i < ALUMNOS; i++)
        {
            int total = 0;

            Console.Write($"{alumnos[i],-13}");

            for (int j = 0; j < DIAS; j++)
            {
                Console.Write($"{asistencia[i][j]} ");

                total += asistencia[i][j];
            }

            Console.Write($"| {total}/5\n");
        }
    }

    static void registrarDia()
    {
        int dia = 0;

        Console.Write("Dia (1=Lunes ... 5=Viernes): ");
        dia = int.Parse(LeerPalabra());

        if ((dia < 1) || (dia > DIAS))
        {
            Console.Write("Dia invalido.\n");

            return;
        }

        dia--;

        for (int i = 0; i < ALUMNOS; i++)
        {
            int valor = 0;

            Console.Write($"{alumnos[i]} asistio? (1=Si, 0=No): ");
            valor = int.Parse(LeerPalabra());

            while ((valor != 0) && (valor != 1))
            {
                Console.Write("Introduzca 1 o 0: ");
                valor = int.Parse(LeerPalabra());
            }

            asistencia[i][dia] = valor;
        }

        guardar();
        Console.Write("Asistencia del dia guardada.\n");
    }

    static void reporteDia()
    {
        int dia = 0;
        int presentes = 0;

        Console.Write("Dia (1-5): ");
        dia = int.Parse(LeerPalabra());

        if ((dia < 1) || (dia > DIAS))
        {
            Console.Write("Dia invalido.\n");

            return;
        }

        for (int i = 0; i < ALUMNOS; i++)
        {
            presentes += asistencia[i][dia - 1];
        }

        Console.WriteLine($"Presentes: {presentes} | Ausentes: {ALUMNOS - presentes}");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        cargar();

        int opcion = 0;

        do
        {
            Console.Write("\n=== ASISTENCIA ===\n1. Registrar dia\n2. Ver tabla semanal\n3. Resumen de dia\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                registrarDia();
            }
            else if (opcion == 2)
            {
                mostrar();
            }
            else if (opcion == 3)
            {
                reporteDia();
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
