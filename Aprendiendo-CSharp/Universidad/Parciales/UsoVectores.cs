// Sigue los datos desde el mensaje «Lista de los estudiantes» hasta «LA NOTA MAYOR ES».
using System;
using System.Collections.Generic;

class Programa
{
    class Estudiantes
    {
        public string matricula = "";
        public string primernombre = "";
        public string primerapellido = "";
        public int edad = 0;
        public char sexo = '\0';
        public double notafinal = 0;
        public Estudiantes Copiar() => (Estudiantes)MemberwiseClone();
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<Estudiantes> estudiantes = new();
        Estudiantes estudiante = new();
        int i = 0;

        // Primer estudiante.
        estudiante.matricula = "121128";
        estudiante.primernombre = "Cristian";
        estudiante.primerapellido = "Rosario";
        estudiante.edad = 29;
        estudiante.sexo = 'M';
        estudiante.notafinal = 84;

        estudiantes.Add(estudiante.Copiar());

        // Segundo estudiante.
        estudiante.matricula = "212321";
        estudiante.primernombre = "Manuel";
        estudiante.primerapellido = "martinez";
        estudiante.edad = 36;
        estudiante.sexo = 'M';
        estudiante.notafinal = 93;

        estudiantes.Add(estudiante.Copiar());

        // Tercer estudiante.
        estudiante.matricula = "323651";
        estudiante.primernombre = "Madelin";
        estudiante.primerapellido = "Baez";
        estudiante.edad = 19;
        estudiante.sexo = 'F';
        estudiante.notafinal = 78;

        estudiantes.Add(estudiante.Copiar());

        // Cuarto estudiante.
        estudiante.matricula = "214659";
        estudiante.primernombre = "Esther";
        estudiante.primerapellido = "Beltre";
        estudiante.edad = 18;
        estudiante.sexo = 'F';
        estudiante.notafinal = 71;

        estudiantes.Add(estudiante.Copiar());
        Console.WriteLine("\nLista de los estudiantes:");
        Console.WriteLine("Matricula | Nombre | Apellido | Edad | Sexo | Nota");
        Console.WriteLine("------------------------------------------------");

        i = 0;

        while (i < estudiantes.Count)
        {
            Console.WriteLine($"{estudiantes[i].matricula} | {estudiantes[i].primernombre} | {estudiantes[i].primerapellido} | {estudiantes[i].edad} | {estudiantes[i].sexo} | {estudiantes[i].notafinal:g6}");

            i++;
        }

        double notamayor = estudiantes[0].notafinal;

        i = 1;

        while (i < estudiantes.Count)
        {
            if (estudiantes[i].notafinal > notamayor)
            {
                notamayor = estudiantes[i].notafinal;
            }

            i++;
        }

        Console.WriteLine($"\nLA NOTA MAYOR ES: {notamayor:g6}");

        return 0;
    }

}
