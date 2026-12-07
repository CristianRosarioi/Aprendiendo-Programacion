// Sigue los datos desde el mensaje «Matricula» hasta «Desea continuar (S/N)?».
using System;
using System.IO;

class Programa
{
    class Estudiante
    {
        public string matricula = "";
        public string nombre = "";
        public int carrera = 0;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        char continuar = '\0';
        Estudiante e = new();
        StreamWriter? dataFile = null;

        dataFile = Abrir_a("estud1.txt");

        do
        {
            Console.Write("Matricula: ");
            e.matricula = (Console.ReadLine() ?? "");
            Console.Write("Nombre   : ");
            e.nombre = (Console.ReadLine() ?? "");
            Console.Write("Carrera  : ");
            e.carrera = int.Parse(LeerPalabra());
            Console.Read();
            dataFile!.Write($"{e.matricula,-15}{e.nombre,-35}{e.carrera,-10}\n");
            Console.Write("Desea continuar (S/N)? ");
            continuar = LeerLetra();
            Console.Read();
        }
        while ((continuar == 'S') || (continuar == 's'));

        dataFile?.Dispose();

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
            return new StreamWriter(nombre, true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
