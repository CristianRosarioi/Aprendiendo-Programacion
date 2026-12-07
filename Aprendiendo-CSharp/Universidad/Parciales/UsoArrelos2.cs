// Sigue los datos desde el mensaje «DATOS DEL ESTUDIANTE 1» hasta «LA NOTA MAYOR ES».
using System;
using System.Linq;

class Programa
{
    class Estudiantes
    {
        public string matricula = "";
        public string primernombre = "";
        public string primerapellido = "";
        public int edad = 0;
        public char sexo = '\0';
        public double notafinal = 0;
    }

    static Estudiantes[] estudiantes = Enumerable.Range(0, 4).Select(_ => new Estudiantes()).ToArray();

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Console.WriteLine("DATOS DEL ESTUDIANTE 1");
        Console.Write("Matricula: ");
        estudiantes[0].matricula = (Console.ReadLine() ?? "");
        Console.Write("Primer nombre: ");
        estudiantes[0].primernombre = (Console.ReadLine() ?? "");
        Console.Write("Primer apellido: ");
        estudiantes[0].primerapellido = (Console.ReadLine() ?? "");
        Console.Write("Edad: ");
        estudiantes[0].edad = int.Parse(LeerPalabra());
        Console.Write("Sexo (F o M): ");
        estudiantes[0].sexo = LeerLetra();
        Console.Write("Nota final: ");
        estudiantes[0].notafinal = double.Parse(LeerPalabra());
        Console.Read();
        Console.WriteLine("\nDATOS DEL ESTUDIANTE 2");
        Console.Write("Matricula: ");
        estudiantes[1].matricula = (Console.ReadLine() ?? "");
        Console.Write("Primer nombre: ");
        estudiantes[1].primernombre = (Console.ReadLine() ?? "");
        Console.Write("Primer apellido: ");
        estudiantes[1].primerapellido = (Console.ReadLine() ?? "");
        Console.Write("Edad: ");
        estudiantes[1].edad = int.Parse(LeerPalabra());
        Console.Write("Sexo (F o M): ");
        estudiantes[1].sexo = LeerLetra();
        Console.Write("Nota final: ");
        estudiantes[1].notafinal = double.Parse(LeerPalabra());
        Console.Read();
        Console.WriteLine("\nDATOS DEL ESTUDIANTE 3");
        Console.Write("Matricula: ");
        estudiantes[2].matricula = (Console.ReadLine() ?? "");
        Console.Write("Primer nombre: ");
        estudiantes[2].primernombre = (Console.ReadLine() ?? "");
        Console.Write("Primer apellido: ");
        estudiantes[2].primerapellido = (Console.ReadLine() ?? "");
        Console.Write("Edad: ");
        estudiantes[2].edad = int.Parse(LeerPalabra());
        Console.Write("Sexo (F o M): ");
        estudiantes[2].sexo = LeerLetra();
        Console.Write("Nota final: ");
        estudiantes[2].notafinal = double.Parse(LeerPalabra());
        Console.Read();
        Console.WriteLine("\nDATOS DEL ESTUDIANTE 4");
        Console.Write("Matricula: ");
        estudiantes[3].matricula = (Console.ReadLine() ?? "");
        Console.Write("Primer nombre: ");
        estudiantes[3].primernombre = (Console.ReadLine() ?? "");
        Console.Write("Primer apellido: ");
        estudiantes[3].primerapellido = (Console.ReadLine() ?? "");
        Console.Write("Edad: ");
        estudiantes[3].edad = int.Parse(LeerPalabra());
        Console.Write("Sexo (F o M): ");
        estudiantes[3].sexo = LeerLetra();
        Console.Write("Nota final: ");
        estudiantes[3].notafinal = double.Parse(LeerPalabra());
        Console.WriteLine("\nLista de los estudiantes:");
        Console.WriteLine("Matricula | Nombre | Apellido | Edad | Sexo | Nota");
        Console.WriteLine("------------------------------------------------");

        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine($"{estudiantes[i].matricula} | {estudiantes[i].primernombre} | {estudiantes[i].primerapellido} | {estudiantes[i].edad} | {estudiantes[i].sexo} | {estudiantes[i].notafinal:g6}");
        }

        double notamayor = estudiantes[0].notafinal;

        for (int i = 1; i < 4; i++)
        {
            if (estudiantes[i].notafinal > notamayor)
            {
                notamayor = estudiantes[i].notafinal;
            }
        }

        Console.WriteLine($"\nLA NOTA MAYOR ES: {notamayor:g6}");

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
}
