// Sigue consultarUsuario en el programa y observa la salida «Introduzca su Usuario».
using System;
using System.IO;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string Usuario = "";
        string Clave = "";

        Console.Write("\nIntroduzca su Usuario: ");
        Usuario = (Console.ReadLine() ?? "");
        Console.Write("Introduzca su Clave: ");
        Clave = (Console.ReadLine() ?? "");

        // Consultar los datos en el archivo
        consultarUsuario(Usuario, Clave);

        return 0;
    }

    static void consultarUsuario(string Usuario, string Clave)
    {
        // Abrir el archivo para lectura
        StreamReader? archivo = Abrir_r("USUARIO.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al abrir el archivo USUARIO.txt");

            return;
        }

        string usuarioGuardado = "";
        string claveGuardada = "";
        bool encontrado = false;

        // Leer todos los usuarios del archivo
        while (true)
        {
            string? lineaLeida1 = archivo?.ReadLine();

            if (lineaLeida1 != null)
            {
                usuarioGuardado = lineaLeida1;
            }

            if (lineaLeida1 == null)
            {
                break;
            }

            // Ignorar las lineas vacias
            if (usuarioGuardado != "")
            {
                // Leer la clave del usuario
                string? lineaLeida2 = archivo?.ReadLine();

                if (lineaLeida2 != null)
                {
                    claveGuardada = lineaLeida2;
                }

                if (lineaLeida2 == null)
                {
                    break;
                }

                // Comparar usuario y clave
                if ((Usuario == usuarioGuardado) && (Clave == claveGuardada))
                {
                    encontrado = true;

                    break;
                }
            }
        }

        // Mostrar el resultado
        if (encontrado)
        {
            Console.WriteLine("\nSu acceso ha sido exitoso.");
        }
        else
        {
            Console.WriteLine("\nUsuario o clave incorrectos. Acceso denegado.");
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
