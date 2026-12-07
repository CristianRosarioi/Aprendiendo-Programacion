// Sigue mostrarMenu, registrar, mostrarEstudiantes, calcularEstadisticas, buscarEstudiante en el programa y observa la salida «Seleccione una opcio».
using System;
using System.Collections.Generic;

class Programa
{
    class Estudiante
    {
        public long matricula = 0;
        public string nombre = "";
        public string apellido = "";
        public int edad = 0;
        public double notaFinal = 0;
        public Estudiante Copiar() => (Estudiante)MemberwiseClone();
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<Estudiante> estudiantes = new();
        int opcion = 0;

        do
        {
            mostrarMenu();
            Console.Write("Seleccione una opcion: ");
            opcion = int.Parse(LeerPalabra());

            while ((opcion < 0) || (opcion > 4))
            {
                Console.Write("Opcion invalida. Intente otra vez: ");
                opcion = int.Parse(LeerPalabra());
            }

            if (opcion == 1)
            {
                registrar(estudiantes);
            }
            else if (opcion == 2)
            {
                mostrarEstudiantes(estudiantes);
            }
            else if (opcion == 3)
            {
                calcularEstadisticas(estudiantes);
            }
            else if (opcion == 4)
            {
                buscarEstudiante(estudiantes);
            }
            else if (opcion == 0)
            {
                Console.WriteLine("Programa finalizado.");
            }
        }
        while (opcion != 0);

        return 0;
    }

    static void mostrarMenu()
    {
        Console.WriteLine("\n===== CONTROL DE ESTUDIANTES =====");
        Console.WriteLine("1. Registrar estudiante");
        Console.WriteLine("2. Mostrar estudiantes");
        Console.WriteLine("3. Calcular estadisticas");
        Console.WriteLine("4. Buscar por matricula");
        Console.WriteLine("0. Salir");
    }

    static void registrar(List<Estudiante> estudiantes)
    {
        Estudiante nuevo = new();
        bool repetida = false;

        // Limitar la cantidad de estudiantes
        if (estudiantes.Count >= 5)
        {
            Console.WriteLine("No puede registrar mas estudiantes.");

            return;
        }

        Console.WriteLine("\nREGISTRO DE ESTUDIANTE");
        Console.Write("Matricula: ");
        nuevo.matricula = long.Parse(LeerPalabra());

        // Comprobar si la matricula ya existe
        for (int i = 0; i < estudiantes.Count; i++)
        {
            if (estudiantes[i].matricula == nuevo.matricula)
            {
                repetida = true;
            }
        }

        if (repetida == true)
        {
            Console.WriteLine("Esta matricula ya esta registrada.");

            return;
        }

        Console.Write("Nombre: ");
        nuevo.nombre = LeerPalabra();
        Console.Write("Apellido: ");
        nuevo.apellido = LeerPalabra();
        Console.Write("Edad: ");
        nuevo.edad = int.Parse(LeerPalabra());

        while (nuevo.edad <= 0)
        {
            Console.Write("Edad invalida. Introduzca otra edad: ");
            nuevo.edad = int.Parse(LeerPalabra());
        }

        Console.Write("Nota final: ");
        nuevo.notaFinal = double.Parse(LeerPalabra());

        while ((nuevo.notaFinal < 0) || (nuevo.notaFinal > 100))
        {
            Console.Write("Nota invalida. Introduzca otra nota: ");
            nuevo.notaFinal = double.Parse(LeerPalabra());
        }

        // Agregar el estudiante al vector
        estudiantes.Add(nuevo.Copiar());
        Console.WriteLine("Estudiante registrado correctamente.");
    }

    static void mostrarEstudiantes(List<Estudiante> estudiantes)
    {
        if (estudiantes.Count == 0)
        {
            Console.WriteLine("No hay estudiantes registrados.");

            return;
        }

        Console.WriteLine("\nLISTA DE ESTUDIANTES");
        Console.WriteLine($"{"Matricula",-12}{"Nombre",-15}{"Apellido",-15}{"Edad",-8}{"Nota",-10}");

        for (int i = 0; i < estudiantes.Count; i++)
        {
            Console.WriteLine($"{estudiantes[i].matricula,-12}{estudiantes[i].nombre,-15}{estudiantes[i].apellido,-15}{estudiantes[i].edad,-8}{estudiantes[i].notaFinal,-10:F2}");
        }
    }

    static void calcularEstadisticas(List<Estudiante> estudiantes)
    {
        if (estudiantes.Count == 0)
        {
            Console.WriteLine("No hay estudiantes registrados.");

            return;
        }

        double suma = 0;
        double promedio = 0;
        double mayor = estudiantes[0].notaFinal;
        double menor = estudiantes[0].notaFinal;
        int aprobados = 0;
        int reprobados = 0;

        for (int i = 0; i < estudiantes.Count; i++)
        {
            // Acumular todas las notas
            suma += estudiantes[i].notaFinal;

            // Determinar la nota mayor
            if (estudiantes[i].notaFinal > mayor)
            {
                mayor = estudiantes[i].notaFinal;
            }

            // Determinar la nota menor
            if (estudiantes[i].notaFinal < menor)
            {
                menor = estudiantes[i].notaFinal;
            }

            // Contar aprobados y reprobados
            if (estudiantes[i].notaFinal >= 70)
            {
                aprobados++;
            }
            else
            {
                reprobados++;
            }
        }

        promedio = suma / estudiantes.Count;

        Console.WriteLine("\nESTADISTICAS DEL GRUPO");
        Console.WriteLine($"Cantidad: {estudiantes.Count}");
        Console.WriteLine($"Promedio: {promedio:F2}");
        Console.WriteLine($"Nota mayor: {mayor:F2}");
        Console.WriteLine($"Nota menor: {menor:F2}");
        Console.WriteLine($"Aprobados: {aprobados}");
        Console.WriteLine($"Reprobados: {reprobados}");
    }

    static void buscarEstudiante(List<Estudiante> estudiantes)
    {
        long matriculaBuscada = 0;
        bool encontrado = false;

        if (estudiantes.Count == 0)
        {
            Console.WriteLine("No hay estudiantes registrados.");

            return;
        }

        Console.Write("Introduzca la matricula a buscar: ");
        matriculaBuscada = long.Parse(LeerPalabra());

        for (int i = 0; i < estudiantes.Count; i++)
        {
            if (estudiantes[i].matricula == matriculaBuscada)
            {
                Console.WriteLine("\nESTUDIANTE ENCONTRADO");
                Console.WriteLine($"Matricula: {estudiantes[i].matricula}");
                Console.WriteLine($"Nombre: {estudiantes[i].nombre}");
                Console.WriteLine($"Apellido: {estudiantes[i].apellido}");
                Console.WriteLine($"Edad: {estudiantes[i].edad}");
                Console.WriteLine($"Nota: {estudiantes[i].notaFinal:F2}");

                encontrado = true;

                break;
            }
        }

        if (encontrado == false)
        {
            Console.WriteLine("No se encontro esa matricula.");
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
