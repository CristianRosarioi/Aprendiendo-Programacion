// SIMULACRO 11 - TORNEO DE JUGADORES CON VECTOR Registrar jugadores, sumar puntos, ordenar resultados y guardar torneo. Practica: vector, struct, funciones, ciclos, bubble sort, fstream.
using System;
using System.Collections.Generic;
using System.IO;

class Programa
{
    class Jugador
    {
        public string nombre = "";
        public int puntos = 0;
        public Jugador Copiar() => (Jugador)MemberwiseClone();
    }

    static List<Jugador> jugadores = new();

    static int buscar(string nombre)
    {
        for (int i = 0; i < (int)(jugadores.Count); i++)
        {
            if (jugadores[i].nombre == nombre)
            {
                return i;
            }
        }

        return -1;
    }

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("torneo.txt");

        if (archivo == null)
        {
            return;
        }

        Jugador j = new();

        while (true)
        {
            string? lineaLeida1 = archivo?.ReadLine();

            if (lineaLeida1 != null)
            {
                j.nombre = lineaLeida1;
            }

            if (lineaLeida1 == null)
            {
                break;
            }

            if (j.nombre == "")
            {
                continue;
            }

            bool datoValido2 = true;

            try
            {
                j.puntos = int.Parse(PalabraArchivo(archivo));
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
            jugadores.Add(j.Copiar());
        }

        archivo?.Dispose();
    }

    static void guardar()
    {
        StreamWriter? archivo = Abrir_w("torneo.txt");

        if (archivo == null)
        {
            Console.Write("Error al guardar.\n");

            return;
        }

        for (int i = 0; i < (int)(jugadores.Count); i++)
        {
            archivo!.Write($"{jugadores[i].nombre}\n{jugadores[i].puntos}\n");
        }

        archivo?.Dispose();
    }

    static void registrar()
    {
        Jugador j = new();

        DescartarLinea();
        Console.Write("Nombre del jugador: ");
        j.nombre = (Console.ReadLine() ?? "");

        if ((j.nombre == "") || (buscar(j.nombre) != -1))
        {
            Console.Write("Nombre vacio o repetido.\n");

            return;
        }

        j.puntos = 0;

        jugadores.Add(j.Copiar());
        guardar();
        Console.Write("Jugador registrado.\n");
    }

    static void sumarPuntos()
    {
        string nombre = "";

        DescartarLinea();
        Console.Write("Nombre: ");
        nombre = (Console.ReadLine() ?? "");

        int i = buscar(nombre);

        if (i == -1)
        {
            Console.Write("No existe.\n");

            return;
        }

        int puntos = 0;

        Console.Write("Puntos ganados (positivos): ");
        puntos = int.Parse(LeerPalabra());

        if (puntos <= 0)
        {
            Console.Write("Puntos invalidos.\n");

            return;
        }

        jugadores[i].puntos += puntos;

        guardar();
        Console.Write("Puntuacion actualizada.\n");
    }

    static void clasificacion()
    {
        // Copia del vector para no modificar el orden de registro original.
        List<Jugador> ordenados = jugadores;

        for (int i = 0; i < (int)(ordenados.Count); i++)
        {
            int j = 0;

            while (j + 1 < (int)(ordenados.Count) - i)
            {
                if (ordenados[j].puntos < ordenados[j + 1].puntos)
                {
                    Jugador temp = ordenados[j];

                    ordenados[j] = ordenados[j + 1];
                    ordenados[j + 1] = temp;
                }

                j++;
            }
        }

        if (ordenados.Count == 0)
        {
            Console.Write("Sin jugadores.\n");
        }

        for (int i = 0; i < (int)(ordenados.Count); i++)
        {
            Console.Write($"{i + 1}. {ordenados[i].nombre} - {ordenados[i].puntos} puntos\n");
        }
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        cargar();

        int opcion = 0;

        do
        {
            Console.Write("\n=== TORNEO ===\n1. Registrar jugador\n2. Sumar puntos\n3. Clasificacion\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                registrar();
            }
            else if (opcion == 2)
            {
                sumarPuntos();
            }
            else if (opcion == 3)
            {
                clasificacion();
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
