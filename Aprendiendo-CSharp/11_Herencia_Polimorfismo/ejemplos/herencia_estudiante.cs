// El estudiante reutiliza el nombre y el saludo de Persona.
using System;

var estudiante = new Estudiante("Cristian", 100806653);

estudiante.Saludar();
estudiante.MostrarMatricula();

class Persona
{
    protected string nombre;
    public Persona(string nombre)
    {
        this.nombre = nombre;
    }
    public void Saludar() => Console.WriteLine($"Hola, soy {nombre}");
}

class Estudiante : Persona
{
    private int matricula;
    public Estudiante(string nombre, int matricula) : base(nombre)
    {
        this.matricula = matricula;
    }
    public void MostrarMatricula() => Console.WriteLine($"{nombre} tiene matricula {matricula}");
}
