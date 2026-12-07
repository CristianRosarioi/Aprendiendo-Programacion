// El constructor inicializa el objeto y luego se actualiza su nombre.
using System;

var estudiante = new Estudiante("Cristian", 20);

estudiante.Mostrar();

estudiante.Nombre = "Chris";

Console.WriteLine($"Nuevo nombre: {estudiante.Nombre}");

class Estudiante
{
    public string Nombre
    {
        get; set;
    }
    private int edad;

    public Estudiante(string nombre, int edad)
    {
        Nombre = nombre;
        this.edad = edad;
    }

    public void Mostrar() => Console.WriteLine($"{Nombre} ({edad} anos)");
}
