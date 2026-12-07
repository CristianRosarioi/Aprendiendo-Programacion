// Sigue los datos desde el mensaje «Nombre» hasta «Estado: Reprobado».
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

        Estudiante[] alumno = new Estudiante[] { new Estudiante() };

        // Puntero a la estructura
        Estudiante[] ptr = alumno;

        // Registrar los datos
        Console.Write("Nombre: ");
        ptr[0].nombre = LeerPalabra();
        Console.Write("Edad: ");
        ptr[0].edad = int.Parse(LeerPalabra());
        Console.Write("Nota: ");
        ptr[0].nota = double.Parse(LeerPalabra());

        // Mostrar los datos
        Console.WriteLine("\nDATOS DEL ESTUDIANTE");
        Console.WriteLine($"Nombre: {ptr[0].nombre}");
        Console.WriteLine($"Edad: {ptr[0].edad}");
        Console.WriteLine($"Nota: {ptr[0].nota:g6}");

        // Verificar si aprobo
        if (ptr[0].nota >= 70)
        {
            Console.WriteLine("Estado: Aprobado");
        }
        else
        {
            Console.WriteLine("Estado: Reprobado");
        }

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
