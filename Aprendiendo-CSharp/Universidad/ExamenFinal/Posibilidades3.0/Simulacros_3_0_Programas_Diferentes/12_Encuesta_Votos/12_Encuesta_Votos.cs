// SIMULACRO 12 - ENCUESTA DE PREFERENCIAS Registrar respuestas, mostrar porcentajes y la opcion mas elegida. Practica: arreglo contador, funciones, switch, ciclos y archivos. Encuesta ficticia sobre metodos de transporte, no un sistema electoral.
using System;
using System.IO;

class Programa
{
    const int OPCIONES = 4;
    static int[] votos = { 0, 0, 0, 0 };
    static string[] nombres = { "Autobus", "Motor", "Carro", "Bicicleta" };

    static void cargar()
    {
        StreamReader? archivo = Abrir_r("encuesta.txt");

        if (archivo == null)
        {
            return;
        }

        for (int i = 0; i < OPCIONES; i++)
        {
            bool datoValido1 = true;

            try
            {
                votos[i] = int.Parse(PalabraArchivo(archivo));
            }
            catch (Exception error) when (error is FormatException or OverflowException or System.IO.EndOfStreamException)
            {
                datoValido1 = false;
            }

            if (!(datoValido1))
            {
                votos[i] = 0;
            }
        }

        archivo?.Dispose();
    }

    static void guardar()
    {
        StreamWriter? archivo = Abrir_w("encuesta.txt");

        if (archivo == null)
        {
            Console.Write("Error al guardar.\n");

            return;
        }

        for (int i = 0; i < OPCIONES; i++)
        {
            archivo!.Write($"{votos[i]}\n");
        }

        archivo?.Dispose();
    }

    static void registrar()
    {
        int opcion = 0;

        Console.Write("\n¿Que transporte utilizas mas?\n");

        for (int i = 0; i < OPCIONES; i++)
        {
            Console.WriteLine($"{i + 1}. {nombres[i]}");
        }

        Console.Write("Respuesta (1-4): ");
        opcion = int.Parse(LeerPalabra());

        if ((opcion < 1) || (opcion > OPCIONES))
        {
            Console.Write("Respuesta invalida.\n");

            return;
        }

        votos[opcion - 1]++;

        guardar();
        Console.Write("Respuesta registrada.\n");
    }

    static void reporte()
    {
        int total = 0;
        int mayor = 0;
        int ganador = 0;

        for (int i = 0; i < OPCIONES; i++)
        {
            total += votos[i];
        }

        if (total == 0)
        {
            Console.Write("Todavia no hay respuestas.\n");

            return;
        }

        for (int i = 0; i < OPCIONES; i++)
        {
            double porcentaje = votos[i] * 100.0 / total;

            Console.Write($"{nombres[i]}: {votos[i]} respuestas ({porcentaje:F2}%)\n");

            if (votos[i] > mayor)
            {
                mayor = votos[i];
                ganador = i;
            }
        }

        Console.WriteLine($"Total: {total} | Mas elegido: {nombres[ganador]}");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        cargar();

        int opcion = 0;

        do
        {
            Console.Write("\n=== ENCUESTA ===\n1. Registrar respuesta\n2. Ver resultados\n0. Salir\nOpcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                registrar();
            }
            else if (opcion == 2)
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
