// Cada tipo de empleado sabe calcular su propio salario.
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Empleado[] empleados = { new Asalariado("Ana", 1000), new PorHora("Luis", 10, 75) };

foreach (Empleado empleado in empleados)
    Console.WriteLine($"{empleado.Nombre}: {empleado.Salario():g6}");

abstract class Empleado
{
    public string Nombre
    {
        get;
    }
    protected Empleado(string nombre)
    {
        Nombre = nombre;
    }
    public abstract double Salario();
}

class Asalariado : Empleado
{
    private double sueldo;
    public Asalariado(string nombre, double sueldo) : base(nombre)
    {
        this.sueldo = sueldo;
    }
    public override double Salario() => sueldo;
}

class PorHora : Empleado
{
    private double horas, tarifa;
    public PorHora(string nombre, double horas, double tarifa) : base(nombre)
    {
        this.horas = horas;
        this.tarifa = tarifa;
    }
    public override double Salario() => horas * tarifa;
}
