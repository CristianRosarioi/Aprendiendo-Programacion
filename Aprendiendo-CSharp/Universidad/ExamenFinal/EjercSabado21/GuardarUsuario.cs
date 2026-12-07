// Sigue guardarUsuario en el programa y observa la salida «Introduzca su Usuario».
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
        guardarUsuario(Usuario, Clave);

        return 0;
    }

    static void guardarUsuario(string Usuario, string Clave)
    {
        StreamWriter? archivo = Abrir_a("USUARIO.txt");

        archivo!.Write($"{Usuario}\n");
        archivo!.Write($"{Clave}\n\n");
        archivo?.Dispose();
    }

    static StreamWriter? Abrir_a(string nombre)
    {
        try
        {
            return new StreamWriter(nombre, true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
