// Sigue mostrarMenu, calcularHoras, calcularSalario, horasValidas en el programa y observa la salida «EMPLEADO».
using System;
using System.Collections.Generic;
using System.Linq;

class Programa
{
    class Empleado
    {
        public string nombre = "";
        public double tarifa = 0;
        public int[] horas = new int[7];
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<Empleado> empleados = Enumerable.Range(0, 3).Select(_ => new Empleado()).ToList();
        int opcion = 0;
        int totalHoras = 0;
        int contador = 0;
        double salario = 0;
        double totalGeneral = 0;
        double salarioMayor = 0;
        string nombreMayor = "";

        // Registrar los tres empleados
        for (int i = 0; i < empleados.Count; i++)
        {
            Console.WriteLine($"\nEMPLEADO {i + 1}");
            Console.Write("Nombre: ");
            empleados[i].nombre = LeerPalabra();
            Console.Write("Tarifa por hora: ");
            empleados[i].tarifa = double.Parse(LeerPalabra());

            while (empleados[i].tarifa <= 0)
            {
                Console.Write("Tarifa invalida. Intente otra vez: ");
                empleados[i].tarifa = double.Parse(LeerPalabra());
            }

            // Registrar las horas de los siete dias
            for (int j = 0; j < 7; j++)
            {
                Console.Write($"Horas del dia {j + 1}: ");
                empleados[i].horas[j] = int.Parse(LeerPalabra());

                while (!(horasValidas(empleados[i].horas[j])))
                {
                    Console.Write("Horas invalidas (0 a 12): ");
                    empleados[i].horas[j] = int.Parse(LeerPalabra());
                }
            }
        }

        do
        {
            mostrarMenu();
            Console.Write("Seleccione una opcion: ");
            opcion = int.Parse(LeerPalabra());

            while ((opcion < 0) || (opcion > 3))
            {
                Console.Write("Opcion invalida: ");
                opcion = int.Parse(LeerPalabra());
            }

            if (opcion == 1)
            {
                Console.WriteLine("\nREPORTE DE EMPLEADOS");

                for (int i = 0; i < empleados.Count; i++)
                {
                    totalHoras = calcularHoras(empleados[i]);
                    salario = calcularSalario(empleados[i]);

                    Console.WriteLine($"\nEmpleado: {empleados[i].nombre}");
                    Console.Write("Horas por dia: ");

                    for (int j = 0; j < 7; j++)
                    {
                        Console.Write($"{empleados[i].horas[j]} ");
                    }

                    Console.WriteLine();
                    Console.WriteLine($"Total de horas: {totalHoras}");
                    Console.WriteLine($"Tarifa: {empleados[i].tarifa:F2}");
                    Console.WriteLine($"Salario semanal: {salario:F2}");
                }
            }
            else if (opcion == 2)
            {
                totalGeneral = 0;
                contador = 0;

                for (int i = 0; i < empleados.Count; i++)
                {
                    salario = calcularSalario(empleados[i]);
                    totalGeneral += salario;

                    if (salario > 3000)
                    {
                        contador++;
                    }
                }

                Console.WriteLine("\nTOTAL DE NOMINA");
                Console.WriteLine($"Total a pagar: {totalGeneral:F2}");
                Console.WriteLine($"Empleados con salario mayor a 3000: {contador}");
            }
            else if (opcion == 3)
            {
                salarioMayor = calcularSalario(empleados[0]);
                nombreMayor = empleados[0].nombre;

                for (int i = 1; i < empleados.Count; i++)
                {
                    salario = calcularSalario(empleados[i]);

                    if (salario > salarioMayor)
                    {
                        salarioMayor = salario;
                        nombreMayor = empleados[i].nombre;
                    }
                }

                Console.WriteLine("\nEMPLEADO CON MAYOR SALARIO");
                Console.WriteLine($"Nombre: {nombreMayor}");
                Console.WriteLine($"Salario: {salarioMayor:F2}");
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
        Console.WriteLine("\n===== CONTROL DE EMPLEADOS =====");
        Console.WriteLine("1. Mostrar empleados y salarios");
        Console.WriteLine("2. Calcular nomina total");
        Console.WriteLine("3. Mostrar empleado con mayor salario");
        Console.WriteLine("0. Salir");
    }

    static int calcularHoras(Empleado empleado)
    {
        int suma = 0;

        for (int i = 0; i < 7; i++)
        {
            suma += empleado.horas[i];
        }

        return suma;
    }

    static double calcularSalario(Empleado empleado)
    {
        int horasTotales = 0;
        double salario = 0;

        horasTotales = calcularHoras(empleado);
        salario = horasTotales * empleado.tarifa;

        return salario;
    }

    static bool horasValidas(int cantidad)
    {
        if ((cantidad >= 0) && (cantidad <= 12))
        {
            return true;
        }

        return false;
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
