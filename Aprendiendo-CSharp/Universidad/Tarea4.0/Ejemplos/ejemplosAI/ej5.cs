// Sigue los datos desde el mensaje «Estudiante» hasta «Estudiante con la nota mayor».
using System;
using System.Collections.Generic;

class Programa
{
    class Estudiante
    {
        public string matricula = "";
        public string nombre = "";
        public double nota = 0;
        public Estudiante Copiar() => (Estudiante)MemberwiseClone();
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<Estudiante> estudiantes = new();
        Estudiante estudiante = new();
        const int CANTIDAD = 3;
        int i = 0;
        int posicionMayor = 0;

        i = 0;

        while (i < CANTIDAD)
        {
            Console.WriteLine($"\nEstudiante {i + 1}");
            Console.Write("Matricula: ");
            estudiante.matricula = (Console.ReadLine() ?? "");
            Console.Write("Nombre: ");
            estudiante.nombre = (Console.ReadLine() ?? "");
            Console.Write("Nota: ");
            estudiante.nota = double.Parse(LeerPalabra());
            Console.Read();
            estudiantes.Add(estudiante.Copiar());

            i++;
        }

        Console.WriteLine("\nMatricula | Nombre | Nota");

        i = 0;

        while (i < estudiantes.Count)
        {
            Console.WriteLine($"{estudiantes[i].matricula} | {estudiantes[i].nombre} | {estudiantes[i].nota:g6}");

            if (estudiantes[i].nota > estudiantes[posicionMayor].nota)
            {
                posicionMayor = i;
            }

            i++;
        }

        Console.WriteLine("\nEstudiante con la nota mayor:");
        Console.WriteLine($"{estudiantes[posicionMayor].nombre}");
        Console.WriteLine($"Nota: {estudiantes[posicionMayor].nota:g6}");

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

}
