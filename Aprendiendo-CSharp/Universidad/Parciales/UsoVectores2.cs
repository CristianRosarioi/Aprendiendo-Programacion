// Sigue los datos desde el mensaje «DATOS DEL ESTUDIANTE» hasta «LA NOTA MAYOR ES».
using System;
using System.Collections.Generic;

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
        public Estudiantes Copiar() => (Estudiantes)MemberwiseClone();
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<Estudiantes> estudiantes = new();
        Estudiantes estudiante = new();
        const int CANTIDAD = 4;
        int numero = 0;
        int i = 0;

        numero = 0;

        while (numero < CANTIDAD)
        {
            Console.WriteLine($"\nDATOS DEL ESTUDIANTE {numero + 1}");
            Console.Write("Matricula: ");
            estudiante.matricula = (Console.ReadLine() ?? "");
            Console.Write("Primer nombre: ");
            estudiante.primernombre = (Console.ReadLine() ?? "");
            Console.Write("Primer apellido: ");
            estudiante.primerapellido = (Console.ReadLine() ?? "");
            Console.Write("Edad: ");
            estudiante.edad = int.Parse(LeerPalabra());
            Console.Write("Sexo (F o M): ");
            estudiante.sexo = LeerLetra();
            Console.Write("Nota final: ");
            estudiante.notafinal = double.Parse(LeerPalabra());
            Console.Read();
            estudiantes.Add(estudiante.Copiar());

            numero++;
        }

        Console.WriteLine("\nLista de los estudiantes:");
        Console.WriteLine("Matricula | Nombre | Apellido | Edad | Sexo | Nota");
        Console.WriteLine("------------------------------------------------");

        i = 0;

        while (i < estudiantes.Count)
        {
            Console.WriteLine($"{estudiantes[i].matricula} | {estudiantes[i].primernombre} | {estudiantes[i].primerapellido} | {estudiantes[i].edad} | {estudiantes[i].sexo} | {estudiantes[i].notafinal:g6}");

            i++;
        }

        double notamayor = estudiantes[0].notafinal;

        i = 1;

        while (i < estudiantes.Count)
        {
            if (estudiantes[i].notafinal > notamayor)
            {
                notamayor = estudiantes[i].notafinal;
            }

            i++;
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
