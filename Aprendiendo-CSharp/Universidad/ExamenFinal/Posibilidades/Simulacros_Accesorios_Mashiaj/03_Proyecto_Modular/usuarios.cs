// Lee las credenciales ficticias y conserva el usuario y perfil de la sesión.
using System;
using System.IO;
using System.Linq;

partial class Programa
{
    static bool validarUsuario()
    {
        string Usuario = "";
        string Clave = "";
        string usuarioGuardado = "";
        string claveGuardada = "";
        string perfilGuardado = "";

        Console.Write("\nIntroduzca su Usuario: ");
        Usuario = (Console.ReadLine() ?? "");
        Console.Write("Introduzca su Clave: ");
        Clave = (Console.ReadLine() ?? "");

        // Abrir el archivo para lectura
        StreamReader? archivo = Abrir_r("usuarios.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al abrir el archivo usuarios.txt");

            return false;
        }

        // Leer los registros separados por una linea vacia
        while (true)
        {
            string? lineaLeida5 = archivo?.ReadLine();

            if (lineaLeida5 != null)
            {
                usuarioGuardado = lineaLeida5;
            }

            if (lineaLeida5 == null)
            {
                break;
            }

            // Ignorar las lineas vacias entre registros
            if (usuarioGuardado != "")
            {
                string? lineaLeida6 = archivo?.ReadLine();

                if (lineaLeida6 != null)
                {
                    claveGuardada = lineaLeida6;
                }

                if (lineaLeida6 == null)
                {
                    break;
                }

                // Tercera linea: perfil. Los usuarios antiguos no la tienen.
                string? lineaLeida7 = archivo?.ReadLine();

                if (lineaLeida7 != null)
                {
                    perfilGuardado = lineaLeida7;
                }

                if (lineaLeida7 == null)
                {
                    perfilGuardado = "";
                }

                if (perfilGuardado == "")
                {
                    perfilGuardado = "Vendedor";
                }

                // Comprobar que el usuario y su clave coincidan
                if ((Usuario == usuarioGuardado) && (Clave == claveGuardada))
                {
                    usuarioActivo = usuarioGuardado;
                    perfilActivo = perfilGuardado;

                    archivo?.Dispose();
                    Console.WriteLine("\nAcceso exitoso.");

                    return true;
                }
            }
        }

        archivo?.Dispose();
        Console.WriteLine("\nUsuario o clave incorrectos. Acceso denegado.");

        return false;
    }
}
