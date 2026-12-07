// Sigue mostrarEstudiante en el programa y observa la salida «Nombre».
using System;

class Programa
{
    class Estudiante
    {
        public string nombre = "";
        public int edad = 0;
        public double nota = 0;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Estudiante estudiante1 = new();

        Console.Write("Nombre: ");
        estudiante1.nombre = (Console.ReadLine() ?? "");
        Console.Write("Edad: ");
        estudiante1.edad = int.Parse(LeerPalabra());
        Console.Write("Nota: ");
        estudiante1.nota = double.Parse(LeerPalabra());
        mostrarEstudiante(estudiante1);

        return 0;
    }

    static void mostrarEstudiante(Estudiante alumno)
    {
        Console.WriteLine("\nDATOS DEL ESTUDIANTE");
        Console.WriteLine($"Nombre: {alumno.nombre}");
        Console.WriteLine($"Edad: {alumno.edad}");
        Console.WriteLine($"Nota: {alumno.nota:g6}");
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
