// Crea un archivo de registros si el nombre está disponible; un archivo anterior se conserva.
using System;
using System.IO;

class Programa
{
    static string matricula = "";
    static string nombre = "";
    static string apellido = "";
    static string indice = "";

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string NombreDeArchivo = "";

        // Para capturar el nombre del archivo
        Console.WriteLine("\n CREACION DE ARCHIVO DE TEXTO");
        Console.Write("\n  Entre el nombre del archivo:  ");
        NombreDeArchivo = LeerPalabra();

        StreamWriter? Escritura = Abrir_a(NombreDeArchivo);

        if (Escritura == null)
        {
            Console.Write("\n ERROR! NO SE PUDO ABRIR EL ARCHIVO, SE ABORTA EL PROCESO\n\nPulse ENTER para continuar ");
            Environment.Exit(0);
        }
        else
        {
            Console.WriteLine("\nEL ARCHIVO SE ABRIO EXITOSAMENTE\nSE PROCEDE A CAPTURAR LA INFORMACION PARA SU ESCRITURA");
        }

        char resp = '\0';

        do
        {
            Console.Read();
            Console.Write("\nMATRICULA: ");
            matricula = (Console.ReadLine() ?? "");
            Console.Write("\nNOMBRE: ");
            nombre = (Console.ReadLine() ?? "");
            Console.Write("\nAPELLIDO: ");
            apellido = (Console.ReadLine() ?? "");
            Console.Write("\nINDICE [1.0-10.0]):  ");
            indice = (Console.ReadLine() ?? "");

            // si se requiere hacer operaciones
            // aritmeticas con indice
            // convertir con strtd en <stdlib>
            Escritura!.Write($"{matricula} {nombre} {apellido} {indice}\n");
            Console.Write("\n\n ¿ OTRO REGISTRO A PROCESAR ? S/N:  ");
            resp = LeerLetra();
        }
        while ((resp == 'S') || (resp == 's'));

        // 1 || -> 1; 0 || 0 -> 0
        Escritura?.Dispose();
        Console.WriteLine($"\n\nREGISTROS ESCRITOS EXITOSAMENTE, VERIFIQUE CON\ntype {NombreDeArchivo}\n");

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

    static char LeerLetra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        return (char)Console.Read();
    }
    static StreamWriter? Abrir_a(string nombre)
    {
        try
        {
            return new StreamWriter(new FileStream(nombre, FileMode.CreateNew, FileAccess.Write));
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
