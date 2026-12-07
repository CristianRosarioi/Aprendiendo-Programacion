// El método que asigna la nota protege el intervalo 0–100.
using System;
using System.Collections.Generic;
using System.Globalization;

// Al leer dos datos en una línea, conserva las palabras que faltan por usar.
var pendientes = new Queue<string>();

string LeerPalabra()
{
    while (pendientes.Count == 0)
    {
        string linea = Console.ReadLine() ?? throw new System.IO.EndOfStreamException();

        foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            pendientes.Enqueue(palabra);
    }

    return pendientes.Dequeue();
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.Write("Nombre: ");
string nombre = Console.ReadLine() ?? "";

var estudiante = new Estudiante(nombre);

for (int i = 0; i < 2; i++)
{
    Console.Write("Nota: ");
    double nota = double.Parse(LeerPalabra());
    estudiante.AsignarNota(nota);
    Console.WriteLine($"{estudiante.Nombre}: {estudiante.Nota:g6}");
}

class Estudiante
{
    public string Nombre
    {
        get;
    }
    public double Nota
    {
        get; private set;
    }
    public Estudiante(string nombre)
    {
        Nombre = nombre;
    }
    public void AsignarNota(double nota)
    {
        if (nota >= 0 && nota <= 100)
            Nota = nota;
        else
        {
            Console.WriteLine("Nota invalida: se guarda 0");

            Nota = 0;
        }
    }
}
