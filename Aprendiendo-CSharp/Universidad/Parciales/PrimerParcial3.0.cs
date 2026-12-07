// Sigue los datos desde el mensaje «Lista de los estudiantes» hasta «LA NOTA MAYOR ES».
using System;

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
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Estudiantes estudiante1 = new Estudiantes { matricula = "121128", primernombre = "Cristian", primerapellido = "Rosario", edad = 29, sexo = 'M', notafinal = 84 };
        Estudiantes estudiante2 = new Estudiantes { matricula = "212321", primernombre = "Manuel", primerapellido = "Martinez", edad = 36, sexo = 'M', notafinal = 93 };
        Estudiantes estudiante3 = new Estudiantes { matricula = "323651", primernombre = "Madelin", primerapellido = "Baez", edad = 19, sexo = 'F', notafinal = 78 };
        Estudiantes estudiante4 = new Estudiantes { matricula = "214659", primernombre = "Esther", primerapellido = "Beltre", edad = 18, sexo = 'F', notafinal = 71 };
        double notamayor = 0;

        Console.WriteLine("\nLista de los estudiantes:\n");
        Console.WriteLine("+------------+---------------+---------------+--------+--------+----------+");
        Console.WriteLine($"| {"Matricula",-10} | {"Nombre",-13} | {"Apellido",-13} | {"Edad",-6} | {"Sexo",-6} | {"Nota",-8} |");
        Console.WriteLine("+------------+---------------+---------------+--------+--------+----------+");
        Console.WriteLine($"| {estudiante1.matricula,-10} | {estudiante1.primernombre,-13} | {estudiante1.primerapellido,-13} | {estudiante1.edad,-6} | {estudiante1.sexo,-6} | {estudiante1.notafinal,-8:F2} |");
        Console.WriteLine($"| {estudiante2.matricula,-10} | {estudiante2.primernombre,-13} | {estudiante2.primerapellido,-13} | {estudiante2.edad,-6} | {estudiante2.sexo,-6} | {estudiante2.notafinal,-8:F2} |");
        Console.WriteLine($"| {estudiante3.matricula,-10} | {estudiante3.primernombre,-13} | {estudiante3.primerapellido,-13} | {estudiante3.edad,-6} | {estudiante3.sexo,-6} | {estudiante3.notafinal,-8:F2} |");
        Console.WriteLine($"| {estudiante4.matricula,-10} | {estudiante4.primernombre,-13} | {estudiante4.primerapellido,-13} | {estudiante4.edad,-6} | {estudiante4.sexo,-6} | {estudiante4.notafinal,-8:F2} |");
        Console.WriteLine("+------------+---------------+---------------+--------+--------+----------+");

        if (((estudiante1.notafinal >= estudiante2.notafinal) && (estudiante1.notafinal >= estudiante3.notafinal)) && (estudiante1.notafinal >= estudiante4.notafinal))
        {
            notamayor = estudiante1.notafinal;
        }
        else if (((estudiante2.notafinal >= estudiante1.notafinal) && (estudiante2.notafinal >= estudiante3.notafinal)) && (estudiante2.notafinal >= estudiante4.notafinal))
        {
            notamayor = estudiante2.notafinal;
        }
        else if (((estudiante3.notafinal >= estudiante1.notafinal) && (estudiante3.notafinal >= estudiante2.notafinal)) && (estudiante3.notafinal >= estudiante4.notafinal))
        {
            notamayor = estudiante3.notafinal;
        }
        else
        {
            notamayor = estudiante4.notafinal;
        }

        Console.WriteLine($"\nLA NOTA MAYOR ES: {notamayor:F2}");

        return 0;
    }

}
