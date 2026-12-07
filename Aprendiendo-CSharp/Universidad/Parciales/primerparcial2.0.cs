// Sigue los datos desde el mensaje «DATOS DEL ESTUDIANTE 1» hasta «LA NOTA MAYOR ES».
using System;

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

    static Estudiantes estudiante1 = new();
    static Estudiantes estudiante2 = new();
    static Estudiantes estudiante3 = new();
    static Estudiantes estudiante4 = new();
    static double notamayor = 0;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Console.WriteLine("DATOS DEL ESTUDIANTE 1");
        Console.Write("Matricula: ");
        estudiante1.matricula = (Console.ReadLine() ?? "");
        Console.Write("Primer nombre: ");
        estudiante1.primernombre = (Console.ReadLine() ?? "");
        Console.Write("Primer apellido: ");
        estudiante1.primerapellido = (Console.ReadLine() ?? "");
        Console.Write("Edad: ");
        estudiante1.edad = int.Parse(LeerPalabra());
        Console.Write("Sexo (F o M): ");
        estudiante1.sexo = LeerLetra();
        Console.Write("Nota final: ");
        estudiante1.notafinal = double.Parse(LeerPalabra());
        Console.Read();
        Console.WriteLine("\nDATOS DEL ESTUDIANTE 2");
        Console.Write("Matricula: ");
        estudiante2.matricula = (Console.ReadLine() ?? "");
        Console.Write("Primer nombre: ");
        estudiante2.primernombre = (Console.ReadLine() ?? "");
        Console.Write("Primer apellido: ");
        estudiante2.primerapellido = (Console.ReadLine() ?? "");
        Console.Write("Edad: ");
        estudiante2.edad = int.Parse(LeerPalabra());
        Console.Write("Sexo (F o M): ");
        estudiante2.sexo = LeerLetra();
        Console.Write("Nota final: ");
        estudiante2.notafinal = double.Parse(LeerPalabra());
        Console.Read();
        Console.WriteLine("\nDATOS DEL ESTUDIANTE 3");
        Console.Write("Matricula: ");
        estudiante3.matricula = (Console.ReadLine() ?? "");
        Console.Write("Primer nombre: ");
        estudiante3.primernombre = (Console.ReadLine() ?? "");
        Console.Write("Primer apellido: ");
        estudiante3.primerapellido = (Console.ReadLine() ?? "");
        Console.Write("Edad: ");
        estudiante3.edad = int.Parse(LeerPalabra());
        Console.Write("Sexo (F o M): ");
        estudiante3.sexo = LeerLetra();
        Console.Write("Nota final: ");
        estudiante3.notafinal = double.Parse(LeerPalabra());
        Console.Read();
        Console.WriteLine("\nDATOS DEL ESTUDIANTE 4");
        Console.Write("Matricula: ");
        estudiante4.matricula = (Console.ReadLine() ?? "");
        Console.Write("Primer nombre: ");
        estudiante4.primernombre = (Console.ReadLine() ?? "");
        Console.Write("Primer apellido: ");
        estudiante4.primerapellido = (Console.ReadLine() ?? "");
        Console.Write("Edad: ");
        estudiante4.edad = int.Parse(LeerPalabra());
        Console.Write("Sexo (F o M): ");
        estudiante4.sexo = LeerLetra();
        Console.Write("Nota final: ");
        estudiante4.notafinal = double.Parse(LeerPalabra());
        Console.WriteLine("\nLista de los estudiantes:");
        Console.WriteLine("Matricula | Nombre | Apellido | Edad | Sexo | Nota");
        Console.WriteLine("------------------------------------------------");
        Console.WriteLine($"{estudiante1.matricula} | {estudiante1.primernombre} | {estudiante1.primerapellido} | {estudiante1.edad} | {estudiante1.sexo} | {estudiante1.notafinal:g6}");
        Console.WriteLine($"{estudiante2.matricula} | {estudiante2.primernombre} | {estudiante2.primerapellido} | {estudiante2.edad} | {estudiante2.sexo} | {estudiante2.notafinal:g6}");
        Console.WriteLine($"{estudiante3.matricula} | {estudiante3.primernombre} | {estudiante3.primerapellido} | {estudiante3.edad} | {estudiante3.sexo} | {estudiante3.notafinal:g6}");
        Console.WriteLine($"{estudiante4.matricula} | {estudiante4.primernombre} | {estudiante4.primerapellido} | {estudiante4.edad} | {estudiante4.sexo} | {estudiante4.notafinal:g6}");

        if (((estudiante1.notafinal >= estudiante2.notafinal) && (estudiante1.notafinal >= estudiante3.notafinal)) && (estudiante1.notafinal >= estudiante4.notafinal))
        {
            notamayor = estudiante1.notafinal;
        }
        else if (((estudiante2.notafinal >= estudiante1.notafinal) && (estudiante2.notafinal >= estudiante3.notafinal)) && (estudiante2.notafinal >= estudiante4.notafinal))
        {
            notamayor = estudiante2.notafinal;
        }
        else if (((estudiante3.notafinal >= estudiante1.notafinal) && (estudiante3.notafinal >= estudiante2.notafinal)) && (estudiante3.notafinal >= estudiante4.notafinal))
        {
            notamayor = estudiante3.notafinal;
        }
        else
        {
            notamayor = estudiante4.notafinal;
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
