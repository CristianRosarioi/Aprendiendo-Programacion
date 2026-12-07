// Sigue mostrarArchivo en el programa y observa la salida «Introduzca el nombre del archivo».
using System;
using System.IO;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string nombreArchivo = "";

        // Solicitar el nombre del archivo
        Console.Write("Introduzca el nombre del archivo: ");
        nombreArchivo = (Console.ReadLine() ?? "");

        // Llamar a la funcion que muestra el archivo
        mostrarArchivo(nombreArchivo);

        return 0;
    }

    static void mostrarArchivo(string nombreArchivo)
    {
        // Abrir el archivo en modo lectura
        StreamReader? archivo = Abrir_r(nombreArchivo);

        // Verificar que el archivo se haya abierto
        if (archivo == null)
        {
            Console.WriteLine("No se pudo abrir el archivo.");

            return;
        }

        string linea = "";
        int numeroLinea = 1;
        int lineasPantalla = 0;

        // Leer todas las lineas del archivo
        while (true)
        {
            string? lineaLeida1 = archivo?.ReadLine();

            if (lineaLeida1 != null)
            {
                linea = lineaLeida1;
            }

            if (lineaLeida1 == null)
            {
                break;
            }

            // Hacer una pausa cada 24 lineas
            if (lineasPantalla == 24)
            {
                Console.Write("\nPresione Enter para continuar...");
                Console.Read();

                lineasPantalla = 0;
            }

            // Mostrar el numero y contenido de la linea
            Console.WriteLine($"{numeroLinea}: {linea}");

            // Aumentar los contadores
            numeroLinea++;
            lineasPantalla++;
        }

        // Cerrar el archivo
        archivo?.Dispose();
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
}
