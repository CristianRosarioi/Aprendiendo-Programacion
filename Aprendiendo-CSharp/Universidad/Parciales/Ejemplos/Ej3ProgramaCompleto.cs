// Sigue mostrarMenu, estaAprobado, obtenerMayor en el programa y observa la salida «ESTUDIANTE».
using System;
using System.Linq;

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

        Estudiante[] estudiantes = Enumerable.Range(0, 5).Select(_ => new Estudiante()).ToArray();
        int opcion = 0;
        int aprobados = 0;
        double suma = 0;
        double promedio = 0;
        double mayor = 0;

        // Registrar los cinco estudiantes
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"\nESTUDIANTE {i + 1}");
            Console.Write("Nombre: ");
            estudiantes[i].nombre = LeerPalabra();
            Console.Write("Edad: ");
            estudiantes[i].edad = int.Parse(LeerPalabra());

            while (estudiantes[i].edad <= 0)
            {
                Console.Write("Edad invalida. Introduzca otra: ");
                estudiantes[i].edad = int.Parse(LeerPalabra());
            }

            Console.Write("Nota final: ");
            estudiantes[i].nota = double.Parse(LeerPalabra());

            while ((estudiantes[i].nota < 0) || (estudiantes[i].nota > 100))
            {
                Console.Write("Nota invalida. Introduzca otra: ");
                estudiantes[i].nota = double.Parse(LeerPalabra());
            }
        }

        do
        {
            mostrarMenu();
            Console.Write("Seleccione una opcion: ");
            opcion = int.Parse(LeerPalabra());

            if (opcion == 1)
            {
                Console.WriteLine("\nLISTA DE ESTUDIANTES");

                for (int i = 0; i < 5; i++)
                {
                    Console.WriteLine($"\nNombre: {estudiantes[i].nombre}");
                    Console.WriteLine($"Edad: {estudiantes[i].edad}");
                    Console.WriteLine($"Nota: {estudiantes[i].nota:F2}");

                    if (estaAprobado(estudiantes[i].nota))
                    {
                        Console.WriteLine("Estado: Aprobado");
                    }
                    else
                    {
                        Console.WriteLine("Estado: Reprobado");
                    }
                }
            }
            else if (opcion == 2)
            {
                suma = 0;
                aprobados = 0;
                mayor = estudiantes[0].nota;

                for (int i = 0; i < 5; i++)
                {
                    suma += estudiantes[i].nota;
                    mayor = obtenerMayor(mayor, estudiantes[i].nota);

                    if (estaAprobado(estudiantes[i].nota))
                    {
                        aprobados++;
                    }
                }

                promedio = suma / 5;

                Console.WriteLine("\nESTADISTICAS");
                Console.WriteLine($"Promedio: {promedio:F2}");
                Console.WriteLine($"Nota mayor: {mayor:F2}");
                Console.WriteLine($"Aprobados: {aprobados}");
                Console.WriteLine($"Reprobados: {5 - aprobados}");
            }
            else if (opcion == 0)
            {
                Console.WriteLine("Programa finalizado.");
            }
            else
            {
                Console.WriteLine("Opcion invalida.");
            }
        }
        while (opcion != 0);

        return 0;
    }

    static void mostrarMenu()
    {
        Console.WriteLine("\n===== CONTROL DE CALIFICACIONES =====");
        Console.WriteLine("1. Mostrar estudiantes");
        Console.WriteLine("2. Calcular estadisticas");
        Console.WriteLine("0. Salir");
    }

    static bool estaAprobado(double nota)
    {
        if (nota >= 70)
        {
            return true;
        }

        return false;
    }

    static double obtenerMayor(double nota1, double nota2)
    {
        if (nota1 > nota2)
        {
            return nota1;
        }
        else
        {
            return nota2;
        }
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
