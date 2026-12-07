// Sigue los datos desde el mensaje «Empleado» hasta «Identificacion | Salario bruto».
using System;
using System.Collections.Generic;
using System.Linq;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int CANTIDAD = 7;
        List<long> empId = Enumerable.Repeat((long)(0), CANTIDAD).ToList();
        List<int> horas = Enumerable.Repeat((int)(0), CANTIDAD).ToList();
        List<double> tarifaPorHora = Enumerable.Repeat((double)(0), CANTIDAD).ToList();
        List<double> salarioBruto = Enumerable.Repeat((double)(0), CANTIDAD).ToList();
        int i = 0;

        // Identificaciones iniciales.
        empId[0] = 5658845;
        empId[1] = 4520125;
        empId[2] = 7895122;
        empId[3] = 8777541;
        empId[4] = 8451277;
        empId[5] = 1302850;
        empId[6] = 7580489;

        // Captura y calculo de los datos.
        i = 0;

        while (i < CANTIDAD)
        {
            Console.WriteLine($"\nEmpleado: {empId[i]}");
            Console.Write("Horas trabajadas: ");
            horas[i] = int.Parse(LeerPalabra());

            while (horas[i] < 0)
            {
                Console.WriteLine("Las horas no pueden ser negativas.");
                Console.Write("Ingrese las horas nuevamente: ");
                horas[i] = int.Parse(LeerPalabra());
            }

            Console.Write("Tarifa por hora: ");
            tarifaPorHora[i] = double.Parse(LeerPalabra());

            while (tarifaPorHora[i] < 50.00)
            {
                Console.WriteLine("La tarifa debe ser de al menos 50.00.");
                Console.Write("Ingrese la tarifa nuevamente: ");
                tarifaPorHora[i] = double.Parse(LeerPalabra());
            }

            salarioBruto[i] = horas[i] * tarifaPorHora[i];
            i++;
        }

        // Mostrar resultados despues de capturar todos los empleados.
        Console.WriteLine("\nSALARIOS DE LOS EMPLEADOS");
        Console.WriteLine("Identificacion | Salario bruto");
        Console.WriteLine("-----------------------------");

        i = 0;

        while (i < CANTIDAD)
        {
            Console.WriteLine($"{empId[i]}        | {salarioBruto[i]:F2}");

            i++;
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
