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
        string Perfil = "";
        int opcion = 0;

        Console.Write("\nIntroduzca su Usuario: ");
        Usuario = (Console.ReadLine() ?? "");
        Console.Write("Introduzca su Clave: ");
        Clave = (Console.ReadLine() ?? "");
        Console.WriteLine("\nSeleccione el perfil del usuario:");
        Console.WriteLine("1. Dueno");
        Console.WriteLine("2. Vendedor");
        Console.Write("Opcion: ");
        opcion = int.Parse(LeerPalabra());

        while ((opcion < 1) || (opcion > 2))
        {
            Console.Write("Opcion invalida. Introduzca 1 o 2: ");
            opcion = int.Parse(LeerPalabra());
        }

        if (opcion == 1)
        {
            Perfil = "Dueno";
        }
        else
        {
            Perfil = "Vendedor";
        }

        guardarUsuario(Usuario, Clave, Perfil);

        return 0;
    }

    static void guardarUsuario(string Usuario, string Clave, string Perfil)
    {
        StreamWriter? archivo = Abrir_a("usuarios.txt");

        if (archivo == null)
        {
            Console.WriteLine("Error al abrir el archivo usuarios.txt");

            return;
        }

        archivo!.Write($"{Usuario}\n");
        archivo!.Write($"{Clave}\n");
        archivo!.Write($"{Perfil}\n\n");
        archivo?.Dispose();
        Console.WriteLine("\nUsuario y perfil guardados en usuarios.txt");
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
